using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Text.Json;

public class SpeechService
{
    private readonly string _apiKey = "API_KEY";

    public async Task<string> ConvertSpeechToText(string filePath)
    {
        if (!File.Exists(filePath))
            return "Dosya bulunamadı!";

        using var client = new HttpClient();
        client.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Token", _apiKey);

        using var fileStream = File.OpenRead(filePath);
        var content = new StreamContent(fileStream);
        content.Headers.ContentType =
            new System.Net.Http.Headers.MediaTypeHeaderValue("audio/mp3");

        var response = await client.PostAsync("https://api.deepgram.com/v1/listen", content);
        var json = await response.Content.ReadAsStringAsync();

        var doc = JsonDocument.Parse(json);

        var transcript = doc.RootElement
            .GetProperty("results")
            .GetProperty("channels")[0]
            .GetProperty("alternatives")[0]
            .GetProperty("transcript")
            .GetString();

        return transcript;
    }
}
