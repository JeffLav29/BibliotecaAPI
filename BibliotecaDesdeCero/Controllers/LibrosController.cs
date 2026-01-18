using BibliotecaDesdeCero.Data;
using BibliotecaDesdeCero.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using BibliotecaDesdeCero.DTOs;

namespace BibliotecaDesdeCero.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LibrosController : ControllerBase
    {
        // 2. EL CAMPO PRIVADO
        // Aquí guardaremos la conexión para usarla en los métodos.
        private readonly BibliotecaContext _context;

        // 3. EL CONSTRUCTOR (La Inyección)
        // Cuando alguien pide este controlador, el sistema le inyecta la conexión automáticamente.
        public LibrosController(BibliotecaContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<List<LibroDTO>>> GetLibros()
        {
            var listaLibros = await _context.Libros.ToListAsync();

            var listaDTO = listaLibros.Select(libro => new LibroDTO
            {
                Titulo = libro.Titulo,
                Autor = libro.Autor,
            }).ToList();

            return Ok(listaDTO);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<LibroDTO>> GetIdLibro(int id)
        {
            var libro = await _context.Libros.FindAsync(id);

            if (libro!=null)
            {
                var libroDTO = new LibroDTO
                {
                    Titulo = libro.Titulo,
                    Autor = libro.Autor,
                };

                return Ok(libroDTO);
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        public async Task<ActionResult<Libro>> PostLibro(CrearLibroDTO libroDTO)
        {
            var libroNuevo = new Libro
            {
                Titulo = libroDTO.Titulo,
                Autor = libroDTO.Autor,
                Categoria = libroDTO.Categoria,
                EstadoPrestado = false
            };

            _context.Libros.Add(libroNuevo);

            await _context.SaveChangesAsync();

            return Ok(libroNuevo);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<Libro>> PutLibro(int id, ActualizarLibroDTO libroDTO)
        {
            var libro = await _context.Libros.FindAsync(id);

            if (libro == null)
                return NotFound();

            libro.Titulo = libroDTO.Titulo;
            libro.Autor = libroDTO.Autor;
            libro.Categoria = libroDTO.Categoria;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<Libro>> DeleteLibro(int id)
        {
            var libro = await _context.Libros.FindAsync(id);

            if (libro!=null)
            {
                _context.Libros.Remove(libro);

                await _context.SaveChangesAsync();

                return NoContent();
            }
            else
            {
                return NotFound();
            }
        }
    }
}
