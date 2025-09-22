using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaCreditosAPI.DTOs
{
    public class OperacionDTO
    {
        [Required]
        [StringLength(10)]
        public string Identificacion { get; set; } = string.Empty;

        [Required]     
        [StringLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [Required]
        [StringLength(15)]
        public string TipoCredito { get; set; } = string.Empty;

        [Required]
        public decimal Monto { get; set; }

        [Required]
        public DateTime FechaInicio { get; set; }

        [Required]
        public int PlazoMeses { get; set; }

        [Required]
        public bool Aprobado { get; set; }
    }
}
