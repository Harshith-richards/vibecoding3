using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace Platform.API.Hubs;

[Authorize]
public sealed class NotificationHub : Hub
{
    public async Task BroadcastRiskAlert(string message)
    {
        await Clients.All.SendAsync("risk-alert", message);
    }
}
