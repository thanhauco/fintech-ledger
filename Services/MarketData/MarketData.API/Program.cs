var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSignalR();
builder.Services.AddHostedService<FeedService>();
var app = builder.Build();
app.MapHub<MarketHub>("/market");
app.Run();