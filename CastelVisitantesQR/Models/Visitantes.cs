using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace CastelVisitantesQR.Models
{
    [Index(nameof(Code), IsUnique = true)]
    public class Visitantes
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public string LastName { get; set; }

        [Required]
        public string Place { get; set; }

        [Required]
        public string Email { get; set; }

        [Required]
        [StringLength(250)]
        public string Code { get; set; }
    }
}
