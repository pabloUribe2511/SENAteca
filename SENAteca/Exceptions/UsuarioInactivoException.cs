// Se lanza al intentar prestar a un usuario inactivo
public class UsuarioInactivoException : BibliotecaException
{
    public UsuarioInactivoException(string mensaje) : base(mensaje)
    {
    }
}