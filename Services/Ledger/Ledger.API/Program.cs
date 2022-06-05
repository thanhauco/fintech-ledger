builder.Services.AddHealthChecks()
    .AddMongoDb(builder.Configuration["Mongo:ConnectionString"])
    .AddEventStore(builder.Configuration["EventStore:ConnectionString"]);