using Bilet.Models;

namespace Bilet.ViewModels
{
    public class HomeVM
    {
        public IEnumerable<Team> Teams { get; set; }
        public Profession Profession { get; set; }
    }
}
