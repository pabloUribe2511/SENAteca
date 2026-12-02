using System;
using Microsoft.Data.Sqlite;

class Program

{
    // Base de datos, repositorios y servicios
    static Database database = new Database();

    static ILibroRepository libroRepository = new LibroRepository(database);
    static IUsuarioRepository usuarioRepository = new UsuarioRepository(database);
    static IPrestamoRepository prestamoRepository = new PrestamoRepository(database);

    static LibroService libroService = new LibroService(libroRepository);
    static UsuarioService usuarioService = new UsuarioService(usuarioRepository);
    static PrestamoService prestamoService = new PrestamoService(prestamoRepository, libroRepository, usuarioRepository);

       static void Main(string[] args)
    {
        // Permite mostrar tildes y ñ correctamente en la consola
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        // Crea las tablas si todavía no existen
        try
        {
            database.Initialize();
            prestamoService.ActualizarEstados();   // marca como vencidos los préstamos que ya pasaron su fecha límite
        }
        catch (SqliteException ex)
        {
            Console.WriteLine("No se pudo iniciar la base de datos: " + ex.Message);
            return;
        }

        ShowMainMenu();
    }

    // ==================== MENÚ PRINCIPAL ====================
       static void ShowMainMenu()
    {
        bool salir = false;

        while (!salir)
        {
            Console.Clear();
            Console.WriteLine("====================================");
            Console.WriteLine("              SENAteca");
            Console.WriteLine("====================================");
            Console.WriteLine("1. Libros");
            Console.WriteLine("2. Usuarios");
            Console.WriteLine("3. Préstamos");
            Console.WriteLine("4. Búsquedas y reportes");
            Console.WriteLine("5. Guardar / Cargar datos");
            Console.WriteLine("6. Salir");
            Console.WriteLine("------------------------------------");

            int opcion = ReadOption("Seleccione una opción: ");

            // Cualquier error de las opciones se captura aquí y se muestra un mensaje
            try
            {
                switch (opcion)
                {
                    case 1:
                        ShowBooksMenu();
                        break;
                    case 2:
                        ShowUsersMenu();
                        break;
                    case 3:
                        ShowLoansMenu();
                        break;
                    case 4:
                        ShowSearchReportsMenu();
                        break;
                    case 5:
                        ShowPersistenceMenu();
                        break;
                    case 6:
                        ConfirmExitAndSave();
                        salir = true;
                        break;
                    default:
                        Console.WriteLine("Opción no válida. Intente de nuevo.");
                        Pause();
                        break;
                }
            }
            catch (BibliotecaException ex)
            {
                // Errores de reglas de negocio (dato inválido, libro no disponible, etc.)
                ShowError(ex.Message);
            }
            catch (SqliteException ex) when (ex.SqliteErrorCode == 19)
            {
                // Código 19 = SQLITE_CONSTRAINT (dato duplicado, clave foránea, etc.)
                ShowError(GetConstraintMessage(ex));
            }
            catch (SqliteException ex)
            {
                ShowError("Error en la base de datos: " + ex.Message);
            }
        }
    }
    // ==================== SUBMENÚS (por ahora solo "stubs") ====================


    // ==================== MÓDULO LIBROS ====================
    static void ShowBooksMenu()
    {
        bool volver = false;

        while (!volver)
        {
            Console.Clear();
            Console.WriteLine("====================================");
            Console.WriteLine("            MENÚ DE LIBROS");
            Console.WriteLine("====================================");
            Console.WriteLine("1. Registrar libro");
            Console.WriteLine("2. Listar libros");
            Console.WriteLine("3. Ver detalle de un libro");
            Console.WriteLine("4. Actualizar libro");
            Console.WriteLine("5. Eliminar libro");
            Console.WriteLine("0. Volver al menú principal");
            Console.WriteLine("------------------------------------");

            int opcion = ReadOption("Seleccione una opción: ");

            switch (opcion)
            {
                case 1:
                    RegisterBook();
                    break;
                case 2:
                    ListBooksMenu();
                    break;
                case 3:
                    ViewBookDetail();
                    break;
                case 4:
                    UpdateBookMenu();
                    break;
                case 5:
                    DeleteBook();
                    break;
                case 0:
                    volver = true;
                    break;
                default:
                    Console.WriteLine("Opción no válida. Intente de nuevo.");
                    Pause();
                    break;
            }
        }
    }

    static void RegisterBook()
    {
        Console.WriteLine("--- Registrar libro ---");

        Libro libro = new Libro();
        libro.Isbn = ReadText("ISBN: ");
        libro.Titulo = ReadText("Título: ");
        libro.Autor = ReadText("Autor: ");
        libro.Anio = ReadOption("Año: ");
        libro.Categoria = ReadText("Categoría: ");

        long id = libroService.AgregarLibro(libro);
        Console.WriteLine("Libro registrado con ID: " + id);
        Pause();
    }

