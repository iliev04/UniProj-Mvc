namespace FootballClubClient.Models
{
    public class TeamIndexViewModel
    {
        public List<TeamViewModel> Teams { get; set; }
        public CreateTeamViewModel NewTeam { get; set; } = new CreateTeamViewModel();
    }
}
