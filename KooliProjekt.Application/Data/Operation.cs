using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KooliProjekt.Application.Data
{
    public class Operation
    {
        public int Id { get; set; }

        [DataType(DataType.Date)]
        public DateTime Date { get; set; }

        [EnumDataType(typeof(OperationStatus))]
        public OperationStatus Status { get; set; }

        [Range(0, 1000000)]
        [Column(TypeName = "decimal(18,2)")]
        public decimal? Cost { get; set; }

        [Required]
        public Car Car { get; set; }
        public int CarId { get; set; }

        [Required]
        public OperationType OperationType { get; set; }
        public int OperationTypeId { get; set; }

        [Required]
        public User User { get; set; }
        public int UserId { get; set; }
    }
}
