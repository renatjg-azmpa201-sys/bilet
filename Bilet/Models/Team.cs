namespace Bilet.Models
{
    public class Team : BaseEntity
    {
        public string FullName { get; set; }
        public string Description { get; set; }
        public string ImageUrl { get; set; }

        public int ProfessionId { get; set; }

        public Profession Profession { get; set; }

    }
}
