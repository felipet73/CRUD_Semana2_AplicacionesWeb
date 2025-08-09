using System.ComponentModel.DataAnnotations;

namespace Data_Types.Models.ViewModel
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "El Campo es requerido")]
        public string Email { get; set; }
        [Required(ErrorMessage = "El Campo es requerido")]
        public string Password { get; set; }
    }
}
