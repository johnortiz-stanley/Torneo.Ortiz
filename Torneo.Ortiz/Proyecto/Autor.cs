using System;
using BibliotecaApp.Data;

namespace BibliotecaApp.Proyecto
{
    public class Autor
    {
        // Atributos privados
        private int id;
        private string nombre;
        private string nacionalidad;

        public int Id { => id; set => id = value; }

        public string Nombre
        {
            get => nombre;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new Exception("El nombre del autor no puede estar vacío.");
                nombre = value;
            }
        }

        public string Nacionalidad
        {
            get => nacionalidad;
            set => nacionalidad = string.IsNullOrWhiteSpace(value) ? "Desconocida" : value;
        }

        public Autor(string nombre, string nacionalidad)
        {
            this.Nombre = nombre;
            this.Nacionalidad = nacionalidad;

          
            this.id = Database.Autores.Count == 0 ? 1 : Database.Autores.Max(a => a.Id) + 1;
        }
        public void Imprimir()
        {
            Console.WriteLine($"ID: {this.Id} | Autor: {this.Nombre} | Nacionalidad: {this.Nacionalidad}");
        }
    }
}
