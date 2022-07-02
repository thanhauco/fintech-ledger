builder.Services.AddKafka(k =>
{
    k.Topic = "transactions";
    k.BootstrapServers = "kafka:9092";
    k.GroupId = "analytics-group";
});