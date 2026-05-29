using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema; // Obligatorio para usar [ForeignKey] y [Column]

namespace HomeDecor.Models
{
    public class Stock
    {
        [Key] // Llave primaria (ID del producto)
        public int ID { get; set; }

        [Required]
        [StringLength(100)]
        public string Nombre_Producto { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        // El SKU es el código único de inventario 
        public string SKU { get; set; } = string.Empty;

        public string? Descripcion { get; set; } // El "?" significa que acepta valores nulos 

        // ==========================================
        // CONFIGURACIÓN DE LA LLAVE FORÁNEA (FK)
        // ==========================================
        [Required]
        public int Categoria_ID { get; set; } //  propiedad guardará el número de ID de la categoría

        [ForeignKey("Categoria_ID")]
        //  objeto virtual. Permite que cuando consultes un producto, 
        // puedas acceder directamente al nombre de su categoría escribiendo: producto.Categoria.Nombre_Categoria
        public Categoria? Categoria { get; set; }
        // ==========================================

        [Required]
        [Column(TypeName = "decimal(18,2)")] //  Forza a SQL Server a guardar el precio con centavos 
        public decimal Precio_Venta { get; set; }

        [Required]
        public int Stock_Minimo { get; set; } // Para alertas de inventario bajo

        [Required]
        public int Stock_Maximo { get; set; }

        // Relación: Un producto puede tener muchos movimientos de entrada o salida
        public ICollection<Movimientos>? Movimientos { get; set; }
    }
}