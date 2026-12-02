// Contrato de acceso a datos de préstamos
public interface IPrestamoRepository
{
    long Crear(Prestamo prestamo);
    IReadOnlyList<Prestamo> ObtenerTodos();
    Prestamo? ObtenerPorId(long id);
    bool Actualizar(Prestamo prestamo);
    bool Eliminar(long id);
    long ContarPorEstado(EstadoPrestamo estado);   // extra: KPI con ExecuteScalar
}