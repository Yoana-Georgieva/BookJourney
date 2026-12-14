using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookJourney.Controllers
{
    [Authorize]
    public class ToolsController : Controller
    {
        [HttpGet]
        public IActionResult UploadTest()
        {
            return View();
        }
    }
}
