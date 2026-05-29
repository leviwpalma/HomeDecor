using System.ComponentModel.DataAnnotations; //  Obligatorio para usar [Key] y [Required]

namespace HomeDecor.Models
{
    public class Categoria
    {
        [Key] // SQL Server que esta es la Llave Primaria (Primary Key)
        public int Categoria_ID { get; set; }

        [Required] //NOT NULL" en la base de datos (campo obligatorio)
        [StringLength(100)] // Limita el texto a un VARCHAR(100) en SQL Server
        public string Nombre_Categoria { get; set; } = string.Empty;

        // Propiedad de Navegación (Relación 1 a Muchos)
        //  una Categoría puede tener una lista completa (ICollection) de productos.
        public ICollection<Stock>? Stocks { get; set; }
    }
}