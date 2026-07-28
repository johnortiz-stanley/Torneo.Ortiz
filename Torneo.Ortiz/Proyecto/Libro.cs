using System;
using BibliotecaApp.Data;

namespace BibliotecaApp.Proyecto
{
    public class Libro
    {
        // Atributos privados
        private int id;
        private string titulo;
        private string isbn;
        private Autor autor;
        private bool disponible;

        public int Id { => id; set => id = value; }

        public string Titulo
        {
            get => titulo;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new Exception("El título del libro no puede estar vacío.");
                titulo = value;
            }
        }

        public string Isbn
        {
            get => isbn;
            set
            {
                if (value.Length < 10)
                    throw new Exception("El ISBN debe tener al menos 10 caracteres.");
                isbn = value;
            }
        }

        public Autor Autor { => autor; set => autor = value; }
        public bool Disponible { => disponible; set => disponible = value; }

        public Libro(string titulo, string isbn, Autor autor)
        {
            this.Titulo = titulo;
            this.Isbn = isbn;
            this.Autor = autor;
            this.Disponible = true;

          
            this.id = Database.Libros.Count == 0 ? 1 : Database.Libros.Max(l => l.Id) + 1;
        }

        public void Imprimir()
        {
            Console.WriteLine($"ID: {this.Id} | Título: {this.Titulo} | ISBN: {this.Isbn}");
            Console.WriteLine($"   Autor: {(this.Autor != null ? this.Autor.Nombre : "Sin Autor")}");
            Console.WriteLine($"   Estado: {(this.Disponible ? "Disponible" : "Prestado")}");
        }
    }
}
