namespace PS2Desktop.API.DTOs;

public class ThemeDto
{
    public Guid Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Autor { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public List<string> Caracteristicas { get; set; } = new();
    public string VideoDemo { get; set; } = string.Empty;
    public string LinkDescarga { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
    public DateTime? CreatedAt { get; set; }
}

public class CreateThemeRequest
{
    public string Nombre { get; set; } = string.Empty;
    public string Autor { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public List<string>? Caracteristicas { get; set; }
    public string VideoDemo { get; set; } = string.Empty;
    public string LinkDescarga { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
}
