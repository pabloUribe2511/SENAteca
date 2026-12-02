// Clase base de las excepciones de reglas de negocio de la biblioteca
public class BibliotecaException : Exception
{
    public BibliotecaException(string mensaje) : base(mensaje)
    {
    }
}