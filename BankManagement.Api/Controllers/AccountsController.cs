using Microsoft.AspNetCore.Mvc;

namespace BankManagement.Api.Controllers
{
    [ApiController]
    [Route("api/accounts")]
    public class AccountsController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return Ok("Bank Account API working v2 !!");
        }
    }
}
