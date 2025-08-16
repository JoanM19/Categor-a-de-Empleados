namespace Categoría_de_Empleados
{
    internal class Program
    {
        static void Main(string[] args)
        {

            {
                List<Empleado> employees = new List<Empleado>();
                bool exit = false;

                while (!exit)
                {
                    Console.WriteLine("\n--- MENÚ NÓMINA ---");
                    Console.WriteLine("1. Agregar asalariado");
                    Console.WriteLine("2. Agregar por hora");
                    Console.WriteLine("3. Agregar por comisión");
                    Console.WriteLine("4. Agregar asalariado con comisión");
                    Console.WriteLine("5. Mostrar nómina");
                    Console.WriteLine("0. Salir");
                    Console.Write("Opción: ");
                    string option = Console.ReadLine()!;

                    switch (option)
                    {
                        case "1":
                            employees.Add(CreateSalaried());
                            break;
                        case "2":
                            employees.Add(CreateHourly());
                            break;
                        case "3":
                            employees.Add(CreateCommission());
                            break;
                        case "4":
                            employees.Add(CreateSalariedCommission());
                            break;
                        case "5":
                            ShowPayroll(employees);
                            break;
                        case "0":
                            exit = true;
                            break;
                        default:
                            Console.WriteLine("Opción no válida.");
                            break;
                    }

                }
            }


            static Empleados_asalariados CreateSalaried()
            {
                Console.Write("Nombre: ");
                string n = Console.ReadLine()!;
                Console.Write("Salario semanal: ");
                decimal s = decimal.Parse(Console.ReadLine()!);
                return new Empleados_asalariados(n, s);
            }

            static Empleados_Horas CreateHourly()
            {
                Console.Write("Nombre: ");
                string n = Console.ReadLine()!;
                Console.Write("Tarifa por hora: ");
                decimal r = decimal.Parse(Console.ReadLine()!);
                Console.Write("Horas trabajadas: ");
                decimal h = decimal.Parse(Console.ReadLine()!);
                return new Empleados_Horas(n, r, h);
            }

            static Empleados_Cominsion CreateCommission()
            {
                Console.Write("Nombre: ");
                string n = Console.ReadLine()!;
                Console.Write("Ventas: ");
                decimal v = decimal.Parse(Console.ReadLine()!);
                Console.Write("Tasa comisión (ej: 0.1 = 10%): ");
                decimal c = decimal.Parse(Console.ReadLine()!);
                return new Empleados_Cominsion(n, v, c);
            }

            static Empleados_Asa_Comision CreateSalariedCommission()
            {
                Console.Write("Nombre: ");
                string n = Console.ReadLine()!;
                Console.Write("Salario base: ");
                decimal b = decimal.Parse(Console.ReadLine()!);
                Console.Write("Ventas: ");
                decimal v = decimal.Parse(Console.ReadLine()!);
                Console.Write("Tasa comisión (ej: 0.05 = 5%): ");
                decimal c = decimal.Parse(Console.ReadLine()!);
                return new Empleados_Asa_Comision(n, b, v, c);
            }

            static void ShowPayroll(List<Empleado> employees)
            {
                Console.WriteLine("\n--- NÓMINA ---");
                if (employees.Count == 0) { Console.WriteLine("No hay empleados registrados."); return; }
                foreach (var e in employees)
                {
                    Console.WriteLine($"{e.Name,-15} -> Pago: {e.CalculatePay():C}");
                }
            }
        }


    }
}

