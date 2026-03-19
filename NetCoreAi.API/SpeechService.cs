using System.Text.Json;
using Microsoft.Extensions.Configuration;

namespace NetCoreAi.API
{
    public class SpeechService
    {
        private readonly IConfiguration _configuration;

        public SpeechService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task<string> ConvertSpeechToText(string filePath)
        {
            var apiKey = _configuration["Deepgram:ApiKey"];

            using var client = new HttpClient();
            client.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue("Token", apiKey);

            using var fileStream = File.OpenRead(filePath);
            var content = new StreamContent(fileStream);
            content.Headers.ContentType =
                new System.Net.Http.Headers.MediaTypeHeaderValue("audio/mp3");

            var response = await client.PostAsync("https://api.deepgram.com/v1/listen", content);
            var json = await response.Content.ReadAsStringAsync();

            Console.WriteLine(json);

            try
            {
                var doc = JsonDocument.Parse(json);

                if (!doc.RootElement.TryGetProperty("results", out var results))
                    return "Sonuç bulunamadı";

                var channels = results.GetProperty("channels");

                if (channels.GetArrayLength() == 0)
                    return "Kanal yok";

                var alternatives = channels[0].GetProperty("alternatives");

                if (alternatives.GetArrayLength() == 0)
                    return "Alternatif yok";

                var transcript = alternatives[0].GetProperty("transcript").GetString();

                return transcript ?? "Boş sonuç";
            }
            catch (Exception ex)
            {
                return "Hata: " + ex.Message + "\nJSON:\n" + json;
            }
        }
    }
}