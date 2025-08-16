

namespace Categoría_de_Empleados
{
    public class Empleados_asalariados : Empleado
    {
        public decimal WeeklySalary { get; set; }
        public Empleados_asalariados(string name, decimal salary) : base(name)
            => WeeklySalary = salary;
        public override decimal CalculatePay() => WeeklySalary;
    }
}
