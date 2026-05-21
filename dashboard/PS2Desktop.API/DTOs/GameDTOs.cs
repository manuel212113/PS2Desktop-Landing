namespace PS2Desktop.API.DTOs;

public class GameDto
{
    public Guid Id { get; set; }
    public string? GameId { get; set; }
    public string? Nombre { get; set; }
    public string? Autor { get; set; }
    public string? Publisher { get; set; }
    public string? Descripcion { get; set; }
    public string? Genero { get; set; }
    public string? FechaLanzamiento { get; set; }
    public string? Region { get; set; }
    public string? MediaType { get; set; }
    public string? Jugadores { get; set; }
    public string? Resolucion { get; set; }
    public bool Widescreen { get; set; }
    public List<string>? Caracteristicas { get; set; }
    public string? VideoDemo { get; set; }
    public string? LinkDescarga { get; set; }
    public string? ImageUrl { get; set; }
    public DateTime CreatedAt { get; set; }
    public double? AverageRating { get; set; }
    public int? VotesCount { get; set; }
}

public class CreateGameRequest
{
    public string? GameId { get; set; }
    public string? Nombre { get; set; }
    public string? Autor { get; set; }
    public string? Publisher { get; set; }
    public string? Descripcion { get; set; }
    public string? Genero { get; set; }
    public string? FechaLanzamiento { get; set; }
    public string? Region { get; set; }
    public string? MediaType { get; set; }
    public string? Jugadores { get; set; }
    public string? Resolucion { get; set; }
    public bool Widescreen { get; set; }
    public List<string>? Caracteristicas { get; set; }
    public string? VideoDemo { get; set; }
    public string? LinkDescarga { get; set; }
    public string? ImageUrl { get; set; }
}

public class GameListResponse
{
    public List<GameDto> Games { get; set; } = new();
    public int Total { get; set; }
}
