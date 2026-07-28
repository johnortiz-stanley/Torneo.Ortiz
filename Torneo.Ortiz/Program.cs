using System;
using BibliotecaApp.Data;
using BibliotecaApp.Proyecto;

namespace BibliotecaApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Database.CargarDatos();
            int opcion = 0;

            do
            {
                Console.Clear();
                Console.WriteLine("==================================================");
                Console.WriteLine("   SISTEMA DE GESTIÓN DE BIBLIOTECA - 2026");
                Console.WriteLine("==================================================");
                Console.WriteLine("1. Registrar Autor");
                Console.WriteLine("2. Listar Autores");
                Console.WriteLine("3. Registrar Libro");
                Console.WriteLine("4. Listar Libros");
                Console.WriteLine("5. Prestar Libro");
                Console.WriteLine("6. Devolver Libro");
                Console.WriteLine("7. Listar Préstamos");
                Console.WriteLine("8. Salir");
                Console.WriteLine("--------------------------------------------------");
                Console.Write("Seleccione una opción: ");

                if (!int.TryParse(Console.ReadLine(), out opcion))
                {
                    opcion = 0;
                }

                switch (opcion)
                {
                    case 1: CrearAutor(); break;
                    case 2: ListarAutores(); break;
                    case 3: CrearLibro(); break;
                    case 4: ListarLibros(); break;
                    case 5: CrearPrestamo(); break;
                    case 6: DevolverPrestamo(); break;
                    case 7: ListarPrestamos(); break;
                    case 8: Console.WriteLine("¡Gracias por usar el sistema!"); break;
                    default:
                        Console.WriteLine("Opción no válida. Presione Enter para continuar...");
                        Console.ReadLine();
                        break;
                }

            } while (opcion != 8);
        }

        // --- MÉTODOS DE AUTOR ---
        static void CrearAutor()
        {
            Console.Clear();
            Console.WriteLine("--- Registrar Autor ---");
            try
            {
                Console.Write("Nombre del Autor: ");
                string nombre = Console.ReadLine();
                Console.Write("Nacionalidad: ");
                string nacionalidad = Console.ReadLine();

                Autor autor = new Autor(nombre, nacionalidad);
                Database.Autores.Add(autor);
                Database.GuardarAutores();

                Console.WriteLine("\n¡Autor registrado con éxito!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nError: {ex.Message}");
            }
            Console.ReadLine();
        }

        static void ListarAutores()
        {
            Console.Clear();
            Console.WriteLine("--- Lista de Autores ---");
            if (Database.Autores.Count == 0)
            {
                Console.WriteLine("No hay autores registrados.");
            }
            else
            {
                foreach (var autor in Database.Autores)
                {
                    autor.Imprimir();
                    Console.WriteLine("----------------------------------");
                }
            }
            Console.ReadLine();
        }

        // --- MÉTODOS DE LIBRO ---
        static void CrearLibro()
        {
            Console.Clear();
            Console.WriteLine("--- Registrar Libro ---");
            if (Database.Autores.Count == 0)
            {
                Console.WriteLine("Primero debe registrar al menos un Autor.");
                Console.ReadLine();
                return;
            }

            try
            {
                Console.Write("Título del Libro: ");
                string titulo = Console.ReadLine();
                Console.Write("ISBN (mínimo 10 dígitos): ");
                string isbn = Console.ReadLine();

                Console.WriteLine("\nSeleccione el ID del Autor:");
                foreach (var a in Database.Autores)
                {
                    Console.WriteLine($"[{a.Id}] - {a.Nombre}");
                }
                Console.Write("ID Autor: ");
                int idAutor = Convert.ToInt32(Console.ReadLine());

                Autor autorSeleccionado = Database.Autores.Find(a => a.Id == idAutor);
                if (autorSeleccionado == null)
                {
                    Console.WriteLine("El autor no existe.");
                    Console.ReadLine();
                    return;
                }

                Libro libro = new Libro(titulo, isbn, autorSeleccionado);
                Database.Libros.Add(libro);
                Database.GuardarLibros();

                Console.WriteLine("\n¡Libro guardado con éxito!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nError: {ex.Message}");
            }
            Console.ReadLine();
        }

        static void ListarLibros()
        {
            Console.Clear();
            Console.WriteLine("--- Lista de Libros ---");
            if (Database.Libros.Count == 0)
            {
                Console.WriteLine("No hay libros registrados.");
            }
            else
            {
                foreach (var libro in Database.Libros)
                {
                    libro.Imprimir();
                    Console.WriteLine("----------------------------------");
                }
            }
            Console.ReadLine();
        }

        static void CrearPrestamo()
        {
            Console.Clear();
            Console.WriteLine("--- Realizar Préstamo ---");
            var librosDisponibles = Database.Libros.Where(l => l.Disponible).ToList();

            if (librosDisponibles.Count == 0)
            {
                Console.WriteLine("No hay libros disponibles para préstamo.");
                Console.ReadLine();
                return;
            }

            try
            {
                Console.WriteLine("Libros Disponibles:");
                foreach (var l in librosDisponibles)
                {
                    Console.WriteLine($"[{l.Id}] - {l.Titulo}");
                }

                Console.Write("\nIngrese el ID del libro: ");
                int idLibro = Convert.ToInt32(Console.ReadLine());

                Libro libroSeleccionado = librosDisponibles.Find(l => l.Id == idLibro);
                if (libroSeleccionado == null)
                {
                    Console.WriteLine("Libro no válido o no disponible.");
                    Console.ReadLine();
                    return;
                }

                Console.Write("Nombre del Usuario que recibe el préstamo: ");
                string usuario = Console.ReadLine();

           
                Prestamo prestamo = new Prestamo(libroSeleccionado, usuario);
                libroSeleccionado.Disponible = false;

                Database.Prestamos.Add(prestamo);
                Database.GuardarPrestamos();
                Database.GuardarLibros();

                Console.WriteLine("\n¡Préstamo realizado con éxito!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nError: {ex.Message}");
            }
            Console.ReadLine();
        }

        static void DevolverPrestamo()
        {
            Console.Clear();
            Console.WriteLine("--- Devolución de Libro ---");
            var prestamosActivos = Database.Prestamos.Where(p => !p.Devuelto).ToList();

            if (prestamosActivos.Count == 0)
            {
                Console.WriteLine("No hay préstamos pendientes.");
                Console.ReadLine();
                return;
            }

            try
            {
                foreach (var p in prestamosActivos)
                {
                    p.Imprimir();
                    Console.WriteLine("----------------------------------");
                }

                Console.Write("Ingrese el ID del préstamo a devolver: ");
                int idPrestamo = Convert.ToInt32(Console.ReadLine());

                Prestamo prestamoEncontrado = prestamosActivos.Find(p => p.Id == idPrestamo);
                if (prestamoEncontrado != null)
                {
                    prestamoEncontrado.MarcarComoDevuelto();
           
                    Libro libroEnLista = Database.Libros.Find(l => l.Id == prestamoEncontrado.Libro.Id);
                    if (libroEnLista != null)
                    {
                        libroEnLista.Disponible = true;
                    }

                    Database.GuardarPrestamos();
                    Database.GuardarLibros();

                    Console.WriteLine("\n¡Libro devuelto exitosamente!");
                }
                else
                {
                    Console.WriteLine("Préstamo no encontrado.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nError: {ex.Message}");
            }
            Console.ReadLine();
        }

        static void ListarPrestamos()
        {
            Console.Clear();
            Console.WriteLine("--- Historial de Préstamos ---");
            if (Database.Prestamos.Count == 0)
            {
                Console.WriteLine("No hay préstamos registrados.");
            }
            else
            {
                foreach (var p in Database.Prestamos)
                {
                    p.Imprimir();
                    Console.WriteLine("----------------------------------");
                }
            }
            Console.ReadLine();
        }
    }
}
