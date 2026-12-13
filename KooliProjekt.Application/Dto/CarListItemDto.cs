namespace KooliProjekt.Application.Dto
{
    public class CarListItemDto
    {
        public int Id { get; set; }
        public string Manufacturer { get; set; }
        public string Model { get; set; }
        public string RegistrationNo { get; set; }

        // Mitu operatsiooni on autol veel pooleli (Ootel või Tegemisel)
        public int OpenOperationsCount { get; set; }
    }
}
