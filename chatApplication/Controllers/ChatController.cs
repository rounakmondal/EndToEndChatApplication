using chatApplication.Data;
using Microsoft.AspNetCore.Http;
using chatApplication.Models;
using Microsoft.AspNetCore.Mvc;

namespace chatApplication.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ChatController : ControllerBase
    {
        private readonly AppDbContext _db;

        public ChatController(AppDbContext db)
        {
            _db = db;
        }

        [HttpGet("messages")]
        public IActionResult GetMessages(int user1, int user2)
        {
            var messages = _db.Messages
                .Where(m => (m.SenderId == user1 && m.ReceiverId == user2) ||
                            (m.SenderId == user2 && m.ReceiverId == user1))
                .OrderBy(m => m.SentAt)
                .ToList();

            return Ok(messages);
        }
    }
}
