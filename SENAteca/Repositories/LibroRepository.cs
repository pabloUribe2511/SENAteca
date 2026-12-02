using Microsoft.Data.Sqlite;

public class LibroRepository : ILibroRepository
{
    private readonly Database _database;

    public LibroRepository(Database database)
    {
        _database = database;
    }

    // INSERT: devuelve el ID que generó la base de datos (RETURNING id)
    public long Crear(Libro libro)
    {
        using SqliteConnection connection = _database.GetConnection();
        using SqliteCommand command = connection.CreateCommand();

        command.CommandText = @"
            INSERT INTO libros (isbn, titulo, autor, anio, categoria, disponible)
            VALUES ($isbn, $titulo, $autor, $anio, $categoria, $disponible)
            RETURNING id;";

        command.Parameters.AddWithValue("$isbn", libro.Isbn);
        command.Parameters.AddWithValue("$titulo", libro.Titulo);
        command.Parameters.AddWithValue("$autor", libro.Autor);
        command.Parameters.AddWithValue("$anio", libro.Anio);
        command.Parameters.AddWithValue("$categoria", libro.Categoria);
        command.Parameters.AddWithValue("$disponible", libro.Disponible ? 1 : 0);

        return Convert.ToInt64(command.ExecuteScalar());
    }

    // SELECT de todos los libros
    public IReadOnlyList<Libro> ObtenerTodos()
    {
        List<Libro> libros = new List<Libro>();

        using SqliteConnection connection = _database.GetConnection();
        using SqliteCommand command = connection.CreateCommand();

        command.CommandText = @"
            SELECT id, isbn, titulo, autor, anio, categoria, disponible
            FROM libros
            ORDER BY id;";

        using SqliteDataReader reader = command.ExecuteReader();
        while (reader.Read())
        {
            libros.Add(MapearLibro(reader));
        }

        return libros;
    }

    // SELECT de un libro por ID (devuelve null si no existe)
    public Libro? ObtenerPorId(long id)
    {
        using SqliteConnection connection = _database.GetConnection();
        using SqliteCommand command = connection.CreateCommand();

        command.CommandText = @"
            SELECT id, isbn, titulo, autor, anio, categoria, disponible
            FROM libros
            WHERE id = $id;";
        command.Parameters.AddWithValue("$id", id);

        using SqliteDataReader reader = command.ExecuteReader();
        if (reader.Read())
        {
            return MapearLibro(reader);
        }

        return null;
    }

    // UPDATE: devuelve true si se modificó alguna fila
    public bool Actualizar(Libro libro)
    {
        using SqliteConnection connection = _database.GetConnection();
        using SqliteCommand command = connection.CreateCommand();

        command.CommandText = @"
            UPDATE libros
            SET isbn = $isbn, titulo = $titulo, autor = $autor,
                anio = $anio, categoria = $categoria, disponible = $disponible
            WHERE id = $id;";

        command.Parameters.AddWithValue("$isbn", libro.Isbn);
        command.Parameters.AddWithValue("$titulo", libro.Titulo);
        command.Parameters.AddWithValue("$autor", libro.Autor);
        command.Parameters.AddWithValue("$anio", libro.Anio);
        command.Parameters.AddWithValue("$categoria", libro.Categoria);
        command.Parameters.AddWithValue("$disponible", libro.Disponible ? 1 : 0);
        command.Parameters.AddWithValue("$id", libro.Id);

        return command.ExecuteNonQuery() > 0;
    }

    // DELETE: devuelve true si se eliminó alguna fila
    public bool Eliminar(long id)
    {
        using SqliteConnection connection = _database.GetConnection();
        using SqliteCommand command = connection.CreateCommand();

        command.CommandText = "DELETE FROM libros WHERE id = $id;";
        command.Parameters.AddWithValue("$id", id);

        return command.ExecuteNonQuery() > 0;
    }

    // COUNT con ExecuteScalar
    public long Contar()
    {
        using SqliteConnection connection = _database.GetConnection();
        using SqliteCommand command = connection.CreateCommand();

        command.CommandText = "SELECT COUNT(*) FROM libros;";

        return Convert.ToInt64(command.ExecuteScalar());
    }

    // Convierte una fila de la base de datos en un objeto Libro
    private Libro MapearLibro(SqliteDataReader reader)
    {
        Libro libro = new Libro();
        libro.Id = reader.GetInt32(0);
        libro.Isbn = reader.GetString(1);
        libro.Titulo = reader.GetString(2);
        libro.Autor = reader.GetString(3);
        libro.Anio = reader.GetInt32(4);
        libro.Categoria = reader.GetString(5);
        libro.Disponible = reader.GetInt32(6) == 1;
        return libro;
    }
}