    static void ViewBookDetail()
    {
        Console.WriteLine("--- Ver detalle de libro ---");
        int id = ReadOption("Ingrese el ID del libro: ");
        Libro? libro = libroService.BuscarPorId(id);

        if (libro != null)
        {
            Console.WriteLine(libro.DetalleCompleto());
            Console.WriteLine("¿Disponible?: " + libro.Disponible);
            Console.WriteLine("ToString(): " + libro.ToString());
        }
        else
        {
            Console.WriteLine("No se encontró un libro con el ID: " + id);
        }
        Pause();
    }

    static void DeleteBook()
    {
        Console.WriteLine("--- Eliminar libro ---");
        int id = ReadOption("Ingrese el ID del libro a eliminar: ");
        Libro? libro = libroService.BuscarPorId(id);

        if (libro == null)
        {
            Console.WriteLine("No se encontró un libro con el ID: " + id);
        }
        else if (!libro.Disponible)
        {
            Console.WriteLine("No se puede eliminar: el libro está prestado.");
        }
        else
        {
            libroService.EliminarLibro(libro);
            Console.WriteLine("Libro eliminado: " + libro.Titulo);
        }
        Pause();
    }

    // Stubs temporales (se completan en los siguientes commits)
    static void ListBooksMenu()
    {
        bool volver = false;

        while (!volver)
        {
            Console.Clear();
            Console.WriteLine("====================================");
            Console.WriteLine("            LISTAR LIBROS");
            Console.WriteLine("====================================");
            Console.WriteLine("1. Listar todos");
            Console.WriteLine("2. Listar disponibles");
            Console.WriteLine("3. Listar prestados");
            Console.WriteLine("0. Volver al menú de libros");
            Console.WriteLine("------------------------------------");

            int opcion = ReadOption("Seleccione una opción: ");

            switch (opcion)
            {
                case 1:
                    ListBooksAll();
                    break;
                case 2:
                    ListBooksAvailable();
                    break;
                case 3:
                    ListBooksBorrowed();
                    break;
                case 0:
                    volver = true;
                    break;
                default:
                    Console.WriteLine("Opción no válida. Intente de nuevo.");
                    Pause();
                    break;
            }
        }
    }

    static void ListBooksAll()
    {
        Console.WriteLine("--- Listar todos los libros ---");
        PrintBooks(libroService.ObtenerTodos());
        Pause();
    }

    static void ListBooksAvailable()
    {
        Console.WriteLine("--- Listar libros disponibles ---");
        PrintBooks(libroService.ObtenerDisponibles());
        Pause();
    }

    static void ListBooksBorrowed()
    {
        Console.WriteLine("--- Listar libros prestados ---");
        PrintBooks(libroService.ObtenerPrestados());
        Pause();
    }

    
      static void UpdateBookMenu()
    {
        bool volver = false;

        while (!volver)
        {
            Console.Clear();
            Console.WriteLine("====================================");
            Console.WriteLine("           ACTUALIZAR LIBRO");
            Console.WriteLine("====================================");
            Console.WriteLine("1. Editar título");
            Console.WriteLine("2. Editar autor");
            Console.WriteLine("3. Editar año / categoría");
            Console.WriteLine("0. Volver al menú de libros");
            Console.WriteLine("------------------------------------");

            int opcion = ReadOption("Seleccione una opción: ");

            switch (opcion)
            {
                case 1:
                    EditBookTitle();
                    break;
                case 2:
                    EditBookAuthor();
                    break;
                case 3:
                    EditBookYearCategory();
                    break;
                case 0:
                    volver = true;
                    break;
                default:
                    Console.WriteLine("Opción no válida. Intente de nuevo.");
                    Pause();
                    break;
            }
        }
    }

    static void EditBookTitle()
    {
        Console.WriteLine("--- Editar título ---");
        int id = ReadOption("Ingrese el ID del libro: ");
        Libro? libro = libroService.BuscarPorId(id);

        if (libro == null)
        {
            Console.WriteLine("No se encontró un libro con el ID: " + id);
        }
        else
        {
            Console.WriteLine("Título actual: " + libro.Titulo);
            libro.Titulo = ReadText("Nuevo título: ");
            libroService.ActualizarLibro(libro);
            Console.WriteLine("Título actualizado.");
        }
        Pause();
    }

    static void EditBookAuthor()
    {
        Console.WriteLine("--- Editar autor ---");
        int id = ReadOption("Ingrese el ID del libro: ");
        Libro? libro = libroService.BuscarPorId(id);

        if (libro == null)
        {
            Console.WriteLine("No se encontró un libro con el ID: " + id);
        }
        else
        {
            Console.WriteLine("Autor actual: " + libro.Autor);
            libro.Autor = ReadText("Nuevo autor: ");
            libroService.ActualizarLibro(libro);
            Console.WriteLine("Autor actualizado.");
        }
        Pause();
    }

    static void EditBookYearCategory()
    {
        Console.WriteLine("--- Editar año / categoría ---");
        int id = ReadOption("Ingrese el ID del libro: ");
        Libro? libro = libroService.BuscarPorId(id);

        if (libro == null)
        {
            Console.WriteLine("No se encontró un libro con el ID: " + id);
        }
        else
        {
            Console.WriteLine("Año actual: " + libro.Anio + " | Categoría actual: " + libro.Categoria);
            libro.Anio = ReadOption("Nuevo año: ");
            libro.Categoria = ReadText("Nueva categoría: ");
            libroService.ActualizarLibro(libro);
            Console.WriteLine("Año y categoría actualizados.");
        }
        Pause();
    }

