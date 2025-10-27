using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using CreditDataHub.Application.Interfaces;

namespace CreditDataHub.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class AdminController : ControllerBase
    {
        private readonly IAdminService _adminService;

        public AdminController(IAdminService adminService)
        {
            _adminService = adminService;
        }

        [HttpPost("recharge")]
        public async Task<IActionResult> RechargeBalance(string email, decimal amount)
        {
            var result = await _adminService.RechargeBalanceAsync(email, amount);
            return result ? Ok("Balance updated.") : NotFound("User not found.");
        }

        [HttpGet("logs")]
        public async Task<IActionResult> GetRequestLogs()
        {
            var logs = await _adminService.GetRequestLogsAsync();
            return Ok(logs);
        }
    }
}
