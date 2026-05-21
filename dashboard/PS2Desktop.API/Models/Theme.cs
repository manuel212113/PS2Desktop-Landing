namespace PS2Desktop.API.Models;

public class Theme
{
    public Guid id { get; set; }
    public string nombre { get; set; } = string.Empty;
    public string autor { get; set; } = string.Empty;
    public string descripcion { get; set; } = string.Empty;
    public List<string> caracteristicas { get; set; } = new();
    public string video_demo { get; set; } = string.Empty;
    public string link_descarga { get; set; } = string.Empty;
    public string image_url { get; set; } = string.Empty;
    public DateTime? created_at { get; set; }
}