       // ==================== MÓDULO USUARIOS ====================
    static void ShowUsersMenu()
    {
        bool volver = false;

        while (!volver)
        {
            Console.Clear();
            Console.WriteLine("====================================");
            Console.WriteLine("          MENÚ DE USUARIOS");
            Console.WriteLine("====================================");
            Console.WriteLine("1. Registrar usuario");
            Console.WriteLine("2. Listar usuarios");
            Console.WriteLine("3. Ver detalle de un usuario");
            Console.WriteLine("4. Actualizar usuario");
            Console.WriteLine("5. Eliminar usuario");
            Console.WriteLine("0. Volver al menú principal");
            Console.WriteLine("------------------------------------");

            int opcion = ReadOption("Seleccione una opción: ");

            switch (opcion)
            {
                case 1:
                    RegisterUser();
                    break;
                case 2:
                    ListUsers();
                    break;
                case 3:
                    ViewUserDetail();
                    break;
                case 4:
                    UpdateUserMenu();
                    break;
                case 5:
                    DeleteUser();
                    break;
                case 0:
                    volver = true;
                    break;
                default:
                    Console.WriteLine("Opción no válida. Intente de nuevo.");
                    Pause();
                    break;
            }
        }
    }

    static void RegisterUser()
    {
        Console.WriteLine("--- Registrar usuario ---");

        Usuario usuario = new Usuario();
        usuario.Nombre = ReadText("Nombre: ");
        usuario.Documento = ReadText("Documento: ");
        usuario.Contacto = ReadText("Contacto: ");

        long id = usuarioService.AgregarUsuario(usuario);
        Console.WriteLine("Usuario registrado con ID: " + id);
        Pause();
    }
    static void ListUsers()
    {
        Console.WriteLine("--- Listar usuarios ---");
        PrintUsers(usuarioService.ObtenerTodos());
        Pause();
    }

    static void ViewUserDetail()
    {
        Console.WriteLine("--- Ver detalle de usuario ---");
        int id = ReadOption("Ingrese el ID del usuario: ");
        Usuario? usuario = usuarioService.BuscarPorId(id);

        if (usuario != null)
        {
            Console.WriteLine(usuario.DetalleCompleto());
            Console.WriteLine("¿Activo?: " + usuario.Activo);
            Console.WriteLine("ToString(): " + usuario.ToString());
        }
        else
        {
            Console.WriteLine("No se encontró un usuario con el ID: " + id);
        }
        Pause();
    }


    // Stubs temporales (se completan en los siguientes commits)
       static void UpdateUserMenu()
    {
        bool volver = false;

        while (!volver)
        {
            Console.Clear();
            Console.WriteLine("====================================");
            Console.WriteLine("          ACTUALIZAR USUARIO");
            Console.WriteLine("====================================");
            Console.WriteLine("1. Editar nombre");
            Console.WriteLine("2. Editar contacto");
            Console.WriteLine("3. Activar / desactivar");
            Console.WriteLine("0. Volver al menú de usuarios");
            Console.WriteLine("------------------------------------");

            int opcion = ReadOption("Seleccione una opción: ");

            switch (opcion)
            {
                case 1:
                    EditUserName();
                    break;
                case 2:
                    EditUserContact();
                    break;
                case 3:
                    ToggleUserActiveStatus();
                    break;
                case 0:
                    volver = true;
                    break;
                default:
                    Console.WriteLine("Opción no válida. Intente de nuevo.");
                    Pause();
                    break;
            }
        }
    }

    static void EditUserName()
    {
        Console.WriteLine("--- Editar nombre ---");
        int id = ReadOption("Ingrese el ID del usuario: ");
        Usuario? usuario = usuarioService.BuscarPorId(id);

        if (usuario == null)
        {
            Console.WriteLine("No se encontró un usuario con el ID: " + id);
        }
        else
        {
            Console.WriteLine("Nombre actual: " + usuario.Nombre);
            usuario.Nombre = ReadText("Nuevo nombre: ");
            usuarioService.ActualizarUsuario(usuario);
            Console.WriteLine("Nombre actualizado.");
        }
        Pause();
    }

    static void EditUserContact()
    {
        Console.WriteLine("--- Editar contacto ---");
        int id = ReadOption("Ingrese el ID del usuario: ");
        Usuario? usuario = usuarioService.BuscarPorId(id);

        if (usuario == null)
        {
            Console.WriteLine("No se encontró un usuario con el ID: " + id);
        }
        else
        {
            Console.WriteLine("Contacto actual: " + usuario.Contacto);
            usuario.Contacto = ReadText("Nuevo contacto: ");
            usuarioService.ActualizarUsuario(usuario);
            Console.WriteLine("Contacto actualizado.");
        }
        Pause();
    }

