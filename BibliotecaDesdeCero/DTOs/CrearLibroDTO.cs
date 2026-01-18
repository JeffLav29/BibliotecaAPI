using System.ComponentModel.DataAnnotations;

namespace BibliotecaDesdeCero.DTOs
{
    public class CrearLibroDTO
    {
        [Required(ErrorMessage = "El titulo es obligatorio.")]
        [StringLength(50, ErrorMessage = "El titulo es muy largo (máx 50 caracteres)")]
        public string Titulo {  get; set; }
        [Required(ErrorMessage = "El autor no puede estar vacio.")]
        public string Autor {  get; set; }
        [StringLength(20)]
        public string Categoria {  get; set; }
    }
}
