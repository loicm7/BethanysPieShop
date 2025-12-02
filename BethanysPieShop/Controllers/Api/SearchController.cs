using BethanysPieShop.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BethanysPieShop.Controllers.Api
{
    [Route("api/[controller]")]
    [ApiController]
    public class SearchController : ControllerBase
    {
        private readonly IPieRepository _pieRepository;

        public SearchController(IPieRepository pieRepository)
        {
            _pieRepository = pieRepository;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var AllPies = _pieRepository.AllPies;

            return Ok(AllPies);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            /* if(_pieRepository.AllPies.Any(p => p.PieId == id))
            {
                var pie = _pieRepository.GetPiebyId(id);
                return Ok(pie);
            }
             else
               return NotFound();*/

            // other way to write the above code
            if (!_pieRepository.AllPies.Any(p => p.PieId == id)) // si le pie que le client demande nexiste pas alors return NotFound()
             return NotFound();//retourne un 404 response status code

             /*var pie = _pieRepository.GetPiebyId(id);
             return Ok(pie);*/

            var pie = _pieRepository.AllPies.Where(p => p.PieId == id);
            return Ok(pie);

        }
        [HttpPost]
        public IActionResult SearchPies ([FromBody] string searchQuery)
        {
            IEnumerable<Pie> pies = new List<Pie>();

            if (!string.IsNullOrEmpty(searchQuery))
                pies = _pieRepository.SearchPies(searchQuery);

            return new JsonResult(pies);
        }
    }    
}
