using System.ComponentModel.DataAnnotations;

namespace Summit.Capacitacion.Entities.Dtos.Cap;

public class UpdateCapUsuarioRequestDto : CreateCapUsuarioRequestDto
{
    [Required]
    public string Codigo { get; set; }
}