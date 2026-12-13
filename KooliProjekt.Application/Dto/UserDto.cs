namespace KooliProjekt.Application.Dto
{
    // NB! Parooli räsi DTO-sse ei panda
    public class UserDto
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string UserName { get; set; }
        public bool IsAdmin { get; set; }
    }
}
