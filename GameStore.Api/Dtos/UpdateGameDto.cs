using System.ComponentModel.DataAnnotations;

namespace GameStore.Api.Dtos;
    public record UpdateGameDto
    (
    [Required][StringLength(50)] string Name,
    //name not null and name<50 
    [Range(1,4)] int GenreId,
    [Range(1,100)] decimal Price,
    DateOnly ReleaseDate
    ); 
        