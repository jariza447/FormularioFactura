using System.ComponentModel.DataAnnotations;

namespace FormularioFactura.Models
{
    public class Articulo
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Nombre { get; set; }

        public decimal PrecioVenta { get; set; }
        public int Stock { get; set; }
    }
}
