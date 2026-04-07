using Newtonsoft.Json;
using System.Net.Http.Headers;
using System.Text;

public class OpenAIService
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _config;

    private readonly  string baseUrl;
	public OpenAIService(IHttpClientFactory factory, IConfiguration config)
	{
		_config = config;
		_httpClient = factory.CreateClient();

		var apiKey = _config["AI:ApiKey"];
		baseUrl = _config["AI:BaseUrl"];

		_httpClient.BaseAddress = new Uri(baseUrl);
		_httpClient.DefaultRequestHeaders.Authorization =
			new AuthenticationHeaderValue("Bearer", apiKey);
	}

	public async Task<string> AskAI(string message)
    {
        var requestBody = new
        {
            model = _config["AI:Model"],
            messages = new[]
            {
              new { role = "system", content = @"You are FoodHelper, a food-only assistant.

Rules:
- Answer ONLY food-related questions.
- If the question is NOT about food, reply ONLY with:
  'I can help only with food suggestions, meals, and recipes.'
- Do NOT provide any extra information.
- Do NOT answer general knowledge questions.
- Keep answers short.
- When suggesting food, suggest 3-5 items." },
                new { role = "user", content = message }
            }
        };

        var content = new StringContent(
            JsonConvert.SerializeObject(requestBody),
            Encoding.UTF8,
            "application/json"
        );

        var response = await _httpClient.PostAsync(baseUrl + "/chat/completions", content);
        var result = await response.Content.ReadAsStringAsync();
        dynamic json = JsonConvert.DeserializeObject(result);
        return json.choices[0].message.content.ToString();
    }
}