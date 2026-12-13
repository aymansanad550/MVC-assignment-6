using System.Text.Json;
using System.Text.Json.Serialization;
using GymManagementSystemG02.Contexts;
using GymManagementSystemG02.Entities;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystemG02.DataSeeding
{
    /// <summary>
    /// Session 06 - Plan Seeding.
    /// The database starts empty, so on the first run the app fills the Plans, Trainers and
    /// Members tables from the JSON files in wwwroot/Files. Each table is seeded only while it
    /// is still empty, so restarting the app never duplicates a row.
    /// </summary>
    public static class GymDataSeeding
    {
        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNameCaseInsensitive = true,
            Converters = { new JsonStringEnumConverter() }
        };

        public static async Task SeedAsync(GymDbContext dbContext, string seedFilePath, ILogger logger, CancellationToken ct = default)
        {
            // Plans: the seed data the session ships (plans.json)
            if (!await dbContext.Plans.AnyAsync(ct))
            {
                var plans = LoadDataFromJsonFile<Plan>(seedFilePath, "plans.json");
                if (plans.Count > 0)
                {
                    dbContext.Plans.AddRange(plans);
                    await dbContext.SaveChangesAsync(ct);
                    logger.LogInformation("[Seed] {Count} plans inserted from {File}.", plans.Count, Path.Combine(seedFilePath, "plans.json"));
                }
            }

            // Trainers and Members: demo data, so the Membership and Session pages work on a fresh database
            if (!await dbContext.Trainers.AnyAsync(ct))
            {
                var trainers = LoadDataFromJsonFile<Trainer>(seedFilePath, "trainers.json");
                if (trainers.Count > 0)
                {
                    foreach (var trainer in trainers)
                    {
                        trainer.CreatedAt = DateTime.Now;
                        trainer.HireDate = DateTime.Now;
                    }

                    dbContext.Trainers.AddRange(trainers);
                    await dbContext.SaveChangesAsync(ct);
                    logger.LogInformation("[Seed] {Count} trainers inserted from {File}.", trainers.Count, Path.Combine(seedFilePath, "trainers.json"));
                }
            }

            if (!await dbContext.Members.AnyAsync(ct))
            {
                var members = LoadDataFromJsonFile<Member>(seedFilePath, "members.json");
                if (members.Count > 0)
                {
                    foreach (var member in members)
                    {
                        member.CreatedAt = DateTime.Now;
                        member.JoinDate = DateTime.Now;
                    }

                    dbContext.Members.AddRange(members);
                    await dbContext.SaveChangesAsync(ct);
                    logger.LogInformation("[Seed] {Count} members inserted from {File}.", members.Count, Path.Combine(seedFilePath, "members.json"));
                }
            }
        }

        /// <summary>Reads one seed file from the folder and turns it into a list of entities.</summary>
        private static List<T> LoadDataFromJsonFile<T>(string FolderPath, string FileName)
        {
            var filePath = Path.Combine(FolderPath, FileName);

            if (!File.Exists(filePath))
                throw new FileNotFoundException($"Seed Data File Not Found : {filePath}");

            var data = File.ReadAllText(filePath);
            var items = JsonSerializer.Deserialize<List<T>>(data, JsonOptions);

            return items ?? new List<T>();
        }
    }
}
