// Se lanza cuando un dato no cumple las reglas (título vacío, año inválido, etc.)
public class DatoInvalidoException : BibliotecaException
{
    public DatoInvalidoException(string mensaje) : base(mensaje)
    {
    }
}