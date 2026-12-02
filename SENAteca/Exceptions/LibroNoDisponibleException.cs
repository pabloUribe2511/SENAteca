// Se lanza al intentar prestar un libro que ya está prestado
public class LibroNoDisponibleException : BibliotecaException
{
    public LibroNoDisponibleException(string mensaje) : base(mensaje)
    {
    }
}