    static void ToggleUserActiveStatus()
    {
        Console.WriteLine("--- Activar / desactivar usuario ---");
        int id = ReadOption("Ingrese el ID del usuario: ");
        Usuario? usuario = usuarioService.BuscarPorId(id);

        if (usuario == null)
        {
            Console.WriteLine("No se encontró un usuario con el ID: " + id);
        }
        else
        {
            usuario.Activo = !usuario.Activo;   // si estaba activo pasa a inactivo, y al revés
            usuarioService.ActualizarUsuario(usuario);

            if (usuario.Activo)
            {
                Console.WriteLine("El usuario " + usuario.Nombre + " ahora está ACTIVO.");
            }
            else
            {
                Console.WriteLine("El usuario " + usuario.Nombre + " ahora está INACTIVO.");
            }
        }
        Pause();
    }


   static void DeleteUser()
    {
        Console.WriteLine("--- Eliminar usuario ---");
        int id = ReadOption("Ingrese el ID del usuario a eliminar: ");
        Usuario? usuario = usuarioService.BuscarPorId(id);

        if (usuario == null)
        {
            Console.WriteLine("No se encontró un usuario con el ID: " + id);
        }
        else
        {
            // Regla: no se puede eliminar si tiene préstamos que no ha devuelto
            bool tienePrestamosActivos = false;
            foreach (Prestamo prestamo in prestamoService.ObtenerTodos())
            {
                if (prestamo.IdUsuario == usuario.Id && prestamo.Estado != EstadoPrestamo.Devuelto)
                {
                    tienePrestamosActivos = true;
                }
            }

            if (tienePrestamosActivos)
            {
                Console.WriteLine("No se puede eliminar: el usuario tiene préstamos activos.");
            }
            else
            {
                usuarioService.EliminarUsuario(usuario);
                Console.WriteLine("Usuario eliminado: " + usuario.Nombre);
            }
        }
        Pause();
    }


    // ==================== MÓDULO PRÉSTAMOS ====================
    static void ShowLoansMenu()
    {
        bool volver = false;

        while (!volver)
        {
            Console.Clear();
            Console.WriteLine("====================================");
            Console.WriteLine("         MENÚ DE PRÉSTAMOS");
            Console.WriteLine("====================================");
            Console.WriteLine("1. Crear préstamo");
            Console.WriteLine("2. Listar préstamos");
            Console.WriteLine("3. Ver detalle de un préstamo");
            Console.WriteLine("4. Registrar devolución");
            Console.WriteLine("5. Eliminar préstamo");
            Console.WriteLine("0. Volver al menú principal");
            Console.WriteLine("------------------------------------");

            int opcion = ReadOption("Seleccione una opción: ");

            switch (opcion)
            {
                case 1:
                    CreateLoan();
                    break;
                case 2:
                    ListLoansMenu();
                    break;
                case 3:
                    ViewLoanDetail();
                    break;
                case 4:
                    RegisterReturn();
                    break;
                case 5:
                    DeleteLoan();
                    break;
                case 0:
                    volver = true;
                    break;
                default:
                    Console.WriteLine("Opción no válida. Intente de nuevo.");
                    Pause();
                    break;
            }
        }
    }

    static void CreateLoan()
    {
        Console.WriteLine("--- Crear préstamo ---");
        int idLibro = ReadOption("ID del libro: ");
        int idUsuario = ReadOption("ID del usuario: ");
        int dias = ReadOption("Días de préstamo: ");

        Prestamo prestamo = new Prestamo(0, idLibro, idUsuario, DateTime.Now, DateTime.Now.AddDays(dias));
        long id = prestamoService.RegistrarPrestamo(prestamo);

        Console.WriteLine("Préstamo creado con ID: " + id + ". El libro quedó marcado como no disponible.");
        Pause();
    }

    // Stubs temporales (se completan en los siguientes commits)
    static void ListLoansMenu()
    {
        bool volver = false;

        while (!volver)
        {
            Console.Clear();
            Console.WriteLine("====================================");
            Console.WriteLine("          LISTAR PRÉSTAMOS");
            Console.WriteLine("====================================");
            Console.WriteLine("1. Todos");
            Console.WriteLine("2. Activos");
            Console.WriteLine("3. Cerrados");
            Console.WriteLine("0. Volver al menú de préstamos");
            Console.WriteLine("------------------------------------");

            int opcion = ReadOption("Seleccione una opción: ");

            switch (opcion)
            {
                case 1:
                    ListLoansAll();
                    break;
                case 2:
                    ListLoansActive();
                    break;
                case 3:
                    ListLoansClosed();
                    break;
                case 0:
                    volver = true;
                    break;
                default:
                    Console.WriteLine("Opción no válida. Intente de nuevo.");
                    Pause();
                    break;
            }
        }
    }

    static void ListLoansAll()
    {
        Console.WriteLine("--- Listar todos los préstamos ---");
        PrintLoans(prestamoService.ObtenerTodos());
        Pause();
    }

