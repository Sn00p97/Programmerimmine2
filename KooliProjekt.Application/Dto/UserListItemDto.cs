namespace KooliProjekt.Application.Dto
{
    public class UserListItemDto
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string UserName { get; set; }
        public bool IsAdmin { get; set; }
        public int OpenOperationsCount { get; set; }
    }
}
