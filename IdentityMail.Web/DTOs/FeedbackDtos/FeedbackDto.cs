namespace IdentityMail.Web.DTOs.FeedbackDtos
{
    public class FeedbackDto
    {
        public int UserId { get; set; }
        public string? Subject { get; set; }
        public string? Description { get; set; }
        public string? Category { get; set; }
        public string? NotificationLevel { get; set; }
    }
}
