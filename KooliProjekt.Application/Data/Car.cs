using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace KooliProjekt.Application.Data
{
    [Index(nameof(RegistrationNo), IsUnique = true)]
    public class Car
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Manufacturer { get; set; }

        [Required]
        [StringLength(50)]
        public string Model { get; set; }

        [Required]
        [StringLength(10)]
        public string RegistrationNo { get; set; }

        public IList<Operation> Operations { get; set; }

        public Car()
        {
            Operations = new List<Operation>();
        }
    }
}
