using Microsoft.AspNetCore.Mvc;

namespace FoodAIAgent.Controllers
{
    public class FoodAIController : Controller
    {
        private readonly OpenAIService _aiService;
        public FoodAIController(OpenAIService aiService)
        {
            _aiService = aiService;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Ask(string message)
        {
            var response = await _aiService.AskAI(message);
            return Json(new { reply = response });
        }
    }
}
