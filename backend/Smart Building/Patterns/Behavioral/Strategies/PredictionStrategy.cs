
using Smart_Building.Models;

namespace Smart_Building.Patterns.Behavioral.Strategies
{
    public interface IPredictionStrategy
    {
        decimal Predict(IEnumerable<DeviceReading> readings);
    }

    // Predict using the average of the last 3 months
    public class AverageStrategy : IPredictionStrategy
    {
        public decimal Predict(IEnumerable<DeviceReading> readings)
        {
            ArgumentNullException.ThrowIfNull(readings);

            var recentReadings = readings
                .Where(r => r.Ts >= DateTime.UtcNow.AddMonths(-3))
                .OrderBy(r => r.Ts)
                .ToList();

            if (recentReadings.Count == 0)
                return 0;

            return recentReadings.Average(r => r.Value);
        }
    }

    // Predict using the linear trend of monthly consumption
    public class TrendStrategy : IPredictionStrategy
    {
        public decimal Predict(IEnumerable<DeviceReading> readings)
        {
            ArgumentNullException.ThrowIfNull(readings);

            var values = readings
                .OrderBy(r => r.Ts)
                .Select(r => (double)r.Value)
                .ToList();

            int count = values.Count;

            if (count == 0)
                return 0;

            if (count == 1)
                return Math.Max(0, (decimal)values[0]);

            double xMean = (count - 1) / 2.0;
            double yMean = values.Average();

            double numerator = 0;
            double denominator = 0;

            for (int i = 0; i < count; i++)
            {
                double xDifference = i - xMean;

                numerator += xDifference * (values[i] - yMean);
                denominator += xDifference * xDifference;
            }

            if (denominator == 0)
                return Math.Max(0, (decimal)yMean);

            double slope = numerator / denominator;

            double nextPrediction =
                yMean + slope * (count - xMean);

            return Math.Max(0, (decimal)nextPrediction);
        }
    }
}
