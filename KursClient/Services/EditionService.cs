
using KursClient.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;

namespace KursClient.Services
{
    public class EditionService : BaseService<Edition>
    {
        private HttpClient httpClient;
        public EditionService()
        {
            httpClient = new HttpClient();
            httpClient.DefaultRequestHeaders.Add("Authorization",
               "Bearer " + RegisterUser.access_token);
        }
        public override async Task Add(Edition obj)
        {
            try
            {
                JsonContent content = JsonContent.Create(obj);
                using var response = await httpClient.PostAsync("https://localhost:7229/api/Chitateli", content);
                string responseText = await response.Content.ReadAsStringAsync();
                if (responseText != null)
                {
                    Edition resp = JsonSerializer.Deserialize<Edition>(responseText!)!;
                    if (resp == null) MessageBox.Show(responseText);
                }
            }
            catch { }
        }

        public override async Task Delete(Edition obj)
        {
            using var response = await httpClient.DeleteAsync($"https://localhost:7229/api/Chitateli/{obj.EditionId}");

        }

        public override async Task<List<Edition>> GetAll()
        {
            return (await httpClient.GetFromJsonAsync<List<Edition>>("https://localhost:7229/api/Chitateli"))!;
        }


        public override Task<List<Edition>> Search(string str)
        {
            throw new NotImplementedException();
        }

        public override async Task Update(Edition obj)
        {
            try
            {
                JsonContent content = JsonContent.Create(obj);
                using var response = await httpClient.PutAsync($"https://localhost:7229/api/Chitateli/{obj.EditionId}", content);
                string responseText = await response.Content.ReadAsStringAsync();
                if (responseText != null)
                {
                    Edition resp = JsonSerializer.Deserialize<Edition>(responseText!)!;
                    if (resp == null) MessageBox.Show(responseText);
                }

            }
            catch { }
        }
    }
}
