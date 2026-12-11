using GymManagmentSystem.Contexts;
using GymManagmentSystem.Entities;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using System.Text.Json.Serialization;
using static System.Net.WebRequestMethods;

namespace GymManagmentSystem.DataSeeding
{
    public static class GymDataSeeding
    {
        public static async Task SeedAsync(GymdbContext context , string seedFilePath ,ILogger logger, CancellationToken ct = default)
        {
             //C: \Users\Muhammed\source\repos\GymManagmentSystem\GymManagmentSystem\wwwroot\Files\plans.json
            var result = await context.Plans.AnyAsync(ct);
            try
            {
                if (!result)
                {
                    var plans = LoadDataFromJsonFile<Plan>(seedFilePath, "plans.json");
                    if (plans.Count > 0)
                    {
                        context.Plans.AddRange(plans);
                        logger.LogInformation($"Seeded Plans data Sucessfully : Plans Count = {plans.Count}");
                    }
                }

                if (context.ChangeTracker.HasChanges())
                    await context.SaveChangesAsync(ct);

            }
            catch (Exception)
            {
                logger.LogError($"Error occurred while seeding Plans data");
                throw;
            }

        }

        private static List<T> LoadDataFromJsonFile<T>(string FolderPath, string FileName)
        {
            var filepath = Path.Combine(FolderPath, FileName);
            if (!System.IO.File.Exists(filepath))
                throw new FileNotFoundException($"Seed Data File Not Found : {filepath}");

            var data = System.IO.File.ReadAllText(filepath);

            var options = new JsonSerializerOptions()
            {
                PropertyNameCaseInsensitive = true
            };

            options.Converters.Add(new JsonStringEnumConverter());

            return JsonSerializer.Deserialize<List<T>>(data) ?? [];
        }
    }
}
