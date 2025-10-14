using System.ComponentModel.DataAnnotations;

namespace FormularioFactura.Models
{
    public class Nit
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string NombreCliente { get; set; }

        [Required]
        [StringLength(20)]
        public string NumeroNit { get; set; }

        public string Direccion { get; set; }
        public string Telefono { get; set; }
    }
}
