using Dsw2026Ej11.Domain;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
namespace Dsw2026Ej11.Collections;

//Crear un campo que represente una lista de alumnos (List<>)
//Incluir un método para agregar alumnos a la lista
//Incluir un método para retornar la lista
//Incluir un método para buscar un alumno por nombre
//Incluir un método para eliminar un alumno (debe recibir un alumno)
//Incluir un método para eliminar un alumno en una determinada posición de la lista
public class CasoList
{
    private List<Alumno> listaAlumnos;
    public CasoList() 
    {
        listaAlumnos = new List<Alumno>(); 
    }
    public void AgregarAlumno(Alumno nuevoalumno)
    {
        listaAlumnos.Add(nuevoalumno);
    }
    public Alumno BuscarPorNombre(string alumnoNombre)
    {
        return listaAlumnos.Find(a => a.Nombre == alumnoNombre);
    }
    public List<Alumno> ObtenerLista()
    {
        return listaAlumnos;
    }
    public bool EliminarAlumno (Alumno eliminarAlumno)
    {
        return listaAlumnos.Remove(eliminarAlumno);
    }
    public void EliminarPosicion(int posicion)
    {
        if (posicion == 0 && posicion < listaAlumnos.Count) 
        {
            listaAlumnos.RemoveAt(posicion);        
        }

    }
}
