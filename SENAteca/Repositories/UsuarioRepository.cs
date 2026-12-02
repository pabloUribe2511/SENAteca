using Microsoft.Data.Sqlite;

public class UsuarioRepository : IUsuarioRepository
{
    private readonly Database _database;

    public UsuarioRepository(Database database)
    {
        _database = database;
    }

    public long Crear(Usuario usuario)
    {
        using SqliteConnection connection = _database.GetConnection();
        using SqliteCommand command = connection.CreateCommand();

        command.CommandText = @"
            INSERT INTO usuarios (documento, nombre, contacto, activo)
            VALUES ($documento, $nombre, $contacto, $activo)
            RETURNING id;";

        command.Parameters.AddWithValue("$documento", usuario.Documento);
        command.Parameters.AddWithValue("$nombre", usuario.Nombre);
        command.Parameters.AddWithValue("$contacto", usuario.Contacto);
        command.Parameters.AddWithValue("$activo", usuario.Activo ? 1 : 0);

        return Convert.ToInt64(command.ExecuteScalar());
    }

    public IReadOnlyList<Usuario> ObtenerTodos()
    {
        List<Usuario> usuarios = new List<Usuario>();

        using SqliteConnection connection = _database.GetConnection();
        using SqliteCommand command = connection.CreateCommand();

        command.CommandText = @"
            SELECT id, documento, nombre, contacto, activo
            FROM usuarios
            ORDER BY id;";

        using SqliteDataReader reader = command.ExecuteReader();
        while (reader.Read())
        {
            usuarios.Add(MapearUsuario(reader));
        }

        return usuarios;
    }

    public Usuario? ObtenerPorId(long id)
    {
        using SqliteConnection connection = _database.GetConnection();
        using SqliteCommand command = connection.CreateCommand();

        command.CommandText = @"
            SELECT id, documento, nombre, contacto, activo
            FROM usuarios
            WHERE id = $id;";
        command.Parameters.AddWithValue("$id", id);

        using SqliteDataReader reader = command.ExecuteReader();
        if (reader.Read())
        {
            return MapearUsuario(reader);
        }

        return null;
    }

    public bool Actualizar(Usuario usuario)
    {
        using SqliteConnection connection = _database.GetConnection();
        using SqliteCommand command = connection.CreateCommand();

        command.CommandText = @"
            UPDATE usuarios
            SET documento = $documento, nombre = $nombre,
                contacto = $contacto, activo = $activo
            WHERE id = $id;";

        command.Parameters.AddWithValue("$documento", usuario.Documento);
        command.Parameters.AddWithValue("$nombre", usuario.Nombre);
        command.Parameters.AddWithValue("$contacto", usuario.Contacto);
        command.Parameters.AddWithValue("$activo", usuario.Activo ? 1 : 0);
        command.Parameters.AddWithValue("$id", usuario.Id);

        return command.ExecuteNonQuery() > 0;
    }

    public bool Eliminar(long id)
    {
        using SqliteConnection connection = _database.GetConnection();
        using SqliteCommand command = connection.CreateCommand();

        command.CommandText = "DELETE FROM usuarios WHERE id = $id;";
        command.Parameters.AddWithValue("$id", id);

        return command.ExecuteNonQuery() > 0;
    }

    private Usuario MapearUsuario(SqliteDataReader reader)
    {
        Usuario usuario = new Usuario();
        usuario.Id = reader.GetInt32(0);
        usuario.Documento = reader.GetString(1);
        usuario.Nombre = reader.GetString(2);
        usuario.Contacto = reader.GetString(3);
        usuario.Activo = reader.GetInt32(4) == 1;
        return usuario;
    }
}