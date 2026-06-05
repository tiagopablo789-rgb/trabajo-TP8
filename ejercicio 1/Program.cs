using System;

namespace SistemaDeFechas
{
    // =========================================================
    // 1. CREAMOS LA INTERFAZ (EL CONTRATO)
    // Se suele poner una "I" mayúscula al principio del nombre por convención
    // =========================================================
    interface IFecha
    {
        // Solo declaramos cómo se llama y qué recibe, no le ponemos código adentro
        string Formatear(int dia, int mes, int anio);
    }

    // =========================================================
    // 2. CREAMOS LA CLASE ABSTRACTA (EL CONCEPTO BASE)
    // =========================================================
    abstract class Region
    {
        // Atributo protegido para que los hijos lo puedan usar
        protected string nombreRegion;

        // Constructor
        public Region(string nombre)
        {
            nombreRegion = nombre;
        }

        // Getter y Setter
        public string GetNombreRegion() { return nombreRegion; }
        public void SetNombreRegion(string nombre) { nombreRegion = nombre; }
    }

    // =========================================================
    // 3. CLASES HIJAS (Heredan de la clase y firman el contrato de la interfaz)
    // Para hacer ambas cosas, se separan por coma:  HeredaDe , ImplementaA
    // =========================================================
    class RegionArgentina : Region, IFecha
    {
        // Constructor: le pasa el nombre al padre
        public RegionArgentina(string nombre) : base(nombre)
        {
        }

        // Implementamos el método obligatorio de la interfaz
        public string Formatear(int dia, int mes, int anio)
        {
            // Formato Argentino: dd/MM/AAAA
            // Usamos .ToString("00") para que si le pasás un 5, escriba "05" y quede más prolijo
            return dia.ToString("00") + "/" + mes.ToString("00") + "/" + anio;
        }
    }

    class RegionInglesa : Region, IFecha
    {
        public RegionInglesa(string nombre) : base(nombre)
        {
        }

        public string Formatear(int dia, int mes, int anio)
        {
            // Formato Inglés: MM/dd/AAAA (El mes va primero)
            return mes.ToString("00") + "/" + dia.ToString("00") + "/" + anio;
        }
    }

    // =========================================================
    // 4. MAIN: PROGRAMA PRINCIPAL
    // =========================================================
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== FORMATEADOR DE FECHAS (INTERFACES) ===\n");

            // Creamos las dos regiones
            RegionArgentina arg = new RegionArgentina("República Argentina");
            RegionInglesa eng = new RegionInglesa("Reino Unido");

            // Vamos a usar una fecha de prueba: 9 de Julio de 1816
            int diaPrueba = 9;
            int mesPrueba = 7;
            int anioPrueba = 1816;

            Console.WriteLine("Fecha original a formatear: Día " + diaPrueba + ", Mes " + mesPrueba + ", Año " + anioPrueba + "\n");

            // Llamamos al método Formatear de la región Argentina
            Console.WriteLine("-> Formato en " + arg.GetNombreRegion() + ":");
            Console.WriteLine(arg.Formatear(diaPrueba, mesPrueba, anioPrueba));

            Console.WriteLine("\n-------------------------------------------");

            // Llamamos al método Formatear de la región Inglesa
            Console.WriteLine("-> Formato en " + eng.GetNombreRegion() + ":");
            Console.WriteLine(eng.Formatear(diaPrueba, mesPrueba, anioPrueba));

            Console.WriteLine("\n===========================================");
            Console.WriteLine("Presioná cualquier tecla para salir...");
            Console.ReadKey();
        }
    }
}