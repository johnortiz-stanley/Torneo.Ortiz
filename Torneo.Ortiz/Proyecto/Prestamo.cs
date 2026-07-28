using System;
using BibliotecaApp.Generales;

namespace BibliotecaApp.Models
{
    public class Prestamo
    {
        // Atributos privados
        private int id;
        private Libro libro;
        private string usuario;
        private DateTime fechaPrestamo;
        private bool devuelto;

        public int Id { => id; set => id = value; }
        public Libro Libro { => libro; set => libro = value; }

        public string Usuario
        {
            get => usuario;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new Exception("El usuario no puede estar vacío.");
                usuario = value;
            }
        }

        public DateTime FechaPrestamo { => fechaPrestamo; set => fechaPrestamo = value; }
        public bool Devuelto { => devuelto; set => devuelto = value; }

        public Prestamo(Libro libro, string usuario)
        {
            this.Libro = libro;
            this.Usuario = usuario;
            this.FechaPrestamo = DateTime.Now;
            this.Devuelto = false;

            this.id = Database.Prestamos.Count == 0 ? 1 : Database.Prestamos.Max(p => p.Id) + 1;
        }
        public void MarcarComoDevuelto()
        {
            this.Devuelto = true;
            if (this.Libro != null)
            {
                this.Libro.Disponible = true;
            }
        }

        public void Imprimir()
        {
            Console.WriteLine($"Préstamo ID: {this.Id}");
            Console.WriteLine($"   Libro: {(this.Libro != null ? this.Libro.Titulo : "Desconocido")}");
            Console.WriteLine($"   Usuario: {this.Usuario}");
            Console.WriteLine($"   Fecha: {this.FechaPrestamo:dd/MM/yyyy}");
            Console.WriteLine($"   Estado: {(this.Devuelto ? "Devuelto" : "En préstamo")}");
        }
    }
}
