var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddMassTransit(x => x.UsingRabbitMq());
var app = builder.Build();
app.MapControllers();
app.Run();