var builder = WebApplication.CreateBuilder(args);
builder.Services.AddHangfire(x => x.UseSqlServerStorage("..."));
builder.Services.AddHangfireServer();
var app = builder.Build();
app.UseHangfireDashboard();
RecurringJob.AddOrUpdate<EndOfDayJob>("eod", x => x.Execute(), Cron.Daily);