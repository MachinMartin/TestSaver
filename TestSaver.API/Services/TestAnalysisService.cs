using System.Text;
using System.Text.Json;
using TestSaver.API.Entities;

namespace TestSaver.API.Services
{
    public class TestAnalysisService
    {
        private readonly string _apiKey;
        public TestAnalysisService(IConfiguration config)
        {
            _apiKey = config["Groq"];
        }

        private readonly HttpClient _http = new();
        private const string ApiUrl = "https://api.groq.com/openai/v1/chat/completions";

        public async Task<string> AnalyzeAsync(string results)
        {
            var json = JsonSerializer.Serialize(results);

            var prompt = $$$"""
            
            You are a senior QA automation analyst and software reliability engineer.
            You will receive a JSON of a batch of automated test results. Your task is to analyze the data, detect patterns, identify recurring problems
            Use the following response structure: A two line max summery of the checked tests results

            Important rules:

            1. Do not invent facts that are not supported by the input data.
            2. Prioritize issues based on frequency
            3. Use clear, professional English.
            4. If all tests passed, still provide useful insights about performance, skipped tests
            5. If the same test appears multiple times with different statuses, mention it as a possible flaky test candidate.
            6. Return ONLY plain text.
            7. Do not return JSON.
            8. Do not use markdown code blocks or emojis.

            Here is the batch of test results to analyze:
            
            """ +json;

            var body = new
            {
                model = "openai/gpt-oss-20b",
                max_tokens = 1024,
                messages = new[]{
                new { role = "system", content = "You are a QA analyst with 10+ years of experience reviewing automated test results... Answer with high level lenguage with a detail" },
                new { role = "user", content = prompt }
                }
            };

            var req = new HttpRequestMessage(HttpMethod.Post, ApiUrl);
            req.Headers.Add("Authorization", "Bearer " + _apiKey);
            req.Headers.Add("anthropic-version", "2023-06-01");
            req.Content = new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json");

            var res = await _http.SendAsync(req);
            var resJson = await res.Content.ReadAsStringAsync();

            // Extraer el texto de la respuesta
            var doc = JsonDocument.Parse(resJson);

            string rawAiResponse = doc.RootElement
                .GetProperty("choices")[0]
                .GetProperty("message")
                .GetProperty("content")
                .GetString() ?? "No analysis available";

           

            return rawAiResponse;
            
        }
    }
}
