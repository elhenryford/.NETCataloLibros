using CatalogoLibros.Models;

namespace CatalogoLibros.Data
{
    public class RepositorioLibros
    {
        private static List<Libro> _libros = new List<Libro>
    {
        new Libro { ISBN="123",Titulo = "El Quijote", Autor = "Cervantes", FechaPublicacion = new DateTime(1605,1,16) },
        new Libro { ISBN="124",Titulo = "Cien años de soledad", Autor = "García Márquez", FechaPublicacion = new DateTime(1967,5,30) },
        new Libro { ISBN="125",Titulo = "Rayuela", Autor = "Cortázar", FechaPublicacion = new DateTime(1963,6,28) }
    };

        public List<Libro> ObtenerTodos() => _libros;

        public Libro? ObtenerPorId(string isbn) =>
            _libros.FirstOrDefault(l => l.ISBN == isbn);

        public void Agregar(Libro libro) => _libros.Add(libro);

        public void Actualizar(Libro libro)
        {
            var existente = ObtenerPorId(libro.ISBN);
            if (existente != null)
            {
                existente.Titulo = libro.Titulo;
                existente.Autor = libro.Autor;
                existente.FechaPublicacion = libro.FechaPublicacion;
            }
        }

        public void Eliminar(string isbn)
        {
            var libro = ObtenerPorId(isbn);
            if (libro != null)
            {
                _libros.Remove(libro);
            }
        }
    }
}