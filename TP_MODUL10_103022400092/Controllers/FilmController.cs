using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TP_MODUL10_103022400092.Models;

namespace TP_MODUL10_103022400092.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FilmController : ControllerBase
    {
        private static List<Film> _films = new List<Film>
        {
            new Film { Judul = "Inception", Sutradara = "Christopher Nolan", Tahun = "2010", Genre = "Sci-Fi", Rating = "9.0" },
            new Film { Judul = "Interstellar", Sutradara = "Christopher Nolan", Tahun = "2014", Genre = "Sci-Fi", Rating = "8.7" },
            new Film { Judul = "Parasite", Sutradara = "Bong Joon-ho", Tahun = "2019", Genre = "Thriller", Rating = "8.6" }
        };

        [HttpGet]
        public IEnumerable<Film> Get()
        {
            return _films;
        }

        [HttpGet("{id}")]
        public ActionResult<Film> Get(int id)
        {
            var film = _films.FirstOrDefault(f => f.Id == id);
            if (film == null)
            {
                return NotFound("Film tidak ditemukan.");
            }
            return film;
        }

        [HttpPost]
        public ActionResult Post([FromBody] Film film)
        {
            _films.Add(film);
            return Ok("Data Film berhasil ditambahkan.");
        }

        [HttpDelete("{id}")]
        public ActionResult Delete(int id)
        {
            var film = _films.FirstOrDefault(f => f.Id == id);
            if (film == null)
            {
                return NotFound("Film tidak ditemukan.");
            }
            _films.Remove(film);
            return Ok("Data Film berhasil dihapus.");
        }
    }
}
