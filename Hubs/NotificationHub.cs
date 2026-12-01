using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace TurfTime.Web.Hubs
{
    [Authorize]
    public class NotificationHub : Hub
    {
        public override async Task OnConnectedAsync()
        {
            if (Context.User != null && Context.User.IsInRole("Owner"))
                await Groups.AddToGroupAsync(Context.ConnectionId, "Owners");

            await base.OnConnectedAsync();
        }
    }
}