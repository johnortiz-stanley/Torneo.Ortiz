using System;
using System.Collections.Generic;
using System.IO;
using BibliotecaApp.Data;

namespace BibliotecaApp.Proyecto
{
    public static class Database
    {
        private static readonly string RutaCarpeta = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Datos");
        private static readonly string RutaAutores = Path.Combine(RutaCarpeta, "autores.json");
        private static readonly string RutaLibros = Path.Combine(RutaCarpeta, "libros.json");
        private static readonly string RutaPrestamos = Path.Combine(RutaCarpeta, "prestamos.json");

        public static List<Autor> Autores { get; set; } = new List<Autor>();
        public static List<Libro> Libros { get; set; } = new List<Libro>();
        public static List<Prestamo> Prestamos { get; set; } = new List<Prestamo>();

        public static void CargarDatos()
        {
            Autores = ArchivoJson.Cargar<Autor>(RutaAutores);
            Libros = ArchivoJson.Cargar<Libro>(RutaLibros);
            Prestamos = ArchivoJson.Cargar<Prestamo>(RutaPrestamos);
        }

        public static void GuardarAutores() => ArchivoJson.Guardar(RutaAutores, Autores);
        public static void GuardarLibros() => ArchivoJson.Guardar(RutaLibros, Libros);
        public static void GuardarPrestamos() => ArchivoJson.Guardar(RutaPrestamos, Prestamos);
    }
}
