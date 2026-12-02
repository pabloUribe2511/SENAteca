public class UsuarioService
{
    private readonly IUsuarioRepository _repositorio;

    public UsuarioService(IUsuarioRepository repositorio)
    {
        _repositorio = repositorio;
    }

    // ----- Operaciones básicas -----

    public long AgregarUsuario(Usuario usuario)
    {
        ValidarUsuario(usuario);
        long id = _repositorio.Crear(usuario);
        usuario.Id = (int)id;
        return id;
    }

    public List<Usuario> ObtenerTodos()
    {
        return _repositorio.ObtenerTodos().ToList();
    }

    public Usuario? BuscarPorId(int id)
    {
        return _repositorio.ObtenerPorId(id);
    }

    public void ActualizarUsuario(Usuario usuario)
    {
        ValidarUsuario(usuario);
        _repositorio.Actualizar(usuario);
    }

    public void EliminarUsuario(Usuario usuario)
    {
        _repositorio.Eliminar(usuario.Id);
    }

    // ----- Búsquedas -----

    public Usuario? BuscarPorDocumento(string documento)
    {
        return _repositorio.ObtenerTodos().FirstOrDefault(u => u.Documento == documento);
    }

    public List<Usuario> BuscarPorNombre(string texto)
    {
        return _repositorio.ObtenerTodos()
            .Where(u => u.Nombre.ToLower().Contains(texto.ToLower()))
            .ToList();
    }

    // ----- Ordenación -----

    public List<Usuario> OrdenarPorNombre()
    {
        return _repositorio.ObtenerTodos().OrderBy(u => u.Nombre).ToList();
    }

    // ----- KPIs -----

    public int TotalUsuarios()
    {
        return _repositorio.ObtenerTodos().Count;
    }

    public int TotalActivos()
    {
        return _repositorio.ObtenerTodos().Count(u => u.Activo);
    }

    public int TotalInactivos()
    {
        return TotalUsuarios() - TotalActivos();
    }

    // ----- Validaciones -----

    private void ValidarUsuario(Usuario usuario)
    {
        if (usuario.Documento.Trim() == "")
        {
            throw new DatoInvalidoException("El documento no puede estar vacío.");
        }
        if (usuario.Nombre.Trim() == "")
        {
            throw new DatoInvalidoException("El nombre no puede estar vacío.");
        }
    }
}