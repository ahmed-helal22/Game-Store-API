using GameStore.Api.Data;
using GameStore.Api.Dtos;
using GameStore.Api.Endpoints;
using Microsoft.Extensions.Options;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddValidation();//to make requires  works correct 
builder.AddGameStoreDb();
    
var app = builder.Build();
app.MapGamesEndpoints();
app.MapGenresEndpoints();  
app.MigrateDb();
app.Run();