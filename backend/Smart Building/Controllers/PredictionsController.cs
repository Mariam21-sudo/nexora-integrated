using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Smart_Building.Data;
using Smart_Building.Services;

namespace Smart_Building.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PredictionsController : ControllerBase
    {
        private readonly PredictionService _predictionService;
        private readonly AppDbContext _context;

        public PredictionsController(
            PredictionService predictionService,
            AppDbContext context)
        {
            _predictionService = predictionService;
            _context = context;
        }

        // POST api/predictions/1?method=average
        [HttpPost("{buildingId:int}")]
        public async Task<IActionResult> Predict(
            int buildingId,
            [FromQuery] string method = "average")
        {
            var buildingExists = await _context.Buildings
                .AnyAsync(b => b.Id == buildingId);

            if (!buildingExists)
                return NotFound($"Building {buildingId} was not found.");

            var methodName = method.ToLowerInvariant();

            if (methodName != "average" && methodName != "trend")
                return BadRequest("Method must be 'average' or 'trend'.");

            var prediction = await _predictionService
                .PredictAsync(buildingId, methodName);

            if (prediction == null)
                return NotFound("No electricity meter readings found for this building.");

            return Ok(new
            {
                prediction.Id,
                prediction.BuildingId,
                prediction.Period,
                prediction.PredictedKwh,
                prediction.Method,
                prediction.CreatedAt
            });
        }

        // GET api/predictions/1
        [HttpGet("{buildingId:int}")]
        public async Task<IActionResult> GetByBuilding(int buildingId)
        {
            var buildingExists = await _context.Buildings
                .AnyAsync(b => b.Id == buildingId);

            if (!buildingExists)
                return NotFound($"Building {buildingId} was not found.");

            var predictions = await _context.Predictions
                .Where(p => p.BuildingId == buildingId)
                .OrderByDescending(p => p.Period)
                .Select(p => new
                {
                    p.Id,
                    p.BuildingId,
                    p.Period,
                    p.PredictedKwh,
                    p.ActualKwh,
                    p.Method,
                    p.CreatedAt
                })
                .ToListAsync();

            return Ok(predictions);
        }
    }
}