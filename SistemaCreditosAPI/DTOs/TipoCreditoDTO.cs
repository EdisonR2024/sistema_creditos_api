using System.ComponentModel.DataAnnotations;

namespace SistemaCreditosAPI.DTOs
{
    public class TipoCreditoDTO
    {

        [Required]
        //[Column(TypeName = "varchar(60)")]
        [StringLength(60)]
        public string Nombre { get; set; } = string.Empty;
    }
}
