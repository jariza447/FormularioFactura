using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FormularioFactura.Models
{
    public class Cardex
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey("Articulo")]
        public int ArticuloId { get; set; }
        public Articulo Articulo { get; set; }

        public int Cantidad { get; set; }
        public DateTime FechaMovimiento { get; set; }
        public string TipoMovimiento { get; set; } // Ej: Entrada, Salida
    }
}