    static void ListLoansActive()
    {
        Console.WriteLine("--- Listar préstamos activos ---");
        PrintLoans(prestamoService.BuscarPorEstado(EstadoPrestamo.Activo));
        Pause();
    }

    static void ListLoansClosed()
    {
        Console.WriteLine("--- Listar préstamos cerrados ---");
        PrintLoans(prestamoService.BuscarPorEstado(EstadoPrestamo.Devuelto));
        Pause();
    }

    static void ViewLoanDetail()
    {
        Console.WriteLine("--- Ver detalle de préstamo ---");
        int id = ReadOption("Ingrese el ID del préstamo: ");
        Prestamo? prestamo = prestamoService.BuscarPorId(id);

        if (prestamo != null)
        {
            Console.WriteLine(prestamo.DetalleCompleto());
            Console.WriteLine();
            Console.WriteLine("Estado: " + prestamo.Estado);
            Console.WriteLine("¿Está vencido?: " + prestamo.EstaVencido());
            Console.WriteLine("Días transcurridos: " + prestamo.DiasTranscurridos());
            Console.WriteLine("ToString(): " + prestamo.ToString());
        }
        else
        {
            Console.WriteLine("No se encontró un préstamo con el ID: " + id);
        }
        Pause();
    }

    static void RegisterReturn()
    {
        Console.WriteLine("--- Registrar devolución ---");
        int id = ReadOption("Ingrese el ID del préstamo: ");

        prestamoService.RegistrarDevolucion(id);

        Console.WriteLine("Préstamo " + id + " marcado como devuelto. El libro quedó disponible.");
        Pause();
    }

    static void DeleteLoan()
    {
        Console.WriteLine("--- Eliminar préstamo ---");
        int id = ReadOption("Ingrese el ID del préstamo a eliminar: ");
        Prestamo? prestamo = prestamoService.BuscarPorId(id);

        if (prestamo == null)
        {
            Console.WriteLine("No se encontró un préstamo con el ID: " + id);
        }
        else if (prestamo.Estado != EstadoPrestamo.Devuelto)
        {
            Console.WriteLine("No se puede eliminar: solo se eliminan préstamos ya devueltos.");
        }
        else
        {
            prestamoService.EliminarPrestamo(prestamo);
            Console.WriteLine("Préstamo eliminado.");
        }
        Pause();
    }
      // ==================== MÓDULO BÚSQUEDAS Y REPORTES ====================
    static void ShowSearchReportsMenu()
    {
        bool volver = false;

        while (!volver)
        {
            Console.Clear();
            Console.WriteLine("====================================");
            Console.WriteLine("       BÚSQUEDAS Y REPORTES");
            Console.WriteLine("====================================");
            Console.WriteLine("1. Buscar libro");
            Console.WriteLine("2. Buscar usuario");
            Console.WriteLine("3. Reportes");
            Console.WriteLine("0. Volver al menú principal");
            Console.WriteLine("------------------------------------");

            int opcion = ReadOption("Seleccione una opción: ");

            switch (opcion)
            {
                case 1:
                    SearchBook();
                    break;
                case 2:
                    SearchUser();
                    break;
                case 3:
                    ReportsMenu();
                    break;
                case 0:
                    volver = true;
                    break;
                default:
                    Console.WriteLine("Opción no válida. Intente de nuevo.");
                    Pause();
                    break;
            }
        }
    }

    static void SearchBook()
    {
        Console.WriteLine("--- Buscar libro ---");
        string texto = ReadText("Ingrese ISBN, título o autor a buscar: ");

        Console.WriteLine();
        Console.WriteLine("Resultado por ISBN:");
        Libro? porIsbn = libroService.BuscarPorIsbn(texto);
        if (porIsbn != null)
        {
            Console.WriteLine(porIsbn.ResumenCorto());
        }
        else
        {
            Console.WriteLine("No hay libros para mostrar.");
        }

        Console.WriteLine();
        Console.WriteLine("Resultados por título:");
        PrintBooks(libroService.BuscarPorTitulo(texto));

        Console.WriteLine();
        Console.WriteLine("Resultados por autor:");
        PrintBooks(libroService.BuscarPorAutor(texto));

        Pause();
    }

       static void SearchUser()
    {
        Console.WriteLine("--- Buscar usuario ---");
        string texto = ReadText("Ingrese documento o nombre a buscar: ");

        Console.WriteLine();
        Console.WriteLine("Resultado por documento:");
        Usuario? porDocumento = usuarioService.BuscarPorDocumento(texto);
        if (porDocumento != null)
        {
            Console.WriteLine(porDocumento.ResumenCorto());
        }
        else
        {
            Console.WriteLine("No hay usuarios para mostrar.");
        }

        Console.WriteLine();
        Console.WriteLine("Resultados por nombre:");
        PrintUsers(usuarioService.BuscarPorNombre(texto));

        Pause();
    }

