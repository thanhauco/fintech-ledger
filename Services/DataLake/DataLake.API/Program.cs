var builder = WebApplication.CreateBuilder(args);
builder.Services.AddHostedService<ParquetWriter>();
var app = builder.Build();
app.Run();