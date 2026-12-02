using Microsoft.Data.Sqlite;

public class PrestamoRepository : IPrestamoRepository
{
    private readonly Database _database;

    public PrestamoRepository(Database database)
    {
        _database = database;
    }

    public long Crear(Prestamo prestamo)
    {
        using SqliteConnection connection = _database.GetConnection();
        using SqliteCommand command = connection.CreateCommand();

        command.CommandText = @"
            INSERT INTO prestamos (libro_id, usuario_id, fecha_prestamo, fecha_limite, fecha_devolucion, estado)
            VALUES ($libroId, $usuarioId, $fechaPrestamo, $fechaLimite, $fechaDevolucion, $estado)
            RETURNING id;";

        AgregarParametros(command, prestamo);

        return Convert.ToInt64(command.ExecuteScalar());
    }

    public IReadOnlyList<Prestamo> ObtenerTodos()
    {
        List<Prestamo> prestamos = new List<Prestamo>();

        using SqliteConnection connection = _database.GetConnection();
        using SqliteCommand command = connection.CreateCommand();

        command.CommandText = @"
            SELECT id, libro_id, usuario_id, fecha_prestamo, fecha_limite, fecha_devolucion, estado
            FROM prestamos
            ORDER BY id;";

        using SqliteDataReader reader = command.ExecuteReader();
        while (reader.Read())
        {
            prestamos.Add(MapearPrestamo(reader));
        }

        return prestamos;
    }

    public Prestamo? ObtenerPorId(long id)
    {
        using SqliteConnection connection = _database.GetConnection();
        using SqliteCommand command = connection.CreateCommand();

        command.CommandText = @"
            SELECT id, libro_id, usuario_id, fecha_prestamo, fecha_limite, fecha_devolucion, estado
            FROM prestamos
            WHERE id = $id;";
        command.Parameters.AddWithValue("$id", id);

        using SqliteDataReader reader = command.ExecuteReader();
        if (reader.Read())
        {
            return MapearPrestamo(reader);
        }

        return null;
    }

    public bool Actualizar(Prestamo prestamo)
    {
        using SqliteConnection connection = _database.GetConnection();
        using SqliteCommand command = connection.CreateCommand();

        command.CommandText = @"
            UPDATE prestamos
            SET libro_id = $libroId, usuario_id = $usuarioId,
                fecha_prestamo = $fechaPrestamo, fecha_limite = $fechaLimite,
                fecha_devolucion = $fechaDevolucion, estado = $estado
            WHERE id = $id;";

        AgregarParametros(command, prestamo);
        command.Parameters.AddWithValue("$id", prestamo.Id);

        return command.ExecuteNonQuery() > 0;
    }

    public bool Eliminar(long id)
    {
        using SqliteConnection connection = _database.GetConnection();
        using SqliteCommand command = connection.CreateCommand();

        command.CommandText = "DELETE FROM prestamos WHERE id = $id;";
        command.Parameters.AddWithValue("$id", id);

        return command.ExecuteNonQuery() > 0;
    }

    // COUNT con ExecuteScalar, filtrando por estado
    public long ContarPorEstado(EstadoPrestamo estado)
    {
        using SqliteConnection connection = _database.GetConnection();
        using SqliteCommand command = connection.CreateCommand();

        command.CommandText = "SELECT COUNT(*) FROM prestamos WHERE estado = $estado;";
        command.Parameters.AddWithValue("$estado", estado.ToString());

        return Convert.ToInt64(command.ExecuteScalar());
    }

    // Parámetros que se repiten en el INSERT y en el UPDATE
    private void AgregarParametros(SqliteCommand command, Prestamo prestamo)
    {
        command.Parameters.AddWithValue("$libroId", prestamo.IdLibro);
        command.Parameters.AddWithValue("$usuarioId", prestamo.IdUsuario);
        // Las fechas se guardan como texto ISO 8601 (ejemplo: 2026-12-02T10:30:00)
        command.Parameters.AddWithValue("$fechaPrestamo", prestamo.FechaPrestamo.ToString("s"));
        command.Parameters.AddWithValue("$fechaLimite", prestamo.FechaLimite.ToString("s"));

        // La fecha de devolución puede ser null (todavía no se devuelve)
        if (prestamo.FechaDevolucion.HasValue)
        {
            command.Parameters.AddWithValue("$fechaDevolucion", prestamo.FechaDevolucion.Value.ToString("s"));
        }
        else
        {
            command.Parameters.AddWithValue("$fechaDevolucion", DBNull.Value);
        }

        // El enum se guarda como texto: "Activo", "Devuelto" o "Vencido"
        command.Parameters.AddWithValue("$estado", prestamo.Estado.ToString());
    }

    private Prestamo MapearPrestamo(SqliteDataReader reader)
    {
        Prestamo prestamo = new Prestamo();
        prestamo.Id = reader.GetInt32(0);
        prestamo.IdLibro = reader.GetInt32(1);
        prestamo.IdUsuario = reader.GetInt32(2);
        prestamo.FechaPrestamo = DateTime.Parse(reader.GetString(3));
        prestamo.FechaLimite = DateTime.Parse(reader.GetString(4));

        if (!reader.IsDBNull(5))
        {
            prestamo.FechaDevolucion = DateTime.Parse(reader.GetString(5));
        }

        prestamo.Estado = Enum.Parse<EstadoPrestamo>(reader.GetString(6));
        return prestamo;
    }
}