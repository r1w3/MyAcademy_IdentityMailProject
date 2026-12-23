namespace IdentityMail.Web.DTOs.UserDtos
{
    public class UserListDto
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Roles { get; set; }
        public string IsActive { get; set; }
    }
}
