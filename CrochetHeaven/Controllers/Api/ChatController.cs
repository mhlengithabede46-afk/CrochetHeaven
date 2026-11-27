using System.Web.Http; // ✅ Use Web API
using System.Threading.Tasks;
using System.Net.Http;
using System.Web.Http.Description;
using System;

namespace CrochetHeaven.Controllers.Api
{
    [System.Web.Http.RoutePrefix("api/chat")] // ✅ Explicitly reference Web API attribute
    public class ChatController : ApiController
    {
        [System.Web.Http.HttpPost]
        [System.Web.Http.Route("ask")]
        public IHttpActionResult Ask([FromBody] ChatRequest request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.Message))
                return BadRequest("Invalid message.");

            // Simulated AI response for now
            string response = $"You said: {request.Message}";

            return Ok(new { reply = response });
        }
    }

    public class ChatRequest
    {
        public string Message { get; set; }
    }
}
