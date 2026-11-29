namespace MVC_Gym.Entities
{
    public class Membership : BaseEntity
    {
        public int MemberId { get; set; }
        public Member? Member { get; set; } = default!;
        public int PlanId { get; set; }
        public Plan? Plan { get; set; } = default!;
        public DateTime EndDate { get; set; }

        public string Status
        {
            get
            {
                if (EndDate <= DateTime.Now)
                    return "Expired";
                if (CreatedAt > DateTime.Now)
                    return "Upcoming";
                return "Active";
            }
        }
    }
}