using Microsoft.EntityFrameworkCore;

namespace BethanysPieShop.Models
{
    public class PieRepository : IPieRepository
    {
        private readonly BethanysPieShopDbContext _bethanysPieShopDbContext;
        public PieRepository(BethanysPieShopDbContext bethanysPieShopDbContext) 
        {
            _bethanysPieShopDbContext = bethanysPieShopDbContext;
        }

       public IEnumerable<Pie> AllPies {
            
            get
            {
                return _bethanysPieShopDbContext.Pies.Include(c => c.Category); 
            }
        
        }
       public IEnumerable<Pie> PiesOfTheWeek
       {
            get
            {
                return _bethanysPieShopDbContext.Pies.Include(c => c.Category).Where(p => p.IsPieOfTheWeek);
            }

        }

        public Pie? GetPiebyId(int id)
        {
            return _bethanysPieShopDbContext.Pies.Include(c => c.Category).FirstOrDefault(p => p.PieId==id);
        }

        public IEnumerable<Pie> SearchPies(string searchQuery)
        {
            return _bethanysPieShopDbContext.Pies.Where(p => p.Name.Contains(searchQuery));
        }

        public void AddPie(Pie pie) 
        {
             
            _bethanysPieShopDbContext.Pies.Add(pie);
            _bethanysPieShopDbContext.SaveChanges();
        }
    }
}
