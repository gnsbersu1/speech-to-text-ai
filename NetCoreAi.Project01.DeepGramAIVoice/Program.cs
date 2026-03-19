var service = new SpeechService();

Console.WriteLine("Ses dosya yolu gir:");
var path = Console.ReadLine();

var result = await service.ConvertSpeechToText(path);

Console.WriteLine("\nSONUÇ:\n");
Console.WriteLine(result);

// dosyaya kaydet (BONUS 🔥)
File.WriteAllText("result.txt", result);