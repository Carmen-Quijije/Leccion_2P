// See https://aka.ms/new-console-template for more information

using Leccion_CarmenQuijije.Context;
using Leccion_CarmenQuijije.Models;
using Microsoft.EntityFrameworkCore.Storage.Internal;
using System.ComponentModel.Design;
using static System.Runtime.InteropServices.JavaScript.JSType;

var DB= new Context_Leccion();
while (true)
{
    Menu(); 
}

static void Menu()
{
    Console.Clear();
    Console.WriteLine("Seleccione una opción:");
    Console.WriteLine("1. Agregar Empleado");
    Console.WriteLine("2. Listar Empleados");
    Console.WriteLine("3. Actualizar Empleado");
    Console.WriteLine("4. Eliminar Empleado");
    Console.WriteLine("5. Salir");
    Console.Write("Opción: ");
    string opcion = Console.ReadLine();

    switch (opcion)
    {
        case "1":
            AgregarEmpleado();
            break;
        case "2":
            ConsultarEmpleado();
            break;           
        case "3":
            ActualizarEmpleado();
            break;
        case "4":
            EliminarEmpleado();
            break;
        case "5":
            Environment.Exit(0);
            break;
        default:
            Console.WriteLine("Opción no válida. Presione Enter para continuar...");
            Console.ReadLine();
            Menu();
            break;
    }
}

static void ConsultarEmpleado()
{
    Console.Clear();
    Console.WriteLine("CONSULTAR EMPLEADO");
    var DB = new Context_Leccion();
    Console.Write("Ingrese la cédula del Empleado a Consultar: ");
    string cedula = Console.ReadLine();
    var empleado = new Context_Leccion();
    
    var Empleado = DB.Empleados.FirstOrDefault(e => e.cedula == cedula);
    if (Empleado != null)
    {
        Empleado.Imprimir();
        Console.ReadLine();
    }
    else
    {
        Console.WriteLine("Empleado no encontrado.");
        
    }
}

static void EliminarEmpleado()
{
    Console.Clear();
    Console.WriteLine("ELIMINAR EMPLEADO");
    var DB = new Context_Leccion();
    Console.Write("Ingrese la cédula del Empleado a Eliminar: ");
    string cedula = Console.ReadLine();
    var empleado = new Context_Leccion();

    var Empleado = DB.Empleados.FirstOrDefault(e => e.cedula == cedula);
    if (Empleado != null)
    {
        DB.Empleados.Remove(Empleado);
        DB.SaveChanges();
        Console.WriteLine("Empleado eliminado exitosamente. Presione Enter para continuar...");
    }
    else
    {
        Console.WriteLine("Empleado no encontrado.");
    }
    Console.ReadLine();
}

static void ActualizarEmpleado()
{
    Console.Clear();
    Console.WriteLine("ACTUALIZAR EMPLEADO");
    
    Console.Write("Ingrese la cédula del Empleado a Actualizar: ");
    string cedula = Console.ReadLine();
    var DB = new Context_Leccion();
    var Empleado = DB.Empleados.FirstOrDefault(e => e.cedula == cedula);
    if (Empleado != null)
    {
        Console.WriteLine("---------------------------------------");
        Console.WriteLine("INFORMACIÓN ACTUAL");
        Empleado.Imprimir();
        Console.WriteLine("---------------------------------------");
        Console.WriteLine("---------------------------------------");
        Console.WriteLine("INGRESE LA NUEVA INFORMACIÓN");
        Console.Write("Ingrese Nuevo Nombre: ");
        Empleado.nombre = Console.ReadLine();
        Console.Write("Ingrese Nuevo Apellido: ");    
        Empleado.apellido = Console.ReadLine();
        Console.Write("Ingrese Nuevo Cargo: ");
        Empleado.cargo = Console.ReadLine();
        Console.Write("Ingrese Nuevo Salario: ");
        Empleado.salario = Convert.ToDecimal(Console.ReadLine());            
        DB.SaveChanges();
        Console.WriteLine("Empleado actualizado exitosamente. Presione Enter para continuar...");
    }
    else
    {
        Console.WriteLine("Empleado no encontrado.");
    }
    Console.ReadLine();
}

static void AgregarEmpleado()
{
    Console.Clear();
    Console.WriteLine("INGRESAR EMPLEADO");
    Console.Write("Ingrese Cédula: ");
    string cedula = Console.ReadLine();
    Console.Write("Ingrese Nombre: ");
    string nombre = Console.ReadLine();
    Console.Write("Ingrese Apellido: ");    
    string apellido = Console.ReadLine();
    Console.Write("Ingrese Cargo: ");
    string cargo = Console.ReadLine();
    Console.Write("Ingrese Salario: ");
    decimal salario = Convert.ToDecimal(Console.ReadLine());
    Console.Write("Ingrese Fecha de Ingreso a la Empresa (yyyy-MM-dd): ");
    DateTime fecha_ingreso = Convert.ToDateTime(Console.ReadLine());
    Console.Write("Ingrese Antiguedad (en años): ");
    int antiguedad = Convert.ToInt32(Console.ReadLine());
    using (var context = new Context_Leccion())
    {
        var empleado = new Empleado (cedula, nombre, apellido, cargo, salario, fecha_ingreso, antiguedad);
        context.Empleados.Add(empleado);
        context.SaveChanges();
        Console.WriteLine("Empleado agregado exitosamente. Presione Enter para continuar...");
    }
    Console.ReadLine();
}