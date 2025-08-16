

namespace Categoría_de_Empleados
{
    public sealed class Empleados_Asa_Comision : Empleado
    {
        public decimal BaseSalary { get; set; }
        public decimal Sales { get; set; }
        public decimal CommissionRate { get; set; }
        public Empleados_Asa_Comision(string name, decimal baseSalary, decimal sales, decimal rate) : base(name)
        {
            BaseSalary = baseSalary; Sales = sales; CommissionRate = rate;
        }
        public override decimal CalculatePay()
        {
            decimal bonus = BaseSalary * 0.10m; // 10% bono
            return BaseSalary + bonus + Sales * CommissionRate;
        }
    }
}
