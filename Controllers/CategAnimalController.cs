using AgroLeite.Context;
using AgroLeite.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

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

        [HttpPut("{id:int}")]
        public ActionResult AtualizarCategAnimal(int id, CategoriaAnimal categoria)
        {
            if (id != categoria.CategAnimalId)
            {
                return BadRequest("Os registros não coincidem...");
            }

            _context.Entry(categoria).State = EntityState.Modified;
            _context.SaveChanges();
            
            return Ok(categoria);
        }

        [HttpDelete("{id:int}")]
        public ActionResult RemoverCategAnimal(int id)
        {
            var categoria = _context.CategoriasAnimal.FirstOrDefault(x => x.CategAnimalId == id);

            if (categoria is null){
                return NotFound("Registro não encontrado");
            }

            _context.CategoriasAnimal.Remove(categoria);
            _context.SaveChanges();

            return Ok(categoria);
        }
    }
}
