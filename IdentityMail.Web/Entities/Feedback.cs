namespace IdentityMail.Web.Entities
{
    public class Feedback
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string? Subject { get; set; }
        public string? Description { get; set; }
        public string? Category { get; set; }
        public string? NotificationLevel { get; set; }

    }
}
