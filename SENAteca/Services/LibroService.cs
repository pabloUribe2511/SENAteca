public class LibroService
{
    private readonly ILibroRepository _repositorio;

    // El repositorio llega por el constructor
    public LibroService(ILibroRepository repositorio)
    {
        _repositorio = repositorio;
    }

    // ----- Operaciones básicas -----

    // Valida y guarda un libro. Devuelve el ID que generó la base de datos
    public long AgregarLibro(Libro libro)
    {
        ValidarLibro(libro);
        long id = _repositorio.Crear(libro);
        libro.Id = (int)id;
        return id;
    }

    public List<Libro> ObtenerTodos()
    {
        return _repositorio.ObtenerTodos().ToList();
    }

    public Libro? BuscarPorId(int id)
    {
        return _repositorio.ObtenerPorId(id);
    }

    public void ActualizarLibro(Libro libro)
    {
        ValidarLibro(libro);
        _repositorio.Actualizar(libro);
    }

    public void EliminarLibro(Libro libro)
    {
        _repositorio.Eliminar(libro.Id);
    }

    public List<Libro> ObtenerDisponibles()
    {
        return _repositorio.ObtenerTodos().Where(l => l.Disponible).ToList();
    }

    public List<Libro> ObtenerPrestados()
    {
        return _repositorio.ObtenerTodos().Where(l => !l.Disponible).ToList();
    }

    // ----- Búsquedas -----

    public Libro? BuscarPorIsbn(string isbn)
    {
        return _repositorio.ObtenerTodos().FirstOrDefault(l => l.Isbn == isbn);
    }

    public List<Libro> BuscarPorTitulo(string texto)
    {
        return _repositorio.ObtenerTodos()
            .Where(l => l.Titulo.ToLower().Contains(texto.ToLower()))
            .ToList();
    }

    public List<Libro> BuscarPorAutor(string texto)
    {
        return _repositorio.ObtenerTodos()
            .Where(l => l.Autor.ToLower().Contains(texto.ToLower()))
            .ToList();
    }

    // ----- Ordenaciones -----

    public List<Libro> OrdenarPorTitulo()
    {
        return _repositorio.ObtenerTodos().OrderBy(l => l.Titulo).ToList();
    }

    public List<Libro> OrdenarPorAnio()
    {
        return _repositorio.ObtenerTodos().OrderBy(l => l.Anio).ToList();
    }

    // ----- KPIs -----

    // Se resuelve con COUNT(*) y ExecuteScalar en el repositorio
    public int TotalLibros()
    {
        return (int)_repositorio.Contar();
    }

    public int TotalDisponibles()
    {
        return _repositorio.ObtenerTodos().Count(l => l.Disponible);
    }

    public int TotalPrestados()
    {
        return TotalLibros() - TotalDisponibles();
    }

    // ----- Validaciones -----

    private void ValidarLibro(Libro libro)
    {
        if (libro.Isbn.Trim() == "")
        {
            throw new DatoInvalidoException("El ISBN no puede estar vacío.");
        }
        if (libro.Titulo.Trim() == "")
        {
            throw new DatoInvalidoException("El título no puede estar vacío.");
        }
        if (libro.Autor.Trim() == "")
        {
            throw new DatoInvalidoException("El autor no puede estar vacío.");
        }
        if (libro.Anio <= 0)
        {
            throw new DatoInvalidoException("El año debe ser mayor que 0.");
        }
    }
}