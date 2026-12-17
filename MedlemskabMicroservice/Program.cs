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
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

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
        .Uri(new Uri(builder.Configuration["RabbitMQ:BrokerUri"]
                     ?? throw new InvalidOperationException(
                         "RabbitMQ:BrokerUri mangler i konfigurationen")))
        .ContainerId("tutorial-send")
        .Build();

    IEnvironment environment = AmqpEnvironment.Create(settings);
    IConnection connection = await environment.CreateConnectionAsync();

//Opretter kø med navnet "medlem-oprettet"
    IManagement management = connection.Management();
    IQueueSpecification queue = management.Queue("medlem-oprettet").Type(QueueType.QUORUM);
    await queue.DeclareAsync();

// ---------- Opretter IdentityQueue ----------
    IEnvironment identityEnv = AmqpEnvironment.Create(settings);
    IConnection identityConnection = await identityEnv.CreateConnectionAsync();
    
    IManagement identityManagement = identityConnection.Management();
    IQueueSpecification identityQueue = identityManagement.Queue("IdentityQueue").Type(QueueType.QUORUM);
    await identityQueue.DeclareAsync();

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
    
    // ---------- JWT Authentication ----------

    var jwtKey = builder.Configuration["JwtSettings:Key"]
                 ?? throw new InvalidOperationException(
                     "JwtSettings:Key mangler i konfigurationen.");

    if (Encoding.UTF8.GetByteCount(jwtKey) < 32)
    {
        throw new InvalidOperationException(
            "JWT-nøglen skal være mindst 32 bytes.");
    }

    var jwtIssuer = builder.Configuration["JwtSettings:Issuer"]
                    ?? throw new InvalidOperationException(
                        "JwtSettings:Issuer mangler.");

    var jwtAudience = builder.Configuration["JwtSettings:Audience"]
                      ?? throw new InvalidOperationException(
                          "JwtSettings:Audience mangler.");

    builder.Services
        .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
        .AddJwtBearer(options =>
        {
            options.MapInboundClaims = false;

            options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidIssuer = jwtIssuer,

                ValidateAudience = true,
                ValidAudience = jwtAudience,

                ValidateLifetime = true,
                ClockSkew = TimeSpan.Zero,

                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(jwtKey)),

                RoleClaimType = "role",
                NameClaimType = "name"
            };
        });

    builder.Services.AddAuthorization();

    var app = builder.Build();
    
// Configure the HTTP request pipeline.
    if (app.Environment.IsDevelopment())
    {
        app.MapOpenApi();
    }

    app.UseHttpsRedirection();
    
    app.UseAuthentication();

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