    // Stub temporal (se completa en el siguiente commit)
     static void ReportsMenu()
    {
        bool volver = false;

        while (!volver)
        {
            Console.Clear();
            Console.WriteLine("====================================");
            Console.WriteLine("              REPORTES");
            Console.WriteLine("====================================");
            Console.WriteLine("1. Reporte por usuario");
            Console.WriteLine("2. Reporte por libro");
            Console.WriteLine("3. Reporte de préstamos vencidos");
            Console.WriteLine("4. Resumen general");
            Console.WriteLine("5. Comparación Array vs List");
            Console.WriteLine("6. Listados ordenados");
            Console.WriteLine("0. Volver a búsquedas y reportes");
            Console.WriteLine("------------------------------------");

            int opcion = ReadOption("Seleccione una opción: ");

            switch (opcion)
            {
                case 1:
                    ReportByUser();
                    break;
                case 2:
                    ReportByBook();
                    break;
                case 3:
                    ReportOverdue();
                    break;
                case 4:
                    ReportSummary();
                    break;
                case 5:
                    ShowArrayVsListDemo();
                    break;
                case 6:
                    ShowSortedLists();
                    break;
                case 0:
                    volver = true;
                    break;
                default:
                    Console.WriteLine("Opción no válida. Intente de nuevo.");
                    Pause();
                    break;
            }
        }
    }

    static void ReportByUser()
    {
        Console.WriteLine("--- Reporte por usuario ---");
        string id = ReadText("Ingrese el ID o documento del usuario: ");
        Console.WriteLine("Aquí se mostrarán los préstamos del usuario: " + id);
        Pause();
    }

    static void ReportByBook()
    {
        Console.WriteLine("--- Reporte por libro ---");
        string id = ReadText("Ingrese el ID o ISBN del libro: ");
        Console.WriteLine("Aquí se mostrará el historial de préstamos del libro: " + id);
        Pause();
    }

    static void ReportOverdue()
    {
        Console.WriteLine("--- Reporte de préstamos vencidos ---");
        PrintLoans(prestamoService.BuscarPorEstado(EstadoPrestamo.Vencido));
        Pause();
    }

    static void ReportSummary()
    {
        Console.WriteLine("--- Resumen general (KPIs) ---");

        Console.WriteLine();
        Console.WriteLine("LIBROS");
        Console.WriteLine("Total de libros: " + libroService.TotalLibros());
        Console.WriteLine("Disponibles: " + libroService.TotalDisponibles());
        Console.WriteLine("Prestados: " + libroService.TotalPrestados());

        Console.WriteLine();
        Console.WriteLine("USUARIOS");
        Console.WriteLine("Total de usuarios: " + usuarioService.TotalUsuarios());
        Console.WriteLine("Activos: " + usuarioService.TotalActivos());
        Console.WriteLine("Inactivos: " + usuarioService.TotalInactivos());

        Console.WriteLine();
        Console.WriteLine("PRÉSTAMOS");
        Console.WriteLine("Total de préstamos: " + prestamoService.TotalPrestamos());
        Console.WriteLine("Activos: " + prestamoService.TotalActivos());
        Console.WriteLine("Vencidos: " + prestamoService.TotalVencidos());
        Console.WriteLine("Devueltos: " + prestamoService.TotalDevueltos());
        Console.WriteLine("Promedio de días de préstamo: " + prestamoService.PromedioDiasPrestamo().ToString("F1"));

        Pause();
    }
        // Comparación entre un array y una List
    static void ShowArrayVsListDemo()
    {
        Console.WriteLine("--- Comparación Array vs List ---");
        Console.WriteLine();

        // ARRAY: el tamaño se define al crearlo y no cambia
        string[] titulosArray = new string[3];
        titulosArray[0] = "Cien años de soledad";
        titulosArray[1] = "El principito";
        titulosArray[2] = "Rayuela";
        // titulosArray[3] = "Don Quijote";   // ERROR: el array solo tiene 3 posiciones

        Console.WriteLine("ARRAY (tamaño fijo = " + titulosArray.Length + "):");
        for (int i = 0; i < titulosArray.Length; i++)
        {
            Console.WriteLine("  " + titulosArray[i]);
        }

        // LIST: el tamaño crece y se reduce solo
        List<string> titulosList = new List<string>();
        titulosList.Add("Cien años de soledad");
        titulosList.Add("El principito");
        titulosList.Add("Rayuela");
        titulosList.Add("Don Quijote");        // se puede agregar sin problema
        titulosList.Remove("El principito");   // y también eliminar

        Console.WriteLine();
        Console.WriteLine("LIST (tamaño dinámico, Count = " + titulosList.Count + "):");
        foreach (string titulo in titulosList)
        {
            Console.WriteLine("  " + titulo);
        }

        Console.WriteLine();
        Console.WriteLine("DIFERENCIAS:");
        Console.WriteLine("- Array: tamaño fijo. Para agregar uno más hay que crear otro array y copiar todo.");
        Console.WriteLine("- List: tamaño dinámico. Tiene Add, Remove, Sort, Contains, etc.");
        Console.WriteLine("- Array se usa con .Length y List con .Count.");
        Console.WriteLine("Por eso los servicios usan List<T>: los libros, usuarios y préstamos cambian todo el tiempo.");
        Pause();
    }

