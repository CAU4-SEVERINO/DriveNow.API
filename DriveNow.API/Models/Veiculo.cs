using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DriveNow.API.Models
{
    public class Veiculo
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(120)]
        public string Modelo { get; set; } = string.Empty;

        [Required]
        [MaxLength(10)]
        public string Placa { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,2)")]
        public decimal ValorDiaria { get; set; }

        public int AgenciaId { get; set; }
        public Agencia? Agencia { get; set; }

        public ICollection<Locacao> Locacoes { get; set; } = new List<Locacao>();

        public string FotoVeiculoCaminho { get; set; }
    }
}