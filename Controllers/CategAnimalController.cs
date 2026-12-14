using AgroLeite.Context;
using AgroLeite.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AgroLeite.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class CategAnimalController : ControllerBase
    {
        private readonly AppDbContext _context;
        public CategAnimalController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public ActionResult<IEnumerable<CategoriaAnimal>> Get()
        {
            var categAnimal = _context.CategoriasAnimal.ToList();
            if(categAnimal is null)
            {
                return NotFound("Categorias não encontradas...");
            }
            return categAnimal;
        }

        [HttpGet("{id:int}", Name ="ObterCategoria")]
        public ActionResult<CategoriaAnimal> GetId(int id) 
        {
            var categAnimal = _context.CategoriasAnimal.FirstOrDefault(ca => ca.CategAnimalId == id);
            if(categAnimal is null)
            {
                return NotFound("Categoria não encontrada...");
            }
            return categAnimal;
        }

        [HttpPost]
        public ActionResult CriarCategoria(CategoriaAnimal categoria)
        {
            if(categoria is null)
            {
                return BadRequest();
            }
            _context.CategoriasAnimal.Add(categoria);
            _context.SaveChanges();

            return CreatedAtRoute("ObterCategoria", 
                new {id = categoria.CategAnimalId}, categoria);
        }
    }
}
