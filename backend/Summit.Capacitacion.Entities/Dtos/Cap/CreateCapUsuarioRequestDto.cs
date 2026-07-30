using System.ComponentModel.DataAnnotations;

namespace Summit.Capacitacion.Entities.Dtos.Cap;

public class CreateCapUsuarioRequestDto
{
    [Required]
    public string Nombres { get; set; }

    [Required]
    public string Apellidos { get; set; }

    [Required, EmailAddress]
    public string Email { get; set; }

    public string? Telefono { get; set; }
    public string? Cargo { get; set; }
    public string? Codigo { get; set; }
}