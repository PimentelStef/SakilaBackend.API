namespace SakilaBackend.API.Models
{
    public class Actor
    {
        public int ActorId { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public DateTime LastUpdate { get; set; } = DateTime.UtcNow;

        // Navigation
        public ICollection<FilmActor>? FilmActors { get; set; }
    }
}