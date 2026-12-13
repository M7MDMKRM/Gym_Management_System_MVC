namespace MVC_Gym.ViewModels.Memberships
{
    public class MembershipViewModel
    {
        public int Id { get; set; }
        public int MemberId { get; set; }
        public string MemberName { get; set; } = default!;
        public string PlanName { get; set; } = default!;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int RemainingDays => Math.Max(0, (int)Math.Ceiling((EndDate - DateTime.Now).TotalDays));
        public string Status
        {
            get
            {
                if (EndDate <= DateTime.Now)
                    return "Expired";
                if (StartDate > DateTime.Now)
                    return "Upcoming";
                return "Active";
            }
        }
    }
}
