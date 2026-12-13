using System.Collections.Generic;

namespace KooliProjekt.Application.Dto
{
    public class CarDto
    {
        public int Id { get; set; }
        public string Manufacturer { get; set; }
        public string Model { get; set; }
        public string RegistrationNo { get; set; }

        // Auto viimased operatsioonid
        public IList<OperationListItemDto> Operations { get; set; }

        public CarDto()
        {
            Operations = new List<OperationListItemDto>();
        }
    }
}
