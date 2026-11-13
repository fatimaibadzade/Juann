namespace juan.Models
{
    public class Subscriber
    {
        public int Id { get; set; }
        public string Email { get; set; } = string.Empty;
        public DateTime SubscribedDate { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
