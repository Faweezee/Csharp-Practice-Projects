using System;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace _1._1_HealthRiskCalculator_ConsApp
{
    public class WebUser
    {
        public string Name { get; set; }
    }
    internal class ApiService
    {
        // HttpClient is your web browser. 
        // We make it 'static readonly' so we reuse the same connection.
        private static readonly HttpClient client = new HttpClient();

        // 'async Task' means this work happens in the background.
        public async Task<List<string>> GetNamesFromWeb()
        {
            string url = "https://jsonplaceholder.typicode.com/users";
            List<string> newNames = new List<string>();

            try
            {
                // 'await' tells the app to pause here and wait for the download.
                string jsonData = await client.GetStringAsync(url);

                var options = new JsonSerializerOptions();
                options.PropertyNameCaseInsensitive = true;

                // Turn the JSON text into a list of C# objects.
                List<WebUser> webUsers = JsonSerializer.Deserialize<List<WebUser>>(jsonData, options);

                // Pull out just the names.
                if (webUsers != null)
                {
                    foreach (WebUser user in webUsers)
                    {
                        newNames.Add(user.Name);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("WEB ERROR: " + ex.Message);
            }

            return newNames;
        }
    }
}