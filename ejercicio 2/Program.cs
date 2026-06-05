using System;

namespace AdministracionUsuarios
{
    // =========================================================
    // 1. CREAMOS EL MOLDE (LA CLASE USUARIO)
    // =========================================================
    class Usuario
    {
        // Atributos privados para proteger los datos
        private string dni;
        private string nombre;
        private string direccion;
        private string telefono;
        private bool sancionPendiente;

        // Constructor para inicializar el usuario cuando lo creamos
        public Usuario(string d, string n, string dir, string tel, bool sancion)
        {
            dni = d;
            nombre = n;
            direccion = dir;
            telefono = tel;
            sancionPendiente = sancion;
        }

        // --- GETTERS (Para leer los datos) ---
        public string GetDni() { return dni; }
        public string GetNombre() { return nombre; }
        public string GetDireccion() { return direccion; }
        public string GetTelefono() { return telefono; }
        public bool GetSancionPendiente() { return sancionPendiente; }

        // --- SETTERS (Para modificar los datos) ---
        public void SetDni(string d) { dni = d; }
        public void SetNombre(string n) { nombre = n; }
        public void SetDireccion(string dir) { direccion = dir; }
        public void SetTelefono(string tel) { telefono = tel; }
        public void SetSancionPendiente(bool sancion) { sancionPendiente = sancion; }
    }

    // =========================================================
    // 2. MAIN: PROGRAMA PRINCIPAL
    // =========================================================
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== SISTEMA DE GESTIÓN DE USUARIOS ===\n");

            // 1. Creamos un nuevo usuario (le pasamos los datos al constructor)
            // Ponemos "false" al final indicando que arranca sin sanciones
            Usuario cliente = new Usuario("35123456", "Martín Gómez", "Calle Falsa 123", "11-4567-8910", false);

            Console.WriteLine("¡Usuario creado con éxito!\n");

            // 2. Mostramos los datos usando los métodos Get
            Console.WriteLine("--- DATOS DEL USUARIO ---");
            Console.WriteLine("DNI: " + cliente.GetDni());
            Console.WriteLine("Nombre: " + cliente.GetNombre());
            Console.WriteLine("Dirección: " + cliente.GetDireccion());
            Console.WriteLine("Teléfono: " + cliente.GetTelefono());

            // Evaluamos la sanción para mostrar un mensaje más amigable que un simple "False"
            if (cliente.GetSancionPendiente() == true)
            {
                Console.WriteLine("Estado: TIENE una sanción pendiente.");
            }
            else
            {
                Console.WriteLine("Estado: NO tiene sanciones (Al día).");
            }

            // 3. Simulamos que el usuario se muda y comete una infracción usando los Setters
            Console.WriteLine("\n... Actualizando datos del usuario ...");

            cliente.SetDireccion("Av. Corrientes 456"); // Le cambiamos la dirección
            cliente.SetSancionPendiente(true);          // Le aplicamos una sanción

            // 4. Volvemos a mostrar los datos actualizados
            Console.WriteLine("\n--- DATOS ACTUALIZADOS ---");
            Console.WriteLine("Nueva Dirección: " + cliente.GetDireccion());

            if (cliente.GetSancionPendiente() == true)
            {
                Console.WriteLine("Nuevo Estado: ATENCIÓN - El usuario ahora TIENE una sanción pendiente.");
            }

            Console.WriteLine("\n======================================");
            Console.WriteLine("Presioná cualquier tecla para salir...");
            Console.ReadKey();
        }
    }
}
