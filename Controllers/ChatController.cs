// using Microsoft.AspNetCore.Mvc;
// using WebApi.Models;
// using WebApi.Services;

// namespace WebApi.Controllers;

// [ApiController]
// [Route("api/[controller]")]
// public class ChatController : BaseController
// {

//     private readonly GroqService _groqService;
//     private readonly ILogger<ChatController> _logger;

//     public ChatController(GroqService groqService, ILogger<ChatController> logger)
//     {
//         _groqService = groqService;
//         _logger = logger;
//     }

//     [HttpPost]
//     public async Task<IActionResult> Ask([FromBody] ChatRequest request)
//     {
//         if (string.IsNullOrWhiteSpace(request.Prompt))
//             return BadRequest("Prompt không được để trống.");

//         try
//         {
//             var product = await Provider.Product.GetProducts();
//             var contextData = string.Join("\n", product.Select(p =>
//                 $"-Tên: {p.Name}, Giá: {p.Price:N0}đ, Mô tả: {p.Description}, Danh mục: {p.Category}, Số lượng: {p.Quantity}"));
//             var result = await _groqService.GetChatCompletionAsync(request.Prompt, contextData);
//             result = result.Replace("\n"," ");
//             result = result.Replace("\n", "<br/>");
//             return Ok(new { prompt = request.Prompt, result });
//         }
//         catch (GroqQuotaExceededException ex)
//         {
//             return StatusCode(429, new { error = ex.Message });
//         }
//         catch (GroqApiException ex)
//         {
//             return BadRequest(new { error = ex.Message });
//         }
//         catch (Exception ex)
//         {
//             _logger.LogError(ex, "Unhandled error");
//             return StatusCode(500, new { error = "Đã xảy ra lỗi. Vui lòng thử lại." });
//         }
//     }
// }