using Serilog;

Log.Logger = new LoggerConfiguration()
    .WriteTo.Seq("http://seq:5341")
    .CreateLogger();

builder.Host.UseSerilog();