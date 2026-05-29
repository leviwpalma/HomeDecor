using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HomeDecor.Models
{
    public class Movimientos
    {
        [Key] //  Llave primaria de la transacción
        public int Movimiento_ID { get; set; }

        [Required]
        public int Producto_ID { get; set; } //  ID del producto que se movió

        [ForeignKey("Producto_ID")]
        public Stock? Producto { get; set; } // Objeto virtual para saber qué producto fue

        [Required]
        [StringLength(20)]
        // guardaremos un texto estricto: "Entrada" o "Salida"
        public string Tipo { get; set; } = string.Empty;

        [Required]
        // DateTime.Now  tome automáticamente la hora actual de la computadora
        public DateTime Fecha { get; set; } = DateTime.Now;
    }
}