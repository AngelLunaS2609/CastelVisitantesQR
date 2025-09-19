using System.ComponentModel.DataAnnotations;

namespace CastelVisitantesQR.DTOs
{
    public class VisitantesCreateDTO
    {
        public int? Id { get; set; }

        [Display(Name = "Nombre")]
        [Required(ErrorMessage = "El nombre es requerido")]
        public string Name { get; set; }

        [Display(Name = "Apellido")]
        [Required(ErrorMessage = "El apellido es requerido")]
        public string LastName { get; set; }

        [Display(Name = "De donde nos visitas")]
        [Required(ErrorMessage = "Este campo es obligatorio")]
        public string Place { get; set; }

        [EmailAddress(ErrorMessage = "Correo electrónico no válido")]
        [Required(ErrorMessage = "Este campo es obligatorio")]
        public string Email { get; set; }

    }
}
