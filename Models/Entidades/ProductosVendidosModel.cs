using Data_Types.Models.Entidades.Base;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Data_Types.Models.Entidades
{
    [Table("ProductosVendidos")]
    public class ProductosVendidosModel:BaseModel
    {
        [Required(ErrorMessage = "Campo requerido")]
        
        public int ProductosModelId { get; set; }
        public ProductosModel ProductosModel { get; set; }

        public string Nombre { get; set; }
        [Required(ErrorMessage = "Campo requerido")]
        public double Precio { get; set; }
        [Required(ErrorMessage = "Campo requerido")]
        public int Cantidad { get; set; }

        public double Monto{ get; set; }

        [Display(Name ="Ventas")]
        public int VentasModelId { get; set; }
        public VentasModel VentasModel { get; set; }
    }
}
