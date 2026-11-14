namespace juan.Models
{
    public class Subscriber : BaseEntity
    {
        public string Email { get; set; } = null!;
        public bool IsActive { get; set; } = true;
    }
}