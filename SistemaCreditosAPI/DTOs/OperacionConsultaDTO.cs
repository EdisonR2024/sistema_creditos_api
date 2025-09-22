namespace SistemaCreditosAPI.DTOs
{
    public class OperacionConsultaDTO
    {
        public int OperacionID { get; set; }
        public string Identificacion { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string TipoCredito { get; set; } = string.Empty;
        public string TipoCreditoNombre { get; set; } = string.Empty;
        public decimal Monto { get; set; }
        public DateTime FechaInicio { get; set; }
        public int PlazoMeses { get; set; }
        public bool Aprobado { get; set; }
        public DateTime FechaRegistro { get; set; }
        
    }
}
