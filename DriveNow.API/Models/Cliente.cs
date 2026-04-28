using System.ComponentModel.DataAnnotations;

namespace DriveNow.API.Models
{
    public class Cliente
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(150)]
        public string Nome { get; set; } = string.Empty;

        [Required]
        [MaxLength(150)]
        public string Email { get; set; } = string.Empty;

        [Required]
        [MaxLength(11)]
        public string Cpf { get; set; } = string.Empty;

        public ICollection<Locacao> Locacoes { get; set; } = new List<Locacao>();

        public string FotoClienteCaminho { get; set; }
    }
}