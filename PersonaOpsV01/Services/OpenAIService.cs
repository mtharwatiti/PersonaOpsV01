using Microsoft.Extensions.Options;
using Microsoft.Net.Http.Headers;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
namespace PersonaOpsV01.Services
{
    public class OpenAIService
    {
        HttpClient _http;
        MyOpenAIDetails _openai;

        public OpenAIService(HttpClient http, IOptions<MyOpenAIDetails> openoptions)
        {
            _http = http;
            _openai = openoptions.Value;
            
            _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _openai.APIKey);
            
            //OR

            //_http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _openai.APIKey);
            //_http.DefaultRequestHeaders.Add("HTTP-Referer", "https://yourapp.com");
            //_http.DefaultRequestHeaders.Add("X-Title", "PersonaOps");

        }

        public async Task<(string name, JsonElement raw)> GenerateChat(string _name,string _prompt)
        {
            var req = new
            {
                model = "gpt-4o-mini",
                messages = new[] 
                {
                    new{role="system",content=_name },
                    new{role="user",content=_prompt },
                }
            };
            //
            var body = new StringContent(JsonSerializer.Serialize(req), Encoding.UTF8, "application/json");
            //
            var res = await _http.PostAsync("https://api.openai.com/v1/chat/completions",body);
            
            //OR
            //var res = await _http.PostAsync("https://openrouter.ai/api/v1/chat/completions", body);

            //
            var txt =await res.Content.ReadAsStringAsync();
            //
            var doc=JsonDocument.Parse(txt);
            //
            string content = "";
            if (doc.RootElement.TryGetProperty("choices", out var choices) && choices.GetArrayLength() > 0)
            {
                var message = choices[0].GetProperty("message");
                if (message.TryGetProperty("content", out var c)) content = c.GetString();
            }
            //

            //for debugging
            Console.WriteLine("=== REQUEST SENT ===");
            Console.WriteLine(JsonSerializer.Serialize
                (req, new JsonSerializerOptions { WriteIndented = true }));

            Console.WriteLine("=== RAW RESPONSE ===");
            Console.WriteLine(txt);
            //
            return (content, doc.RootElement);
        }
        //
        public async Task<JsonElement> ModerateAsync(string input)
        {
            var body = new StringContent(JsonSerializer.Serialize(new { input }), Encoding.UTF8, "application/json");
            var res = await _http.PostAsync("https://api.openai.com/v1/moderations", body);
            var txt = await res.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(txt);
            return doc.RootElement.Clone();
        }
    }
}
