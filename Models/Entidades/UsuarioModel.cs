using Data_Types.Models.Entidades.Base;
using System.ComponentModel.DataAnnotations;

namespace Data_Types.Models.Entidades
{
    public class UsuarioModel: BaseModel
    {
        [EmailAddress(ErrorMessage = "El formato no es Correo Electronico")]
        [Required(ErrorMessage = "El Campo es requerido")]
        public string Email { get; set; }
        [Required(ErrorMessage = "El Campo es requerido")]
        public string Password { get; set; }
        [Required(ErrorMessage = "El Campo es requerido")]
        public string ConfirmPassword { get; set; }
    }
}
