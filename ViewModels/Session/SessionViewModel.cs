namespace GymSystem.ViewModels.Session
{
    public class SessionViewModel
    {
        public int Id { get; set; }

        public string Description { get; set; } = default!;

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public string TrainerName { get; set; } = default!;

        public int Capacity { get; set; }
        public string Status => StartDate > DateTime.Now ? "UpComming"
                              : EndDate > DateTime.Now ? "Active"
                              : "Expired";
    }
}
