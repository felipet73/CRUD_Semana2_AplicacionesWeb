
namespace Data_Types.Models.Entidades
{
    using Data_Types.Models.Entidades.Base;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("Clientes")]
    public class ClientesModel:BaseModel
    {
        [Required(ErrorMessage = "Campo Requerido")]
        public string Nombres { get; set; }
        [EmailAddress]
        [Required(ErrorMessage = "Campo Requerido")]
        public string Email { get; set; }
        [Required(ErrorMessage = "Campo Requerido")]
        public string Telefono { get; set; }
        [Required(ErrorMessage = "Campo Requerido")]
        public string Direccion { get; set; }
        [Required(ErrorMessage = "Campo Requerido")]
        public string Cedula_RUC { get; set; }
    }
}
