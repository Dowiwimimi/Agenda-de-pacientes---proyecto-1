using System;

namespace AgendaClinica
{
    // clase que representa a la entidad Paciente
    public class Paciente
    {
        // propiedades de la clase
        public string Nombre { get; set; }
        public string Cedula { get; set; }
        public int Edad { get; set; }
        public string Telefono { get; set; }
        public string Fecha { get; set; }
        public string Hora { get; set; }

        // constructor para inicializar el objeto Paciente
        public Paciente(string nombre, string cedula, int edad, string telefono, string fecha, string hora)
        {
            Nombre = nombre;
            Cedula = cedula;
            Edad = edad;
            Telefono = telefono;
            Fecha = fecha;
            Hora = hora;
        }

        // método para mostrar los datos de forma ordenada
        public void MostrarDatos()
        {
            Console.WriteLine($"Cédula: {Cedula} | Paciente: {Nombre} | Edad: {Edad} años | Teléfono: {Telefono} | Fecha: {Fecha} | Hora: {Hora}");
        }
    }

    class Program
    {
        // se define un vector con un límite de capacidad para la clínica
        static Paciente[] listaTurnos = new Paciente[50];
        static int contadorPacientes = 0;

        static void Main(string[] args)
        {
            int opcion = 0;

            do
            {
                Console.Clear();
                Console.WriteLine("   SISTEMA DE GESTIÓN DE TURNOS - CLÍNICA OASIS   ");
                Console.WriteLine("1. Registrar nuevo turno");
                Console.WriteLine("2. Visualizar todos los turnos ");
                Console.WriteLine("3. Consultar turno por cédula");
                Console.WriteLine("4. Salir");
                Console.Write("Seleccione una opción: ");
                
                if (int.TryParse(Console.ReadLine(), out opcion))
                {
                    switch (opcion)
                    {
                        case 1:
                            RegistrarTurno();
                            break;
                        case 2:
                            MostrarReporteria();
                            break;
                        case 3:
                            ConsultarPorCedula();
                            break;
                        case 4:
                            Console.WriteLine("\nSaliendo del sistema...");
                            break;
                        default:
                            Console.WriteLine("\nOpción no válida. Intente de nuevo.");
                            Console.ReadKey();
                            break;
                    }
                }
                else
                {
                    Console.WriteLine("\nPor favor, ingrese un número válido.");
                    Console.ReadKey();
                    opcion = 0;
                }

            } while (opcion != 4);
        }

        // método para registrar un paciente en el vector
        static void RegistrarTurno()
        {
            Console.Clear();
            Console.WriteLine("-- Registro de nuevo turno --");

            if (contadorPacientes >= listaTurnos.Length)
            {
                Console.WriteLine("Error: La agenda de turnos está llena por el día de hoy.");
                Console.ReadKey();
                return;
            }

            Console.Write("Ingrese el nombre completo del paciente: ");
            string nombre = Console.ReadLine();

            Console.Write("Ingrese la cédula de identidad: ");
            string cedula = Console.ReadLine();

            Console.Write("Ingrese la edad: ");
            int edad;
            while (!int.TryParse(Console.ReadLine(), out edad) || edad < 0)
            {
                Console.Write("Edad no válida. Ingrese nuevamente: ");
            }

            Console.Write("Ingrese el número de teléfono: ");
            string telefono = Console.ReadLine();

            Console.Write("Ingrese la fecha del turno (DD/MM/AAAA): ");
            string fecha = Console.ReadLine();

            Console.Write("Ingrese la hora del turno (HH:MM): ");
            string hora = Console.ReadLine();

            // creamos la instancia del objeto y lo guardamos en la estructura del vector
            listaTurnos[contadorPacientes] = new Paciente(nombre, cedula, edad, telefono, fecha, hora);
            contadorPacientes++;

            Console.WriteLine("\n¡Turno registrado exitosamente!");
            Console.ReadKey();
        }

        // método de reportería para visualizar los elementos de la estructura
        static void MainReporteria() // este método no se utiliza, se mantiene para referencia de estructura
        {}

        static void MostrarReporteria()
        {
            Console.Clear();
            Console.WriteLine("-- Reporte General de Turnos Registrados --");

            if (contadorPacientes == 0)
            {
                Console.WriteLine("No hay turnos registrados en el sistema actualmente.");
            }
            else
            {
                for (int i = 0; i < contadorPacientes; i++)
                {
                    Console.Write($"[{i + 1}] ");
                    listaTurnos[i].MostrarDatos();
                }
            }

            Console.WriteLine("\nPresione cualquier tecla para regresar al menú.");
            Console.ReadKey();
        }

        // método de consulta específica dentro del vector
        static void ConsultarPorCedula()
        {
            Console.Clear();
            Console.WriteLine("-- Consulta de paciente por cédula --");

            if (contadorPacientes == 0)
            {
                Console.WriteLine("No hay turnos registrados en el sistema.");
                Console.ReadKey();
                return;
            }

            Console.Write("Ingrese la cédula del paciente a buscar: ");
            string cedulaBuscar = Console.ReadLine();
            bool encontrado = false;

            for (int i = 0; i < contadorPacientes; i++)
            {
                if (listaTurnos[i].Cedula == cedulaBuscar)
                {
                    Console.WriteLine("\nTurno encontrado:");
                    listaTurnos[i].MostrarDatos();
                    encontrado = true;
                    break;
                }
            }

            if (!encontrado)
            {
                Console.WriteLine("\nNo se encontró ningún turno asociado a este número de cédula.");
            }

            Console.WriteLine("\nPresione cualquier tecla para regresar.");
            Console.ReadKey();
        }
    }
}