using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace _0317
{
    public class ServerConnection
    {
        HttpClient client = new();

        public ServerConnection(string url)
        {
            client.BaseAddress = new Uri(url);
        }

        public async Task<Geckos> GetGeckos()
        {
            try
            {
                HttpResponseMessage response = await client.GetAsync("/geckos");
                response.EnsureSuccessStatusCode();
                string result = await response.Content.ReadAsStringAsync();
                Geckos allGeckos = JsonSerializer.Deserialize<Geckos>(result);
                return allGeckos;
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                return null;
            }
        }
        public async Task<bool> DeleteGecko()
        {
            try
            {
                HttpResponseMessage response = await client.DeleteAsync("/gecko");
                response.EnsureSuccessStatusCode();
                return true;
            }
            catch (Exception e)
            {

                Console.WriteLine(e.Message);
                return false;
            }
        }

        public async Task<bool> CreateGecko(string newGecko)
        {
            try
            {
                var jsonData = new { gecko = newGecko };
                string jsonString = JsonSerializer.Serialize(jsonData);
                StringContent content = new StringContent(jsonString, Encoding.UTF8, "application/json");
                HttpResponseMessage response = await client.PostAsync("/gecko", content);
                response.EnsureSuccessStatusCode();
                return true;
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                return false;
            }
        }

        public async Task<Gecko> GetLeopardGecko()
        {
            try
            {
                HttpResponseMessage response = await client.GetAsync("/leopardgecko");
                response.EnsureSuccessStatusCode();
                string result = await response.Content.ReadAsStringAsync();
                Gecko geckotemp = JsonSerializer.Deserialize<Gecko>(result);
                return geckotemp;
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                return null;
            }
        }
    }
}
