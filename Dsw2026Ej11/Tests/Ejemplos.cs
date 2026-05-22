using Dsw2026Ej11.Domain;
using Dsw2026Ej11.Collections;
using System;
using System.Globalization;
namespace Dsw2026Ej11.Tests;


internal class Ejemplos
{
    //Agregar 3 alumnos a la lista
    //Listar por consola los alumnos
    //Buscar por nombre un alumno que exista y mostrar por consola
    //Buscar por nombre un alumno que no exista y mostrar por consola el texto "No existe"
    //Eliminar un alumno y listar por consola los alumnos
    //Eliminar el primer elemento de la lista y listar por consola los alumnos
    public static void EjemploList()
    {
        Console.WriteLine("EJEMPLO CASO LIST");
        
        CasoList gestorLista = new CasoList();

        Alumno alumno1 = new Alumno(100,"Ana",8.5);
        Alumno alumno2 = new Alumno(101, "Juan", 6.0);
        Alumno alumno3 = new Alumno(102,"Sofia", 9.1);

        gestorLista.AgregarAlumno(alumno1);
        gestorLista.AgregarAlumno(alumno2);
        gestorLista.AgregarAlumno(alumno3);

        Console.WriteLine("\n se agregaron 3 alumnos");
        
        Console.WriteLine("\nLista actual de alumnos: ");
        foreach(var alumno in gestorLista.ObtenerLista())
        {
            Console.WriteLine($"{alumno}");
        }
        Console.WriteLine("\nBuscando a JUAN ");
        Alumno encontrado = gestorLista.BuscarPorNombre("Juan");
        if (encontrado != null)
        {
            Console.WriteLine($"Encontrado. -> {encontrado}");
        }
        Console.WriteLine("\nBuscando a PEDRO");
        Alumno noEncontrado = gestorLista.BuscarPorNombre("Pedro");
        if(noEncontrado == null)
        {
            Console.WriteLine("\tNo existe");
        }
        Console.WriteLine("\nEliminando a ANA");
        gestorLista.EliminarAlumno(alumno1);
        Console.WriteLine("Lista actualizada: ");
        foreach (var alumno in gestorLista.ObtenerLista())
        {
            Console.WriteLine($"{alumno}");
        }
        Console.WriteLine("\nEliminando primer elemento de la lista (posicion 0)");
        gestorLista.EliminarPosicion(0);

        Console.WriteLine("Lista final");
        foreach (var alumno in gestorLista.ObtenerLista())
        {
            Console.WriteLine(($"{alumno}"));
        }
    }

    //Agregar 3 alumnos al diccionario
    //Listar por consola los alumnos
    //Buscar un alumno por clave y mostrar por consola
    //Buscar un alumno por clave, pero que no exista, y mostrar por consola el texto "No existe"
    //Eliminar un alumno por clave y listar por consola los alumnos
    public static void EjemploDictionary()
    {
        Console.WriteLine("EJEMPLO CASO DICTIONARY");

        CasoDictionary gestorDiccionario = new CasoDictionary();
        Console.WriteLine("\nSe agragan 3 alumnos: ");
        Alumno alumno1 = new Alumno(200, "Julio", 6.5);
        Alumno alumno2 = new Alumno(201, "Maria", 8.8);
        Alumno alumno3 = new Alumno(202, "Valentina", 10);

        gestorDiccionario.AgregarAlumno(alumno1);
        gestorDiccionario.AgregarAlumno(alumno2);
        gestorDiccionario.AgregarAlumno(alumno3);

        Console.WriteLine("\nLista actual de alumnos");
        foreach (var elemento in gestorDiccionario.ObtenerDiccionario())
        {
            Console.WriteLine($" Legajo{elemento.Key}: {elemento.Value}");
        }
       
        Console.WriteLine("\nBsucando alumno legajo 202");
        Alumno encontrado = gestorDiccionario.BuscarPorClave(202);
        if( encontrado != null )
        {
            Console.WriteLine($"Alumno encontrado");
        }

        Console.WriteLine("\n Buscando alumno legajo 204");
        Alumno noEncontrado = gestorDiccionario.BuscarPorClave(204);
        if( noEncontrado != null )
        {
            Console.WriteLine("Alumno no existente");
        }

        Console.WriteLine("Eliminar alumno con legajo 201");
        gestorDiccionario.EliminarAlumnoClave(201);
        
        Console.WriteLine("\nDiccionario final: ");
        foreach (var elemento in gestorDiccionario.ObtenerDiccionario())
        {
            Console.WriteLine($" Legajo{elemento.Key}: {elemento.Value}");
        }
    }

    //Realizar una llamada a cada método definido en CasoLinq y mostar por consola según corresponda
    public static void EjemploLinq()
    {

    }
}
