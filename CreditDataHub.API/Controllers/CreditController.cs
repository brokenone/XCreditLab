using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using CreditDataHub.Application.Interfaces;

namespace CreditDataHub.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class CreditController : ControllerBase
    {
        private readonly ICreditService _creditService;
        public CreditController(ICreditService creditService) => _creditService = creditService;

        private Guid GetUserId()
        {
            var sub = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? User.FindFirst("sub")?.Value;
            if (!Guid.TryParse(sub, out var id)) throw new InvalidOperationException("Invalid token subject");
            return id;
        }

        [HttpGet("person/{ssn}")]
        public async Task<IActionResult> GetPerson(string ssn)
        {
            var userId = GetUserId();
            var ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
            var dto = await _creditService.GetPersonBySsnAsync(ssn, userId, ip);
            if (dto == null) return NotFound();
            return Ok(dto);
        }

        [HttpGet("company/{ssn}")]
        public async Task<IActionResult> GetCompany(string ssn)
        {
            var userId = GetUserId();
            var ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
            var dto = await _creditService.GetCompanyBySsnAsync(ssn, userId, ip);
            if (dto == null) return NotFound();
            return Ok(dto);
        }
    }
}
