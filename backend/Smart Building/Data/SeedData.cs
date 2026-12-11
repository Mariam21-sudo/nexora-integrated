
using Microsoft.EntityFrameworkCore;
using Smart_Building.Models;

namespace Smart_Building.Data
{
    public static class SeedData
    {
        public static void Seed(AppDbContext context)
        {
            // 1. Seed Roles individually
            string[] roleNames = { "Admin", "Manager", "User" };

            foreach (var roleName in roleNames)
            {
                if (!context.Roles.Any(r => r.Name == roleName))
                {
                    context.Roles.Add(new Role { Name = roleName });
                }
            }

            // 2. Seed Device Types individually
            var deviceTypes = new[]
            {
                new { Name = "Light", Category = "Lighting" },
                new { Name = "Air Conditioner", Category = "Climate" },
                new { Name = "Presence Sensor", Category = "Sensor" },
                new { Name = "Electricity Meter", Category = "Meter" }
            };

            foreach (var item in deviceTypes)
            {
                var existingType = context.DeviceTypes
                    .FirstOrDefault(t => t.Name == item.Name);

                if (existingType == null)
                {
                    context.DeviceTypes.Add(new DeviceType
                    {
                        Name = item.Name,
                        Category = item.Category
                    });
                }
                else
                {
                    existingType.Category = item.Category;
                }
            }

            context.SaveChanges();

            // 3. Get Device Types
            var light = context.DeviceTypes.First(t => t.Name == "Light");
            var ac = context.DeviceTypes.First(t => t.Name == "Air Conditioner");
            var sensor = context.DeviceTypes.First(t => t.Name == "Presence Sensor");
            var meter = context.DeviceTypes.First(t => t.Name == "Electricity Meter");

            // 4. Get or Create Building
            var building = context.Buildings
                .FirstOrDefault(b => b.Name == "Smart Building");

            if (building == null)
            {
                building = new Building
                {
                    Name = "Smart Building",
                    Address = "Alexandria, Egypt"
                };

                context.Buildings.Add(building);
                context.SaveChanges();
            }

            // 5. Get or Create Floor
            var floor = context.Floors.FirstOrDefault(f =>
                f.BuildingId == building.Id &&
                f.Name == "Ground Floor");

            if (floor == null)
            {
                floor = new Floor
                {
                    BuildingId = building.Id,
                    Name = "Ground Floor",
                    Level = 0
                };

                context.Floors.Add(floor);
                context.SaveChanges();
            }

            // 6. Get or Create Rooms
            var roomDefinitions = new[]
            {
                new { Name = "Living Room", Type = "Residential", Capacity = 5 },
                new { Name = "Office", Type = "General", Capacity = 10 },
                new { Name = "Meeting Room", Type = "General", Capacity = 10 }
            };

            foreach (var item in roomDefinitions)
            {
                if (!context.Rooms.Any(r =>
                    r.FloorId == floor.Id && r.Name == item.Name))
                {
                    context.Rooms.Add(new Room
                    {
                        FloorId = floor.Id,
                        Name = item.Name,
                        Type = item.Type,
                        Capacity = item.Capacity
                    });
                }
            }

            context.SaveChanges();

            var rooms = context.Rooms
                .Where(r => r.FloorId == floor.Id)
                .ToDictionary(r => r.Name, r => r.Id);

            // 7. Get or Create Devices
            var deviceDefinitions = new[]
            {
                new
                {
                    Serial = "SB-METER-001",
                    Vendor = "Siemens",
                    Status = "On",
                    RoomName = "Living Room",
                    TypeId = meter.Id
                },
                new
                {
                    Serial = "SB-LIGHT-001",
                    Vendor = "Philips",
                    Status = "On",
                    RoomName = "Living Room",
                    TypeId = light.Id
                },
                new
                {
                    Serial = "SB-AC-001",
                    Vendor = "LG",
                    Status = "Off",
                    RoomName = "Office",
                    TypeId = ac.Id
                },
                new
                {
                    Serial = "SB-METER-002",
                    Vendor = "Schneider",
                    Status = "On",
                    RoomName = "Office",
                    TypeId = meter.Id
                },
                new
                {
                    Serial = "SB-SENSOR-001",
                    Vendor = "Bosch",
                    Status = "Off",
                    RoomName = "Meeting Room",
                    TypeId = sensor.Id
                }
            };

            foreach (var item in deviceDefinitions)
            {
                var device = context.Devices
                    .FirstOrDefault(d => d.Serial == item.Serial);

                if (device == null)
                {
                    context.Devices.Add(new Device
                    {
                        Serial = item.Serial,
                        Vendor = item.Vendor,
                        Status = item.Status,
                        RoomId = rooms[item.RoomName],
                        TypeId = item.TypeId
                    });
                }
                else
                {
                    device.Vendor = item.Vendor;
                    device.RoomId = rooms[item.RoomName];
                    device.TypeId = item.TypeId;
                    // Keep the existing device status.
                }
            }

            context.SaveChanges();

            // 8. Seed the last 90 days of Electricity Meter readings
            var meterDevices = context.Devices
                .Where(d =>
                    d.TypeId == meter.Id &&
                    (d.Serial == "SB-METER-001" ||
                     d.Serial == "SB-METER-002"))
                .ToList();

            var today = DateTime.UtcNow.Date;

            foreach (var device in meterDevices)
            {
                for (int i = 89; i >= 0; i--)
                {
                    var readingDate = today.AddDays(-i);

                    bool readingExists = context.DeviceReadings.Any(r =>
                        r.DeviceId == device.Id &&
                        r.Unit == "kWh" &&
                        r.Ts >= readingDate &&
                        r.Ts < readingDate.AddDays(1));

                    if (readingExists)
                        continue;

                    decimal value =
                        3m + ((i * 7 + device.Id * 3) % 50) / 10m;

                    context.DeviceReadings.Add(new DeviceReading
                    {
                        DeviceId = device.Id,
                        Ts = readingDate,
                        Value = value,
                        Unit = "kWh"
                    });
                }
            }

            context.SaveChanges();
        }
    }
}
