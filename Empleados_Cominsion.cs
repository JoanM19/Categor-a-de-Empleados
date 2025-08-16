

namespace Categoría_de_Empleados
{
    public sealed class Empleados_Cominsion : Empleado
    {
        public decimal Sales { get; set; }
        public decimal CommissionRate { get; set; }
        public Empleados_Cominsion(string name, decimal sales, decimal rate) : base(name)
        {
            Sales = sales; CommissionRate = rate;
        }
        public override decimal CalculatePay() => Sales * CommissionRate;

    }
}
