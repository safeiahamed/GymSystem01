using GymSystem.Contexts;
using GymSystem.Entities;
using System.Text.Json;

namespace GymSystem.DataSeeding
{
    public static class GymDataSeeding
    {
        public static async Task Seedasync(GymDbContext dbContext,string seedPath,CancellationToken ct = default)
        {
            if(!dbContext.Plans.Any())
            {
                try
                {
                    var plans = LoadDataFromJsonFile<Plan>("plans.json", seedPath);
                    dbContext.AddRange(plans);
                    await dbContext.SaveChangesAsync();
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }
            
        }
        public static IEnumerable<T> LoadDataFromJsonFile<T>(string fileName,string folderPath)
        {
            var filePath = Path.Combine(folderPath, fileName);
            if(!File.Exists(filePath))
            {
                throw new FileNotFoundException("Seeding Failed");
            }
            var jsonData = File.ReadAllText(filePath);
            var options = new JsonSerializerOptions()
            {
                PropertyNameCaseInsensitive = true
            };
            return JsonSerializer.Deserialize<IEnumerable<T>>(jsonData)??[];
        }
    }
}
