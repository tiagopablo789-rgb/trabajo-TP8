using System;

namespace EjercicioClases
{
    class Program
    {
        static void Main(string[] args)
        {
            // Probamos la clase Libro
            Libro miLibro = new Libro("L001", "El principito", 96);
            Console.WriteLine(miLibro.ToString());

            Console.WriteLine("------------------------------------------------");

            // Probamos la clase Pelicula
            Pelicula miPelicula = new Pelicula("P001", "Inception", 2010, "Christopher Nolan");
            Console.WriteLine(miPelicula.ToString());

            Console.ReadLine(); // Para que no se cierre la consola inmediatamente
        }
    }

    // ==========================================
    // CLASE BASE: Material
    // ==========================================
    public class Material
    {
        // Atributos protegidos (# en el diagrama)
        protected string codigo;
        protected string titulo;

        // Constructor
        public Material(string codigo, string titulo)
        {
            this.codigo = codigo;
            this.titulo = titulo;
        }

        // Getters y Setters
        public string GetCodigo()
        {
            return codigo;
        }

        public void SetCodigo(string codigo)
        {
            this.codigo = codigo;
        }

        public string GetTitulo()
        {
            return titulo;
        }

        public void SetTitulo(string titulo)
        {
            this.titulo = titulo;
        }

        // Método ToString
        public override string ToString()
        {
            return $"Código: {codigo} | Título: {titulo}";
        }
    }

    // ==========================================
    // CLASE HIJA: Libro
    // ==========================================
    public class Libro : Material
    {
        // Atributo privado (- en el diagrama)
        private int numPaginas;

        // Constructor que hereda de Material (usa : base)
        public Libro(string codigo, string titulo, int numPaginas) : base(codigo, titulo)
        {
            this.numPaginas = numPaginas;
        }

        // Getter y Setter
        public int GetNumPaginas()
        {
            return numPaginas;
        }

        public void SetNumPaginas(int numPaginas)
        {
            this.numPaginas = numPaginas;
        }

        // Sobrescribe el ToString sumando lo de la clase base
        public override string ToString()
        {
            return base.ToString() + $" | Páginas: {numPaginas}";
        }
    }

    // ==========================================
    // CLASE HIJA: Pelicula
    // ==========================================
    public class Pelicula : Material
    {
        // Atributos privados (- en el diagrama)
        private int anyoEstreno;
        private string director;

        // Constructor que hereda de Material
        public Pelicula(string codigo, string titulo, int anyoEstreno, string director) : base(codigo, titulo)
        {
            this.anyoEstreno = anyoEstreno;
            this.director = director;
        }

        // Getters y Setters
        public int GetAnyoEstreno()
        {
            return anyoEstreno;
        }

        public void SetAnyoEstreno(int anyoEstreno)
        {
            this.anyoEstreno = anyoEstreno;
        }

        public string GetDirector()
        {
            return director;
        }

        public void SetDirector(string director)
        {
            this.director = director;
        }

        // Sobrescribe el ToString sumando lo de la clase base
        public override string ToString()
        {
            return base.ToString() + $" | Año: {anyoEstreno} | Director: {director}";
        }
    }
}