using GameStore.Api.Data;
using GameStore.Api.Dtos;
using GameStore.Api.Models;
using Microsoft.EntityFrameworkCore;
namespace GameStore.Api.Endpoints
{
    public static class GamesEndpoints
    {
        const string GetGameEndpointName = "GetGame";
        private static readonly List<GameSummaryDto> games = [
        new(
        1,
        "The Legend of Zelda",
        "Action-adventure",
        2017,
        new DateOnly(1988, 8, 21)
    ),
    new(
        2,
        "Final Fantasy VII Rebirth",
        "RPG",
        69.99m,
        new DateOnly(2024, 2, 29)
    ),
    new(
        3,
        "Astro Bot",
        "Platformer",
        59.99m,
        new DateOnly(2024, 9, 6)
    )
    ];
        public static void MapGamesEndpoints(this WebApplication app)
        {
            var group = app.MapGroup("/games");//instead of /games and app    
            group.MapGet("/", async (GameStoreContext dbContext)
            => await dbContext.Games
                                .Include(game => game.Genre)
                                .Select(game => new GameSummaryDto(
                                    game.Id,
                                    game.Name,
                                    game.Genre!.Name,
                                    game.Price,
                                    game.ReleaseDate
                                )).ToListAsync());//get all games

            group.MapGet("/{id}", async (int id, GameStoreContext dbContext) =>
            {
                var game = await dbContext.Games.FindAsync(id);
                return game is null ? Results.NotFound() : Results.Ok
                (
                    new GameDetailsDto
                    (
                        game.Id,
                        game.Name,
                        game.GenreId,
                        game.Price,
                        game.ReleaseDate
                    )

                );
            })
                .WithName("GetGame");

            //create
            // app.MapPost("/games", (CreateGameDto newGame) =>//create new game
            // {
            //     GameDto game = new(
            //         games.Count + 1,
            //         newGame.Name,
            //         newGame.Genre,
            //         newGame.Price,
            //         newGame.ReleaseDate
            //     );
            //     games.Add(game);
            //     return Results.CreatedAtRoute("GetGame", new { id = game.Id }, game);
            // });
            //create after dependency injection   
            app.MapPost("/games", async (CreateGameDto newGame, GameStoreContext dbContext) =>
            {
                Game game = new()
                {
                    Name = newGame.Name,
                    GenreId = newGame.GenreId,
                    Price = newGame.Price,
                    ReleaseDate = newGame.ReleaseDate
                };
                dbContext.Add(game);
                await dbContext.SaveChangesAsync();//using Async
                GameDetailsDto gameDto = new(
                    game.Id,
                    game.Name,
                    game.GenreId,
                    game.Price,
                    game.ReleaseDate

                );
                return Results.CreatedAtRoute("GetGame", new { id = gameDto.Id }, gameDto);
            });

            //Update
            group.MapPut("/{id}", async(int id, 
            UpdateGameDto updatedgame,GameStoreContext dbContext) =>
            {
                var existingGame=await dbContext.Games.FindAsync(id);
                if (existingGame is null) { return Results.NotFound(); }
                existingGame.Name=updatedgame.Name;
                existingGame.GenreId=updatedgame.GenreId;
                existingGame.Price=updatedgame.Price;
                existingGame.ReleaseDate=updatedgame.ReleaseDate;
                await dbContext.SaveChangesAsync();
                return Results.NoContent();
            });

            //delete 
            group.MapDelete("/{id}",async (int id,GameStoreContext dbContext) =>
            {
                await dbContext.Games
                    .Where(game =>game.Id==id)
                        .ExecuteDeleteAsync();
                return Results.NoContent();
            });
        }
    }
}