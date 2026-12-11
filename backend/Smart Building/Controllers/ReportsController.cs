using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Smart_Building.Data;
using Smart_Building.Models;
using Smart_Building.Services;

namespace Smart_Building.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReportsController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly ScoreService _scoreService;

        public ReportsController(
            AppDbContext context,
            ScoreService scoreService)
        {
            _context = context;
            _scoreService = scoreService;
        }

        // POST api/reports/1
        // ÌÕ”»  ﬁ—Ì— «·‘Â— «·Õ«·Ì ÊÌÕ›ŸÂ
        [HttpPost("{buildingId:int}")]
        public async Task<IActionResult> GenerateMonthlyReport(int buildingId)
        {
            var buildingExists = await _context.Buildings
                .AnyAsync(b => b.Id == buildingId);

            if (!buildingExists)
                return NotFound($"Building {buildingId} was not found.");

            var now = DateTime.UtcNow;
            var thisMonth = new DateTime(now.Year, now.Month, 1);
            var lastMonth = thisMonth.AddMonths(-1);

            var meterReadings = _context.DeviceReadings
                .Where(r => r.Device.DeviceType.Name == "Electricity Meter"
                         && r.Device.Room.Floor.BuildingId == buildingId);

            var thisMonthReadings = meterReadings.Where(r => r.Ts >= thisMonth);

            if (!await thisMonthReadings.AnyAsync())
                return NotFound("No electricity meter readings found for this month.");

            var totalKwh = await thisMonthReadings
                .SumAsync(r => (decimal?)r.Value) ?? 0m;

            var lastMonthKwh = await meterReadings
                .Where(r => r.Ts >= lastMonth && r.Ts < thisMonth)
                .SumAsync(r => (decimal?)r.Value) ?? 0m;

            // «·Ê›— = ·Ê «” Â·ﬂ‰« √ﬁ· „‰ «·‘Â— «··Ì ›« 
            var savedKwh = Math.Max(0m, lastMonthKwh - totalKwh);

            var existing = await _context.Reports.FirstOrDefaultAsync(r =>
                r.BuildingId == buildingId && r.Period == thisMonth);

            if (existing != null)
            {
                existing.TotalKwh = totalKwh;
                existing.SavedKwh = savedKwh;
                await _context.SaveChangesAsync();
                return Ok(ToReportDto(existing));
            }

            var report = new Report
            {
                BuildingId = buildingId,
                Period = thisMonth,
                TotalKwh = totalKwh,
                SavedKwh = savedKwh
            };

            _context.Reports.Add(report);
            await _context.SaveChangesAsync();

            return Ok(ToReportDto(report));
        }

        // GET api/reports/1
        [HttpGet("{buildingId:int}")]
        public async Task<IActionResult> GetReports(int buildingId)
        {
            var buildingExists = await _context.Buildings
                .AnyAsync(b => b.Id == buildingId);

            if (!buildingExists)
                return NotFound($"Building {buildingId} was not found.");

            var reports = await _context.Reports
                .Where(r => r.BuildingId == buildingId)
                .OrderByDescending(r => r.Period)
                .Select(r => new
                {
                    r.Id,
                    r.BuildingId,
                    r.Period,
                    r.TotalKwh,
                    r.SavedKwh
                })
                .ToListAsync();

            return Ok(reports);
        }

        // POST api/reports/1/score
        // ÌÕ”» ”ﬂÊ— «·‘Â— «·Õ«·Ì ÊÌﬁ«—‰Â »«·‘Â— «··Ì ›« 
        [HttpPost("{buildingId:int}/score")]
        public async Task<IActionResult> CalculateScore(int buildingId)
        {
            var current = await _scoreService.CalculateAsync(buildingId);

            if (current == null)
                return NotFound($"Building {buildingId} was not found.");

            var recent = await _scoreService.GetRecentScoresAsync(buildingId);
            var previous = recent.FirstOrDefault(s => s.Period < current.Period);

            return Ok(new
            {
                current = ToScoreDto(current),
                previous = previous == null ? null : ToScoreDto(previous),
                change = previous == null
                    ? (decimal?)null
                    : current.Score - previous.Score
            });
        }

        // GET api/reports/1/score
        [HttpGet("{buildingId:int}/score")]
        public async Task<IActionResult> GetScores(int buildingId)
        {
            var buildingExists = await _context.Buildings
                .AnyAsync(b => b.Id == buildingId);

            if (!buildingExists)
                return NotFound($"Building {buildingId} was not found.");

            var scores = await _scoreService.GetRecentScoresAsync(buildingId);

            return Ok(scores.Select(ToScoreDto));
        }

        private static object ToReportDto(Report r) => new
        {
            r.Id,
            r.BuildingId,
            r.Period,
            r.TotalKwh,
            r.SavedKwh
        };

        private static object ToScoreDto(BuildingScore s) => new
        {
            s.Id,
            s.BuildingId,
            s.Period,
            s.Score,
            s.ConsumptionPts,
            s.UptimePts,
            s.AlertsPts
        };
    }
}