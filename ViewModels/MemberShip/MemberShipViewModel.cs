namespace GymSystem.ViewModels.MemberShip
{
    public class MemberShipViewModel
    {
        public int Id { get; set; }
        public int MemberId { get; set; }
        public string MemberName { get; set; }
        public string PlanName  { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Status { get; set; }
        public int RemainingDays =>(Math.Max(0, (EndDate.Date - DateTime.Today).Days));
    }
}
