using EmailRateLimitApi.Models;
using EmailRateLimitApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace EmailRateLimitApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmailController : ControllerBase
    {
        private readonly IEmailService _service;

        public EmailController(IEmailService service)
        {
            _service = service;
        }

        [HttpPost]
        public IActionResult Post([FromBody] EmailRequest request)
        {
            var result = _service.Handle(request.Email);

            if (!result.success)
            {
                if (result.lastValid != null)
                {
                    return StatusCode(429, new
                    {
                        message = result.error,
                        latestValidRequest = result.lastValid
                    });
                }

                return BadRequest(new { message = result.error });
            }

            return Ok(result.response);
        }
    }
}
