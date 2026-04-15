namespace FootballClubClient.Models
{
    public class UpdateTeamViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string AgeGroup { get; set; }
        public string CoachName { get; set; }
        public string Country { get; set; }
        public DateOnly Founded { get; set; }
        public decimal Budget { get; set; }
    }
}
