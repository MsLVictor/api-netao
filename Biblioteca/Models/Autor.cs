using System.ComponentModel.DataAnnotations;

namespace Biblioteca.Models;


public class Autor
{
    public int Id;

    [Required(ErrorMessage = "O nome é obrigatório.")]
    [StringLength(100, ErrorMessage = "O nome deve ter no máximo 100 caracteres.")]
    public string Nome { get; set; }

    [StringLength(50, ErrorMessage = "A nacionalidade n pode ter mais de 50 caracteres.")]
    public string Nacionalidade { get; set; }
    public DateTimeOffset DataCriacao { get; set; }
}

