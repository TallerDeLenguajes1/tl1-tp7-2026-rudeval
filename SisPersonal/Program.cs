using System.Runtime.CompilerServices;
using EspacioEmpresa;

Empleado[] empleados = new Empleado[3];

//cargamos 3 empleados
empleados[0] = new Empleado(
    "Ana",
    "Sanchez",
    new DateTime(1965, 10, 12),
    'C',
    new DateTime(2000, 3, 15),
    650000,
    Cargos.Ingeniero
);

empleados[1] = new Empleado(
    "Juan",
    "Perez",
    new DateTime(1980, 10, 12),
    'C',
    new DateTime(2006, 6, 25),
    500000,
    Cargos.Administrativo
);

empleados[2] = new Empleado(
    "Marta",
    "Gomez",
    new DateTime(1970, 1, 5),
    'S',
    new DateTime(1998, 6, 1),
    700000,
    Cargos.Especialista
);

//salarios total
double montoTotalSalarios = 0;
foreach (Empleado emp in empleados)
{
    montoTotalSalarios += emp.CalcularSalario();
}

Console.WriteLine($"Monto total de los salarios: ${montoTotalSalarios}");

//proximo a jubilarse
Empleado proximo = empleados[0]; //suponemos q el primero es mas proximo.
foreach (Empleado emp in empleados)
{
    if (emp.AniosParaJubilarse() < proximo.AniosParaJubilarse() ) //si encuentro uno menor, lo reemplazo
    {
        proximo = emp;
    }
}

Console.WriteLine("\nEmpleado más próximo a jubilarse:");
Console.WriteLine($"Nombre: {proximo.Nombre}");
Console.WriteLine($"Apellido: {proximo.Apellido}");
Console.WriteLine($"Fecha de nacimiento: {proximo.FechaNacimiento}");
Console.WriteLine($"Estado civil: {proximo.EstadoCivil}");
Console.WriteLine($"Fecha de ingreso: {proximo.FechaIngreso.ToShortDateString()}");
Console.WriteLine($"Sueldo básico: ${proximo.SueldoBasico}");
Console.WriteLine($"Cargo: {proximo.Cargo}");

Console.WriteLine($"Edad: {proximo.EdadEmpleado()} años");
Console.WriteLine($"Antigüedad: {proximo.Antiguedad()} años");
Console.WriteLine($"Años para jubilarse: {proximo.AniosParaJubilarse()}");
Console.WriteLine($"Salario total: ${proximo.CalcularSalario()}");


