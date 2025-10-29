using System.ComponentModel.DataAnnotations;

namespace AppLogin.Models
{
    public class Medicamento
    {        
        public int IdMedicamento { get; set; }
        public string? NombreMedicamento { get; set; }
        public string? PrincipioActivo { get; set; }
        public string? CodigoInterno { get; set; }
        public string? Lote { get; set; }
        public DateTime? FechaVencimiento { get; set; }

        public decimal PrecioCompra {  get; set; }

        public decimal PrecioVenta { get; set; }
        public int? Cantidad {  get; set; }
        public string? LaboProveedor { get; set; }
    }
}
