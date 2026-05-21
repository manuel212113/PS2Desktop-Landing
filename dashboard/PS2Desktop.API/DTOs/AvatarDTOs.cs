namespace PS2Desktop.API.DTOs;

public class AvatarDto
{
    public Guid Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
}

public class CreateAvatarRequest
{
    public string Nombre { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
}
