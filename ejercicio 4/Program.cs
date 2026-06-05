using System;
using System.Collections.Generic;

namespace EjercicioBiblioteca
{
    class Program
    {
        static void Main(string[] args)
        {
            // 1. Creamos los materiales
            Libro libro1 = new Libro("L001", "El principito", 96);
            Pelicula pelicula1 = new Pelicula("P001", "Inception", 2010, "Christopher Nolan");

            // 2. Creamos el usuario
            Usuario usuario = new Usuario("Juan Pérez", "U001");

            // 3. Creamos los préstamos asociando los materiales
            Prestamo prestamo1 = new Prestamo("05/06/2026", "12/06/2026", libro1);
            Prestamo prestamo2 = new Prestamo("05/06/2026", "15/06/2026", pelicula1);

            // 4. Agregamos los préstamos al usuario
            usuario.AgregarPrestamo(prestamo1);
            usuario.AgregarPrestamo(prestamo2);

            // 5. Mostramos los resultados en la consola
            Console.WriteLine("=== DATOS DEL USUARIO ===");
            Console.WriteLine("Nombre: " + usuario.GetNombre() + " | ID: " + usuario.GetIdUsuario());
            Console.WriteLine("\n=== PRÉSTAMOS ACTIVOS ===");
            usuario.MostrarPrestamos();

            Console.WriteLine("\nPresioná cualquier tecla para salir...");
            Console.ReadLine();
        }
    }

    // ==========================================
    // CLASE: Usuario (Faltaba agregarla)
    // ==========================================
    public class Usuario
    {
        private string nombre;
        private string idUsuario;

        // Usamos una Lista para guardar todos los préstamos sin límite de tamaño
        private List<Prestamo> listaPrestamos;

        public Usuario(string nombre, string idUsuario)
        {
            this.nombre = nombre;
            this.idUsuario = idUsuario;
            this.listaPrestamos = new List<Prestamo>(); // Inicializamos la lista vacía
        }

        public string GetNombre() { return this.nombre; }
        public string GetIdUsuario() { return this.idUsuario; }

        public void AgregarPrestamo(Prestamo nuevoPrestamo)
        {
            this.listaPrestamos.Add(nuevoPrestamo); // .Add guarda el objeto automáticamente
        }

        public void MostrarPrestamos()
        {
            if (this.listaPrestamos.Count == 0)
            {
                Console.WriteLine("No hay préstamos activos.");
            }
            else
            {
                // Recorremos la lista e imprimimos cada préstamo
                foreach (Prestamo p in this.listaPrestamos)
                {
                    Console.WriteLine("- " + p.ToString());
                }
            }
        }
    }

    // ==========================================
    // CLASE: Prestamo (Faltaba agregarla)
    // ==========================================
    public class Prestamo
    {
        private string fechaInicio;
        private string fechaFin;

        // Guardamos el objeto Material entero (puede ser un Libro o una Película por polimorfismo)
        private Material materialPrestado;

        public Prestamo(string fechaInicio, string fechaFin, Material materialPrestado)
        {
            this.fechaInicio = fechaInicio;
            this.fechaFin = fechaFin;
            this.materialPrestado = materialPrestado;
        }

        // Sobrescribimos el ToString para que al imprimir el préstamo se vea prolijo
        public override string ToString()
        {
            return "Del " + this.fechaInicio + " al " + this.fechaFin + "\n    ↳ " + this.materialPrestado.ToString();
        }
    }

    // ==========================================
    // CLASE BASE: Material
    // ==========================================
    public class Material
    {
        protected string codigo;
        protected string titulo;

        public Material(string codigo, string titulo)
        {
            this.codigo = codigo;
            this.titulo = titulo;
        }

        public string GetCodigo() { return this.codigo; }
        public void SetCodigo(string codigo) { this.codigo = codigo; }

        public string GetTitulo() { return this.titulo; }
        public void SetTitulo(string titulo) { this.titulo = titulo; }

        public override string ToString()
        {
            return "Código: " + this.codigo + " | Título: " + this.titulo;
        }
    }

    // ==========================================
    // CLASE HIJA: Libro
    // ==========================================
    public class Libro : Material
    {
        private int numPaginas;

        public Libro(string codigo, string titulo, int numPaginas) : base(codigo, titulo)
        {
            this.numPaginas = numPaginas;
        }

        public int GetNumPaginas() { return this.numPaginas; }
        public void SetNumPaginas(int numPaginas) { this.numPaginas = numPaginas; }

        public override string ToString()
        {
            return base.ToString() + " [Libro - Páginas: " + this.numPaginas + "]";
        }
    }

    // ==========================================
    // CLASE HIJA: Pelicula
    // ==========================================
    public class Pelicula : Material
    {
        private int anyoEstreno;
        private string director;

        public Pelicula(string codigo, string titulo, int anyoEstreno, string director) : base(codigo, titulo)
        {
            this.anyoEstreno = anyoEstreno;
            this.director = director;
        }

        public int GetAnyoEstreno() { return this.anyoEstreno; }
        public void SetAnyoEstreno(int anyoEstreno) { this.anyoEstreno = anyoEstreno; }

        public string GetDirector() { return this.director; }
        public void SetDirector(string director) { this.director = director; }

        public override string ToString()
        {
            return base.ToString() + " [Película - Año: " + this.anyoEstreno + " | Director: " + this.director + "]";
        }
    }
}