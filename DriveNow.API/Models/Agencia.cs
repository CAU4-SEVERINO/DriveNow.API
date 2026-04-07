using System.ComponentModel.DataAnnotations;

namespace DriveNow.API.Models
{
    public class Agencia
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(150)]
        public string NomeFantasia { get; set; } = string.Empty;

        [Required]
        [MaxLength(8)]
        public string Cep { get; set; } = string.Empty;

        
        [MaxLength(150)]
        public string Logradouro { get; set; } = string.Empty;

        
        [MaxLength(100)]
        public string Bairro { get; set; } = string.Empty;

        
        [MaxLength(100)]
        public string Localidade { get; set; } = string.Empty;

        
        [MaxLength(2)]
        public string Uf { get; set; } = string.Empty;

        public ICollection<Veiculo> Veiculos { get; set; } = new List<Veiculo>();
    }
}