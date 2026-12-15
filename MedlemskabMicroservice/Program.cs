using MedlemskabMicroservice.MedlemskabRepositories;
using MedlemskabMicroservice.MedlemskabServices;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Serializers;
using MongoDB.Driver;
using System.Text;
using MedlemskabMicroservice.MedlemskabMessaging;
using RabbitMQ.AMQP.Client;
using RabbitMQ.AMQP.Client.Impl;
using NLog;
using NLog.Web;

//Angiver Guid som standardformat hos driveren
BsonSerializer.RegisterSerializer(new GuidSerializer(GuidRepresentation.Standard));

//NLog opsættelse
var logger = NLog.LogManager.Setup().LoadConfigurationFromAppSettings()
    .GetCurrentClassLogger();
logger.Debug("start min service");

try
{

    var builder = WebApplication.CreateBuilder(args);

//Opretter forbindelse til RabbitMQ
    ConnectionSettings settings = ConnectionSettingsBuilder.Create()
        .Uri(new Uri(builder.Configuration["RabbitMQ:BrokerUri"]))
        .ContainerId("tutorial-send")
        .Build();

    IEnvironment environment = AmqpEnvironment.Create(settings);
    IConnection connection = await environment.CreateConnectionAsync();

//Opretter kø med navnet "medlem-oprettet"
    IManagement management = connection.Management();
    IQueueSpecification queue = management.Queue("medlem-oprettet").Type(QueueType.QUORUM);
    await queue.DeclareAsync();

// Deklarerer en topic exchange til "hold-events".
// Binder den eksisterende kø HoldQueue til exchangen, så køen modtager
// alle beskeder, hvis routing key matcher "hold.*" 
    await management.Exchange("hold-events")
        .Type(ExchangeType.TOPIC)
        .DeclareAsync();

    await management.Binding()
        .SourceExchange("hold-events")
        .DestinationQueue("HoldQueue")
        .Key("hold.*")
        .BindAsync();

//Binding til progression
    await management.Exchange("progression-events")
        .Type(ExchangeType.TOPIC)
        .DeclareAsync();

    await management.Binding()
        .SourceExchange("progression-events")
        .DestinationQueue("ProgressionQueue")
        .Key("progression.*")
        .BindAsync();

//Binding til identity
    await management.Exchange("identity-events")
        .Type(ExchangeType.TOPIC)
        .DeclareAsync();

    await management.Binding()
        .SourceExchange("identity-events")
        .DestinationQueue("IdentityQueue")
        .Key("identity.*")
        .BindAsync();


//rabbitMQ connection registreret som service.
    builder.Services.AddSingleton(connection);
    builder.Services.AddSingleton<IRabbitMqPublisher, RabbitMqPublisher>();
    builder.Services.AddHostedService<HoldTilmeldtConsumer>();
    builder.Services.AddHostedService<TræningsLogOprettetConsumer>();
    builder.Services.AddHostedService<IdentityOprettetConsumer>();

//Opsætter connectionstring og database navn
    var connectionString = builder.Configuration["MongoDB:ConnectionString"]
                           ?? throw new InvalidOperationException("MongoDb ConnectionString er ikke konfigureret");
    var databaseName = builder.Configuration["MongoDB:DatabaseName"]
                       ?? throw new InvalidOperationException("MongoDb DatabaseName er ikke konfigureret");

//Registrerer database services
    builder.Services.AddSingleton<IMongoClient>(db => new MongoClient(connectionString));

    builder.Services.AddSingleton<IMongoDatabase>(db =>
        db.GetRequiredService<IMongoClient>().GetDatabase(databaseName));

//Repository og service
    builder.Services.AddSingleton<IMedlemskabRepository, MedlemskabRepository>();
    builder.Services.AddSingleton<IMedlemskabService, MedlemskabService>();

//NLog 
    builder.Logging.ClearProviders();
    builder.Host.UseNLog();
    builder.Services.AddHealthChecks();
    




    builder.Services.AddControllers();

    builder.Services.AddOpenApi();

    var app = builder.Build();
    
    //Healthcheck
    app.MapHealthChecks("/Health");
// Configure the HTTP request pipeline.
    if (app.Environment.IsDevelopment())
    {
        app.MapOpenApi();
    }

    app.UseHttpsRedirection();

    app.UseAuthorization();

    app.MapControllers();

    app.Run();
}
catch (Exception ex)
{
    logger.Error(ex, "Stopped program because of exception");
    throw;
}
finally
{
    NLog.LogManager.Shutdown();
}
