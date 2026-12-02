// Contrato de acceso a datos de préstamos
public interface IPrestamoRepository
{
    long Crear(Prestamo prestamo);
    IReadOnlyList<Prestamo> ObtenerTodos();
    Prestamo? ObtenerPorId(long id);
    bool Actualizar(Prestamo prestamo);
    bool Eliminar(long id);
    long ContarPorEstado(EstadoPrestamo estado);   // extra: KPI con ExecuteScalar
    long RegistrarPrestamo(Prestamo prestamo);   // INSERT del préstamo + libro no disponible (transacción)
    bool RegistrarDevolucion(long prestamoId);   // UPDATE del préstamo + libro disponible (transacción)
}