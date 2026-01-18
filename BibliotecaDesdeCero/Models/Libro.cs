namespace BibliotecaDesdeCero.Models
{
    public class Libro
    {
        public int Id { get; set; }
        public string Titulo {  get; set; }
        public string Autor {  get; set; }
        public string Categoria {  get; set; }
        public bool EstadoPrestado {  get; set; }
    }
}
