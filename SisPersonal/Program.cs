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

foreach (var e in empleados)
{
    e
}
