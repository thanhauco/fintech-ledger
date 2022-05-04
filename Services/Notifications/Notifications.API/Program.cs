var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddTransient<IEmailService, EmailService>();
var app = builder.Build();
app.MapControllers();
app.Run();