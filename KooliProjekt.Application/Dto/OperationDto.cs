using System;
using KooliProjekt.Application.Data;

namespace KooliProjekt.Application.Dto
{
    public class OperationDto
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public OperationStatus Status { get; set; }
        public decimal? Cost { get; set; }

        public int CarId { get; set; }
        public string CarRegistrationNo { get; set; }
        public string CarName { get; set; }

        public int OperationTypeId { get; set; }
        public string OperationTypeName { get; set; }

        public int UserId { get; set; }
        public string UserFullName { get; set; }
    }
}
