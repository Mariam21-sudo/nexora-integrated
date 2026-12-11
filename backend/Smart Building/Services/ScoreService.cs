using Microsoft.EntityFrameworkCore;
using Smart_Building.Data;
using Smart_Building.Models;

namespace Smart_Building.Services
{
    public class ScoreService
    {
        private readonly AppDbContext _context;

        public ScoreService(AppDbContext context)
        {
            _context = context;
        }

        // ÌÕ”» ”ﬂÊ— «·„»‰Ï („‰ 100) ··‘Â— «·Õ«·Ì ÊÌÕ›ŸÂ
        // «” Â·«ﬂ 50 + √ÃÂ“… ‘€«·… 30 +  ‰»ÌÂ«  20
        public async Task<BuildingScore?> CalculateAsync(int buildingId)
        {
            var buildingExists = await _context.Buildings
                .AnyAsync(b => b.Id == buildingId);

            if (!buildingExists)
                return null;

            var now = DateTime.UtcNow;
            var thisMonth = new DateTime(now.Year, now.Month, 1);
            var lastMonth = thisMonth.AddMonths(-1);

            // 1) ‰ﬁÿ «·«” Â·«ﬂ („‰ 50)
            var meterReadings = _context.DeviceReadings
                .Where(r => r.Device.DeviceType.Name == "Electricity Meter"
                         && r.Device.Room.Floor.BuildingId == buildingId);

            var thisMonthKwh = await meterReadings
                .Where(r => r.Ts >= thisMonth)
                .SumAsync(r => (decimal?)r.Value) ?? 0m;

            var lastMonthKwh = await meterReadings
                .Where(r => r.Ts >= lastMonth && r.Ts < thisMonth)
                .SumAsync(r => (decimal?)r.Value) ?? 0m;

            decimal consumptionPts;
            if (lastMonthKwh <= 0)
            {
                // „›Ì‘ ‘Â— ”«»ﬁ ··„ﬁ«—‰…° ‰«œÌ ‰’ «·‰ﬁÿ
                consumptionPts = 25m;
            }
            else if (thisMonthKwh <= lastMonthKwh)
            {
                consumptionPts = 50m;
            }
            else
            {
                var increaseRatio = (thisMonthKwh - lastMonthKwh) / lastMonthKwh;
                consumptionPts = Math.Max(0m, 50m - (increaseRatio * 100m));
            }

            // 2) ‰ﬁÿ «·√ÃÂ“… «·‘€«·… („‰ 30)
            var devices = _context.Devices
                .Where(d => d.Room.Floor.BuildingId == buildingId);

            var totalDevices = await devices.CountAsync();
            var healthyDevices = await devices.CountAsync(d => d.Status != "Fault");

            var uptimePts = totalDevices == 0
                ? 30m
                : 30m * healthyDevices / totalDevices;

            // 3) ‰ﬁÿ «· ‰»ÌÂ«  („‰ 20)° ﬂ·  ‰»ÌÂ „› ÊÕ ÌŒ’„ 2
            var openAlerts = await _context.Alerts
                .CountAsync(a => a.Device.Room.Floor.BuildingId == buildingId
                              && a.Status == "Open");

            var alertsPts = Math.Max(0m, 20m - (openAlerts * 2m));

            // «·≈Ã„«·Ì
            consumptionPts = Math.Round(consumptionPts, 2);
            uptimePts = Math.Round(uptimePts, 2);
            alertsPts = Math.Round(alertsPts, 2);
            var total = consumptionPts + uptimePts + alertsPts;

            // Õ›Ÿ √Ê  ÕœÌÀ
            var existing = await _context.BuildingScores.FirstOrDefaultAsync(s =>
                s.BuildingId == buildingId && s.Period == thisMonth);

            if (existing != null)
            {
                existing.Score = total;
                existing.ConsumptionPts = consumptionPts;
                existing.UptimePts = uptimePts;
                existing.AlertsPts = alertsPts;
                await _context.SaveChangesAsync();
                return existing;
            }

            var score = new BuildingScore
            {
                BuildingId = buildingId,
                Period = thisMonth,
                Score = total,
                ConsumptionPts = consumptionPts,
                UptimePts = uptimePts,
                AlertsPts = alertsPts
            };

            _context.BuildingScores.Add(score);
            await _context.SaveChangesAsync();

            return score;
        }

        // ÌÃÌ» ”ﬂÊ— «·‘Â— «·Õ«·Ì Ê«·‘Â— «··Ì ﬁ»·Â ··„ﬁ«—‰…
        public async Task<List<BuildingScore>> GetRecentScoresAsync(int buildingId)
        {
            return await _context.BuildingScores
                .Where(s => s.BuildingId == buildingId)
                .OrderByDescending(s => s.Period)
                .Take(2)
                .ToListAsync();
        }
    }
}