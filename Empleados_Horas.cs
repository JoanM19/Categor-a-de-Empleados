

namespace Categoría_de_Empleados
{
    public sealed class Empleados_Horas : Empleado
    {
        public decimal HourlyRate { get; set; }
        public decimal HoursWorked { get; set; }
        public Empleados_Horas(string name, decimal rate, decimal hours) : base(name)
        {
            HourlyRate = rate; HoursWorked = hours;
        }
        public override decimal CalculatePay()
        {
            if (HoursWorked <= 40) return HoursWorked * HourlyRate;
            return 40 * HourlyRate + (HoursWorked - 40) * HourlyRate * 1.5m;
        }
    }
}
