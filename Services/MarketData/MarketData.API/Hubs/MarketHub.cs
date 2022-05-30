using Microsoft.AspNetCore.SignalR;

public class MarketHub : Hub
{
    public async Task Subscribe(string symbol)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, symbol);
    }
}