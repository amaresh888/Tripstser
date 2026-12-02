using Microsoft.AspNetCore.SignalR;
using System.Threading.Tasks;

namespace Tripster_2.Hubs
{
    public class ChatHub : Hub   
    {
        public async Task SendMessage(string user, string message)
        {
            string reply;

            switch (message.ToLower())
            {
                case "hi":
                case "hello":
                    reply = "Welcome to Tripster Hotels! 👋";
                    break;

                case "book":
                case "how to book":
                    reply = "To book a hotel, go to the Hotels page, select your hotel and choose your dates.";
                    break;

                case "my bookings":
                    reply = "Here are your current bookings (feature coming soon).";
                    break;

                default:
                    reply = "Please ask about hotel booking or our services.";
                    break;
            }

            
            await Clients.Caller.SendAsync("ReceiveMessage", user, message);
          
            await Clients.Caller.SendAsync("ReceiveMessage", "TripsterBot 🤖", reply);
        }
    }
}
