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
}