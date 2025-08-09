using Data_Types.Models.Entidades.Base;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace Data_Types.Models.Entidades
{
    [Table("ConfiguracionesEmpresa")]
    public class ConfiguracionesModel:BaseModel
    {
        [Required(ErrorMessage = "El campo es requerido")]
        public string Logo { get; set; }
        [Required(ErrorMessage = "El campo es requerido")]
        public string Nombre_Empresa { get; set; }
        [Required(ErrorMessage = "El campo es requerido")]
        [EmailAddress(ErrorMessage = "Email no es formato correcto")]
        public string Email { get; set; }
        public string? Web { get; set; }
        [Required(ErrorMessage = "El campo es requerido")]
        [Phone(ErrorMessage = "Telefono no posee formato correcto")]
        public string Telefono { get; set; }
        [Required(ErrorMessage = "El campo es requerido")]
        public string Direccion { get; set; }
        [Required(ErrorMessage = "El campo es requerido")]
        public string RUC { get; set; }
        [Required(ErrorMessage = "El campo es requerido")]
        public string Contrasenia { get; set; }
    }
}
