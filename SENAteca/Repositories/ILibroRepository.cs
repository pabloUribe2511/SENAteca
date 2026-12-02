// Contrato de acceso a datos de libros
public interface ILibroRepository
{
    long Crear(Libro libro);
    IReadOnlyList<Libro> ObtenerTodos();
    Libro? ObtenerPorId(long id);
    bool Actualizar(Libro libro);
    bool Eliminar(long id);
    long Contar();   // extra: sirve para un KPI con ExecuteScalar
}