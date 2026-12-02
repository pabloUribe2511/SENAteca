public class PrestamoService
{
    private readonly IPrestamoRepository _repositorio;
    private readonly ILibroRepository _libroRepositorio;
    private readonly IUsuarioRepository _usuarioRepositorio;

    public PrestamoService(IPrestamoRepository repositorio, ILibroRepository libroRepositorio, IUsuarioRepository usuarioRepositorio)
    {
        _repositorio = repositorio;
        _libroRepositorio = libroRepositorio;
        _usuarioRepositorio = usuarioRepositorio;
    }

    // ----- Operaciones básicas -----

    public List<Prestamo> ObtenerTodos()
    {
        return _repositorio.ObtenerTodos().ToList();
    }

    public Prestamo? BuscarPorId(int id)
    {
        return _repositorio.ObtenerPorId(id);
    }

    public void EliminarPrestamo(Prestamo prestamo)
    {
        _repositorio.Eliminar(prestamo.Id);
    }

    // Marca como Vencido (en la base de datos) los préstamos activos cuya fecha límite ya pasó
    public void ActualizarEstados()
    {
        foreach (Prestamo prestamo in _repositorio.ObtenerTodos())
        {
            if (prestamo.Estado == EstadoPrestamo.Activo && prestamo.EstaVencido())
            {
                prestamo.Estado = EstadoPrestamo.Vencido;
                _repositorio.Actualizar(prestamo);
            }
        }
    }

    // Valida las reglas de negocio y registra el préstamo (la transacción está en el repositorio)
    public long RegistrarPrestamo(Prestamo prestamo)
    {
        Libro? libro = _libroRepositorio.ObtenerPorId(prestamo.IdLibro);
        if (libro == null)
        {
            throw new DatoInvalidoException("El libro no existe.");
        }
        if (!libro.Disponible)
        {
            throw new LibroNoDisponibleException("El libro '" + libro.Titulo + "' no está disponible.");
        }

        Usuario? usuario = _usuarioRepositorio.ObtenerPorId(prestamo.IdUsuario);
        if (usuario == null)
        {
            throw new DatoInvalidoException("El usuario no existe.");
        }
        if (!usuario.Activo)
        {
            throw new UsuarioInactivoException("El usuario " + usuario.Nombre + " está inactivo.");
        }

        // El usuario no puede tener préstamos vencidos
        foreach (Prestamo existente in _repositorio.ObtenerTodos())
        {
            if (existente.IdUsuario == usuario.Id && existente.Estado == EstadoPrestamo.Vencido)
            {
                throw new BibliotecaException("El usuario tiene préstamos vencidos.");
            }
        }

        if (prestamo.FechaLimite <= prestamo.FechaPrestamo)
        {
            throw new DatoInvalidoException("La fecha límite debe ser posterior a la fecha de préstamo.");
        }

        return _repositorio.RegistrarPrestamo(prestamo);
    }

    // Valida y registra la devolución (la transacción está en el repositorio)
    public void RegistrarDevolucion(int prestamoId)
    {
        Prestamo? prestamo = _repositorio.ObtenerPorId(prestamoId);
        if (prestamo == null)
        {
            throw new DatoInvalidoException("El préstamo no existe.");
        }
        if (prestamo.Estado == EstadoPrestamo.Devuelto)
        {
            throw new DatoInvalidoException("Ese préstamo ya fue devuelto.");
        }

        _repositorio.RegistrarDevolucion(prestamoId);
    }
    
    // ----- Búsqueda -----

    public List<Prestamo> BuscarPorEstado(EstadoPrestamo estado)
    {
        return _repositorio.ObtenerTodos().Where(p => p.Estado == estado).ToList();
    }

    // ----- Ordenación -----

    public List<Prestamo> OrdenarPorFechaLimite()
    {
        return _repositorio.ObtenerTodos().OrderBy(p => p.FechaLimite).ToList();
    }

    // ----- KPIs -----

    public int TotalPrestamos()
    {
        return _repositorio.ObtenerTodos().Count;
    }

    // Estos tres se resuelven con COUNT(*) y ExecuteScalar en el repositorio
    public int TotalActivos()
    {
        return (int)_repositorio.ContarPorEstado(EstadoPrestamo.Activo);
    }

    public int TotalVencidos()
    {
        return (int)_repositorio.ContarPorEstado(EstadoPrestamo.Vencido);
    }

    public int TotalDevueltos()
    {
        return (int)_repositorio.ContarPorEstado(EstadoPrestamo.Devuelto);
    }

    public double PromedioDiasPrestamo()
    {
        List<Prestamo> lista = ObtenerTodos();

        if (lista.Count == 0)
        {
            return 0;
        }

        return lista.Average(p => p.DiasTranscurridos());
    }
}