
using Microsoft.AspNetCore.Mvc;
using PeliculasAPI.Models;

namespace PeliculasAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PeliculaController :  ControllerBase
    {
        private static List<Pelicula> peliculas = new List<Pelicula>();

        public void AdicionarPelicula([FromBody]Pelicula pelicula)
        {
            peliculas.Add(pelicula);
            Console.WriteLine(pelicula.Titulo);
            Console.WriteLine(pelicula.Genero);
            Console.WriteLine(pelicula.Duracao);
    
        }

        [HttpGet]
        public IEnumerable<Pelicula> RecuperaFilmes()
        {
            return peliculas;
        }
    }
}
