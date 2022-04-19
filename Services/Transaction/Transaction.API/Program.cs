builder.Services.AddMassTransit(x =>
{
    x.AddSagaStateMachine<TransferStateMachine, SagaState>()
     .MongoDbRepository(r =>
     {
         r.Connection = "mongodb://mongo";
         r.DatabaseName = "sagas";
     });
    x.UsingRabbitMq();
});