namespace BethanysPieShop.Models
{
    public interface IPieRepository
    {
        IEnumerable<Pie> AllPies { get; }
        IEnumerable<Pie> PiesOfTheWeek { get; }
        Pie? GetPiebyId(int id);
        IEnumerable<Pie> SearchPies(string searchQuery);

        void AddPie(Pie pie);
    }
}
