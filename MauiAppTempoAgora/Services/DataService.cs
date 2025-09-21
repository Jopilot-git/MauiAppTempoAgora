using  MauiAppTempoAgora.Models;
using Newtonsoft.Json.Linq;

namespace MauiAppTempoAgora.Services
{
    public class DataService
    {
        public static async Task<Tempo?> GetPrevisao(string cidade) 
        {
            Tempo? t = null;

            string chave = "d6aa8381bb6a665d5a69915d869c5739";

            string url = $"https://api.openweathermap.org/data/2.5/weather?" +
                         $"q={cidade}&units=metric&appid={chave}";

            using (HttpClient client = new HttpClient()) 
            {
                // Try/Catch para tratamento de conexão com a internet

                
                try
                {
                    HttpResponseMessage resp = await client.GetAsync(url);

                    if (resp.IsSuccessStatusCode)
                    {
                        string json = await resp.Content.ReadAsStringAsync();


                        var rascunho = JObject.Parse(json);

                        DateTime time = new();
                        DateTime sunrise = time.AddSeconds((double)rascunho["sys"]["sunrise"]).ToLocalTime();
                        DateTime sunset = time.AddSeconds((double)rascunho["sys"]["sunset"]).ToLocalTime();

                        t = new()
                        {
                            lat = (double)rascunho["coord"]["lat"],
                            lon = (double)rascunho["coord"]["lon"],
                            description = (string)rascunho["weather"][0]["description"],
                            main = (string)rascunho["weather"][0]["main"],
                            temp_min = (double)rascunho["main"]["temp_min"],
                            temp_max = (double)rascunho["main"]["temp_max"],
                            speed = (double)rascunho["wind"]["speed"],
                            sunrise = sunrise.ToString("HH:mm"),
                            sunset = sunset.ToString("HH:mm"),
                            visibility = (int)rascunho["visibility"],


                        }; //Fecha objeto do tempo

                    }// Fecha o If se o Status do servidor foi de sucesso

                    //verifica se a cidade não foi encontrada

                    if (resp.StatusCode == System.Net.HttpStatusCode.NotFound)
                    {
                        await Application.Current.MainPage.DisplayAlert("Aviso", "A cidade não foi encontrada.", "OK");

                    }
                    
                }

                catch (HttpRequestException)
                {
                    await Application.Current.MainPage.DisplayAlert("Ops", "Sem conxão com a internet", "Ok");

                } // Fecha o Catch


            } // Fecha laço using
            
            return t;
        
        }

        private static async Task DisplayAlert(string v1, object message, string v2)
        {
            throw new NotImplementedException();
        }
    }
}
