namespace MVC_Gym.Entities
{
    public class Member : Gymuser
    {
        public string? Photo { get; set; } = default!;

        public ICollection<Membership> Memberships { get; set; } = new HashSet<Membership>();
    }
}