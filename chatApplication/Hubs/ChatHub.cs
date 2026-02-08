using chatApplication.Data;
using chatApplication.Models;
using Microsoft.AspNetCore.SignalR;

namespace chatApplication.Hubs
{
    public class ChatHub:Hub
    {
        private static Dictionary<int, string> OnlineUsers = new();
        private readonly AppDbContext _db;

        public ChatHub(AppDbContext db)
        {
            _db = db;
        }

        public override Task OnConnectedAsync()
        {
            var userId = int.Parse(Context.GetHttpContext().Request.Query["userId"]);
            OnlineUsers[userId] = Context.ConnectionId;
            return base.OnConnectedAsync();
        }

        public async Task SendMessage(int senderId, int receiverId, string message)
        {
            var msg = new Message
            {
                SenderId = senderId,
                ReceiverId = receiverId,
                Text = message,
                SentAt = DateTime.UtcNow
            };

            _db.Messages.Add(msg);
            _db.SaveChanges();

            if (OnlineUsers.ContainsKey(receiverId))
            {
                await Clients.Client(OnlineUsers[receiverId]).SendAsync("ReceiveMessage", senderId, message);
            }
        }

        public async Task UserTyping(int senderId, int receiverId)
        {
            if (OnlineUsers.ContainsKey(receiverId))
            {
                await Clients.Client(OnlineUsers[receiverId])
                    .SendAsync("UserTyping", senderId);
            }
        }

        public async Task UserStoppedTyping(int senderId, int receiverId)
        {
            if (OnlineUsers.ContainsKey(receiverId))
            {
                await Clients.Client(OnlineUsers[receiverId])
                    .SendAsync("UserStoppedTyping", senderId);
            }
        }

    }
}