    // Listados ordenados (se completa en las siguientes ramas)
    static void ShowSortedLists()
    {
        Console.WriteLine("--- Listados ordenados ---");

        Console.WriteLine();
        Console.WriteLine("Libros ordenados por título:");
        PrintBooks(libroService.OrdenarPorTitulo());

        Console.WriteLine();
        Console.WriteLine("Libros ordenados por año:");
        PrintBooks(libroService.OrdenarPorAnio());

        Console.WriteLine();
        Console.WriteLine("Usuarios ordenados por nombre:");
        PrintUsers(usuarioService.OrdenarPorNombre());

        Console.WriteLine();
        Console.WriteLine("Préstamos ordenados por fecha límite:");
        PrintLoans(prestamoService.OrdenarPorFechaLimite());
        
        Pause();
    }
    // ==================== MÓDULO GUARDAR / CARGAR DATOS ====================
    static void ShowPersistenceMenu()
    {
        bool volver = false;

        while (!volver)
        {
            Console.Clear();
            Console.WriteLine("====================================");
            Console.WriteLine("        GUARDAR / CARGAR DATOS");
            Console.WriteLine("====================================");
            Console.WriteLine("1. Guardar datos");
            Console.WriteLine("2. Cargar datos");
            Console.WriteLine("3. Reiniciar datos");
            Console.WriteLine("0. Volver al menú principal");
            Console.WriteLine("------------------------------------");

            int opcion = ReadOption("Seleccione una opción: ");

            switch (opcion)
            {
                case 1:
                    SaveData();
                    break;
                case 2:
                    LoadData();
                    break;
                case 3:
                    ResetData();
                    break;
                case 0:
                    volver = true;
                    break;
                default:
                    Console.WriteLine("Opción no válida. Intente de nuevo.");
                    Pause();
                    break;
            }
        }
    }

        // ==================== SALIR ====================
    // Pregunta si desea guardar antes de salir (S/N)
    static void ConfirmExitAndSave()
    {
        Console.WriteLine("--- Salir ---");

        if (ReadYesNo("¿Guardar antes de salir? (S/N): "))
        {
            SaveData();
        }
        else
        {
            Console.WriteLine("Los datos ya estaban guardados en la base de datos.");
        }

        Console.WriteLine("Saliendo de SENAteca... ¡Hasta pronto!");
    }

    static void SaveData()
    {
        Console.WriteLine("--- Guardar datos ---");
        Console.WriteLine("Los datos se guardan automáticamente en SQLite cada vez que se registra, actualiza o elimina algo.");
        Console.WriteLine("Archivo: " + database.RutaBd);
        Pause();
    }

    static void LoadData()
    {
        Console.WriteLine("--- Cargar datos ---");

        if (libroService.ObtenerTodos().Count > 0 || usuarioService.ObtenerTodos().Count > 0)
        {
            Console.WriteLine("Ya hay datos guardados en la base de datos.");
            Console.WriteLine("Use 'Reiniciar datos' si quiere cargar los datos de ejemplo.");
        }
        else
        {
            LoadSampleData();
            Console.WriteLine("Se cargaron los datos de ejemplo.");
        }
        Pause();
    }

    // Stub temporal (se completa en el siguiente commit)
    // Pregunta S/N y devuelve true si el usuario confirma
    static bool ConfirmResetData()
    {
        Console.WriteLine("Esta acción eliminará todos los datos guardados.");
        return ReadYesNo("¿Está seguro de reiniciar los datos? (S/N): ");
    }

