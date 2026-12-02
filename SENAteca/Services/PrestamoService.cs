public class PrestamoService
{
    private readonly IPrestamoRepository _repositorio;

    public PrestamoService(IPrestamoRepository repositorio)
    {
        _repositorio = repositorio;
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