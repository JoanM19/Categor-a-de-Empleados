

namespace Categoría_de_Empleados
{
    public abstract class Empleado
    {
        public string Name { get; set; }
        public Empleado(string name) => Name = name;
        public abstract decimal CalculatePay();

    }
}
