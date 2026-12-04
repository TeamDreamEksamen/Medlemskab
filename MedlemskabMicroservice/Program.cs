using MedlemskabMicroservice.MedlemskabRepositories;
using MedlemskabMicroservice.MedlemskabServices;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Serializers;
using MongoDB.Driver;

//Angiver Guid som standardformat hos driveren
BsonSerializer.RegisterSerializer(new GuidSerializer(GuidRepresentation.Standard));

var builder = WebApplication.CreateBuilder(args);

//Opsætter connectionstring og database name
var connectionString = builder.Configuration["MongoDB:ConnectionString"]
                       ?? throw new InvalidOperationException("MongoDb ConnectionString er ikke konfigureret");
var databaseName = builder.Configuration["MongoDB:DatabaseName"] 
                   ?? throw new InvalidOperationException("MongoDb DatabaseName er ikke konfigureret");

//Registrerer database services
builder.Services.AddSingleton<IMongoClient>(db =>  new MongoClient(connectionString));

builder.Services.AddSingleton<IMongoDatabase>(db => 
    db.GetRequiredService<IMongoClient>().GetDatabase(databaseName));


builder.Services.AddSingleton<IMedlemskabRepository, MedlemskabRepository>();
builder.Services.AddSingleton<IMedlemskabService, MedlemskabService>();

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
