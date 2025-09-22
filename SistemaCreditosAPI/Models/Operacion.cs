using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SistemaCreditosAPI.Models
{
    public class Operacion
    {
        [Key]
        public int OperacionID { get; set; }

        [Required]
        //[StringLength(10)]
        [Column(TypeName = "varchar(10)")]
        public string Identificacion { get; set; } = string.Empty;

        [Required]
        [Column(TypeName = "varchar(100)")]
        public string Nombre { get; set; } = string.Empty; 

        [Required]
        [Column(TypeName = "varchar(15)")]
        public string TipoCredito { get; set; } = string.Empty;

        [Required]
        [Column(TypeName = "money")]
        public decimal Monto { get; set; }

        [Required]
        [Column(TypeName = "date")]
        public DateTime FechaInicio { get; set; }

        [Required]
        public int PlazoMeses { get; set; }

        [Required]
        public bool Aprobado { get; set; }

        [Required]
        [Column(TypeName = "date")]
        public DateTime FechaRegistro { get; set; } = DateTime.Now;


        // Propiedad para la relación con TipoCredito
        [ForeignKey("TipoCredito")]
        public TipoCredito? TipoCreditoRelacion { get; set; }

        

    }
}
