namespace VKBot.Web.Models
{
    public class VkSettings
    {
        public string GroupId { get; set; } = string.Empty;
        public string ApiToken { get; set; } = string.Empty;
        public string? AdminUserId { get; set; }
    }
}