    static void ResetData()
    {
        Console.WriteLine("--- Reiniciar datos ---");

        if (ConfirmResetData())
        {
            database.ReiniciarDatos();
            Console.WriteLine("Se eliminaron todos los libros, usuarios y préstamos.");
        }
        else
        {
            Console.WriteLine("Operación cancelada. No se reiniciaron los datos.");
        }

        Pause();
    }

    
    // ==================== DATOS DE EJEMPLO ====================
    // Inserta datos de ejemplo en la base de datos (usa los servicios)
    static void LoadSampleData()
    {
        // ----- Libros -----
        Libro libro1 = new Libro(0, "Cien años de soledad", "Gabriel García Márquez", 1967, "Novela");
        libro1.Isbn = "978-0001";
        Libro libro2 = new Libro(0, "El principito", "Antoine de Saint-Exupéry", 1943, "Fábula");
        libro2.Isbn = "978-0002";
        Libro libro3 = new Libro(0, "Don Quijote de la Mancha", "Miguel de Cervantes", 1605, "Novela");
        libro3.Isbn = "978-0003";
        Libro libro4 = new Libro(0, "Rayuela", "Julio Cortázar", 1963, "Novela");
        libro4.Isbn = "978-0004";
        Libro libro5 = new Libro(0, "El amor en los tiempos del cólera", "Gabriel García Márquez", 1985, "Novela");
        libro5.Isbn = "978-0005";

        libroService.AgregarLibro(libro1);
        libroService.AgregarLibro(libro2);
        libroService.AgregarLibro(libro3);
        libroService.AgregarLibro(libro4);
        libroService.AgregarLibro(libro5);

        // ----- Usuarios -----
        Usuario usuario1 = new Usuario(0, "Juan Pablo Uribe", "1001234567", "juan@correo.com");
        Usuario usuario2 = new Usuario(0, "María Gómez", "1007654321", "maria@correo.com");
        usuario2.Activo = false;   // inactivo
        Usuario usuario3 = new Usuario(0, "Carlos Pérez", "1009998887", "carlos@correo.com");

        usuarioService.AgregarUsuario(usuario1);
        usuarioService.AgregarUsuario(usuario2);
        usuarioService.AgregarUsuario(usuario3);

        
        // ----- Préstamos (se registran con transacción) -----
        DateTime hoy = DateTime.Now;

        // Activo: libro 2 al usuario 1, hace 5 días, límite en 2 días
        Prestamo prestamo1 = new Prestamo(0, libro2.Id, usuario1.Id, hoy.AddDays(-5), hoy.AddDays(2));
        prestamoService.RegistrarPrestamo(prestamo1);

        // Vencido: libro 4 al usuario 3, hace 20 días, el límite fue hace 6 días
        Prestamo prestamo2 = new Prestamo(0, libro4.Id, usuario3.Id, hoy.AddDays(-20), hoy.AddDays(-6));
        prestamoService.RegistrarPrestamo(prestamo2);

        // Devuelto: libro 1 al usuario 1, se registra y luego se devuelve
        Prestamo prestamo3 = new Prestamo(0, libro1.Id, usuario1.Id, hoy.AddDays(-30), hoy.AddDays(-16));
        long idPrestamo3 = prestamoService.RegistrarPrestamo(prestamo3);
        prestamoService.RegistrarDevolucion((int)idPrestamo3);

        // Marca como Vencido los préstamos que ya pasaron su fecha límite
        prestamoService.ActualizarEstados();

    }
        // ==================== MOSTRAR LISTAS ====================
    static void PrintBooks(List<Libro> lista)
    {
        if (lista.Count == 0)
        {
            Console.WriteLine("No hay libros para mostrar.");
        }

        foreach (Libro libro in lista)
        {
            Console.WriteLine(libro.ResumenCorto());
        }
    }
    static void PrintUsers(List<Usuario> lista)
    {
        if (lista.Count == 0)
        {
            Console.WriteLine("No hay usuarios para mostrar.");
        }

        foreach (Usuario usuario in lista)
        {
            Console.WriteLine(usuario.ResumenCorto());
        }
    }

    static void PrintLoans(List<Prestamo> lista)
    {
        if (lista.Count == 0)
        {
            Console.WriteLine("No hay préstamos para mostrar.");
        }

        foreach (Prestamo prestamo in lista)
        {
            Console.WriteLine(prestamo.ResumenCorto());
        }
    }

    // ==================== UTILIDADES ====================

    // Lee una opción numérica. Si lo escrito no es un número, devuelve -1
    static int ReadOption(string mensaje)
    {
        Console.Write(mensaje);
        string entrada = Console.ReadLine() ?? "";

        int opcion;
        if (int.TryParse(entrada, out opcion))
        {
            return opcion;
        }

        return -1;
    }

        // Pide un texto y repite la pregunta si el usuario no escribe nada
    static string ReadText(string mensaje)
    {
        string texto = "";

        while (texto.Trim() == "")
        {
            Console.Write(mensaje);
            texto = Console.ReadLine() ?? "";

            if (texto.Trim() == "")
            {
                Console.WriteLine("No puede estar vacío. Intente de nuevo.");
            }
        }

        return texto;
    }

        // Pregunta S/N y repite hasta que escriban S o N. Devuelve true si es S
    static bool ReadYesNo(string mensaje)
    {
        while (true)
        {
            Console.Write(mensaje);
            string respuesta = (Console.ReadLine() ?? "").Trim().ToUpper();

            if (respuesta == "S")
            {
                return true;
            }
            else if (respuesta == "N")
            {
                return false;
            }

            Console.WriteLine("Respuesta no válida. Escriba S o N.");
        }
    }

    // Detiene la pantalla hasta que el usuario presione Enter
    static void Pause()
    {
        Console.WriteLine();
        Console.WriteLine("Presione Enter para continuar...");
        Console.ReadLine();
    }

        // Muestra un mensaje de error y espera Enter
    static void ShowError(string mensaje)
    {
        Console.WriteLine();
        Console.WriteLine("Error: " + mensaje);
        Pause();
    }

    // Convierte el error 19 de SQLite en un mensaje comprensible
    static string GetConstraintMessage(SqliteException ex)
    {
        if (ex.Message.Contains("libros.isbn"))
        {
            return "Ya existe un libro con ese ISBN.";
        }
        if (ex.Message.Contains("usuarios.documento"))
        {
            return "Ya existe un usuario con ese documento.";
        }
        if (ex.Message.Contains("FOREIGN KEY"))
        {
            return "No se puede eliminar: el registro está relacionado con otros datos (por ejemplo, préstamos).";
        }
        return "Se violó una restricción de la base de datos.";
    }
}