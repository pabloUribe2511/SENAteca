    using Microsoft.Data.Sqlite;

public class Database
{
    private readonly string _connectionString;

    // Ruta del archivo biblioteca.db (sirve para mostrarla o inspeccionarla)
    public string RutaBd { get; }

    public Database()
    {
        // Carpeta local de datos del usuario (en Windows: AppData\Local)
        string carpeta = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        RutaBd = Path.Combine(carpeta, "biblioteca.db");

        // Armamos la cadena de conexión
        SqliteConnectionStringBuilder builder = new SqliteConnectionStringBuilder();
        builder.DataSource = RutaBd;
        builder.Mode = SqliteOpenMode.ReadWriteCreate;   // crea el archivo si no existe
        builder.ForeignKeys = true;                       // activa las claves foráneas
        _connectionString = builder.ToString();
    }

    // Devuelve una conexión ya abierta
    public SqliteConnection GetConnection()
    {
        SqliteConnection connection = new SqliteConnection(_connectionString);
        try
        {
            connection.Open();
            return connection;
        }
        catch
        {
            connection.Dispose();   // si falla al abrir, se libera y se vuelve a lanzar el error
            throw;
        }
    }

        // Crea las tablas si todavía no existen
    public void Initialize()
    {
        using SqliteConnection connection = GetConnection();
        using SqliteCommand command = connection.CreateCommand();

        command.CommandText = @"
            CREATE TABLE IF NOT EXISTS libros (
                id INTEGER PRIMARY KEY,
                isbn TEXT NOT NULL UNIQUE,
                titulo TEXT NOT NULL CHECK(length(trim(titulo)) > 0),
                autor TEXT NOT NULL,
                anio INTEGER NOT NULL CHECK(anio > 0),
                categoria TEXT NOT NULL DEFAULT '',
                disponible INTEGER NOT NULL DEFAULT 1 CHECK(disponible IN (0, 1))
            ) STRICT;

            CREATE TABLE IF NOT EXISTS usuarios (
                id INTEGER PRIMARY KEY,
                documento TEXT NOT NULL UNIQUE,
                nombre TEXT NOT NULL CHECK(length(trim(nombre)) > 0),
                contacto TEXT NOT NULL DEFAULT '',
                activo INTEGER NOT NULL DEFAULT 1 CHECK(activo IN (0, 1))
            ) STRICT;

            
            CREATE TABLE IF NOT EXISTS prestamos (
                id INTEGER PRIMARY KEY,
                libro_id INTEGER NOT NULL,
                usuario_id INTEGER NOT NULL,
                fecha_prestamo TEXT NOT NULL,
                fecha_limite TEXT NOT NULL,
                fecha_devolucion TEXT,
                estado TEXT NOT NULL DEFAULT 'Activo' CHECK(estado IN ('Activo', 'Devuelto', 'Vencido')),
                FOREIGN KEY (libro_id) REFERENCES libros(id),
                FOREIGN KEY (usuario_id) REFERENCES usuarios(id)
            ) STRICT;
        ";

        command.ExecuteNonQuery();
    }

        // Borra todos los registros (primero los préstamos, por las claves foráneas)
    public void ReiniciarDatos()
    {
        using SqliteConnection connection = GetConnection();
        using SqliteCommand command = connection.CreateCommand();

        command.CommandText = @"
            DELETE FROM prestamos;
            DELETE FROM usuarios;
            DELETE FROM libros;";

        command.ExecuteNonQuery();
    }
}

//base de datos