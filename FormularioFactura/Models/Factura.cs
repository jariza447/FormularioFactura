using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FormularioFactura.Models
{
    public class Factura
    {
        [Key]
        public int Id { get; set; }

        public DateTime Fecha { get; set; }

        [ForeignKey("Nit")]
        public int NitId { get; set; }
        public Nit Nit { get; set; }

        public decimal Total { get; set; }
    }
}
