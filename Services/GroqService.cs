// using System.Text;
// using System.Text.Json;
// // using Microsoft.Extensions.AI;
// using Newtonsoft.Json.Linq;

// namespace WebApi.Services;

// public class GroqService
// {
//     private readonly HttpClient _httpClient;
//     private readonly IConfiguration _config;
//     private readonly ILogger<GroqService> _logger;

//     public GroqService(HttpClient httpClient, IConfiguration config, ILogger<GroqService> logger)
//     {
//         _httpClient = httpClient;
//         _config = config;
//         _logger = logger;
//     }

//     public async Task<string> GetChatCompletionAsync(string prompt, string? contextData = null)
//     {
//         if (string.IsNullOrWhiteSpace(prompt))
//             throw new ArgumentException("Prompt không được để trống.");

//         var apiKey = _config["Groq:ApiKey"]
//             ?? throw new InvalidOperationException("Chưa cấu hình Groq API key.");

//         var baseUrl = _config["Groq:BaseUrl"]
//             ?? "https://api.groq.com/openai/v1/chat/completions";

//         var model = _config["Groq:Model"]
//             ?? "llama-3.3-70b-versatile";

//         _httpClient.DefaultRequestHeaders.Clear();
//         _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {apiKey}");

//         var fullPrompt = contextData != null
//         ? $"""
//           Dưới đây là dữ liệu từ hệ thống:
//           {contextData}
          
//           Dựa vào dữ liệu trên, hãy trả lời câu hỏi sau:
//           {prompt}
//           """
//         : prompt;

//         var requestBody = new
//         {
//             model = model,
//             messages = new object[]
//     {
//         new {
//             role = "system",
//             content = "Bạn là trợ lý tư vấn bán hàng. Chỉ trả lời dựa trên dữ liệu sản phẩm được cung cấp. Trả lời bằng tiếng Việt, ngắn gọn và thân thiện."
//         },
//         new { role = "user", content = fullPrompt }
//     }
//         };

//         var response = await _httpClient.PostAsJsonAsync(baseUrl, requestBody);
//         var responseBody = await response.Content.ReadAsStringAsync();

//         if ((int)response.StatusCode == 429)
//         {
//             _logger.LogWarning("Groq quota exceeded: {Body}", responseBody);
//             throw new GroqQuotaExceededException("Groq API hết quota. Vui lòng thử lại sau.");
//         }

//         if ((int)response.StatusCode == 401)
//         {
//             _logger.LogError("Groq invalid API key");
//             throw new GroqApiException("API key không hợp lệ.");
//         }

//         if (!response.IsSuccessStatusCode)
//         {
//             _logger.LogError("Groq error {StatusCode}: {Body}", response.StatusCode, responseBody);
//             throw new GroqApiException($"Groq API lỗi ({(int)response.StatusCode}).");
//         }

//         var json = JObject.Parse(responseBody);
//         return json["choices"]?[0]?["message"]?["content"]?.ToString()
//                ?? "Không có phản hồi từ AI.";
//     }
// }

// public class GroqQuotaExceededException : Exception
// {
//     public GroqQuotaExceededException(string message) : base(message) { }
// }

// public class GroqApiException : Exception
// {
//     public GroqApiException(string message) : base(message) { }
// }