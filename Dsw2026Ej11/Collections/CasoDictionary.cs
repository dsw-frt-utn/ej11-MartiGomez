using System.Collections.Generic;
using Dsw2026Ej11.Domain;

namespace Dsw2026Ej11.Collections;

//Crear un diccionario donde la clave sea el legajo y el valor el alumno
//Incluir un método para agregar un alumno al diccionario
//Incluir un método para buscar un alumno utilizando la clave
//Incluir un método para retornar el diccionario
//Incluir un método para eliminar un alumno utilizando la clave
public class CasoDictionary
{
    private Dictionary<int, Alumno> diccionarioAlumnos;
    
    public CasoDictionary()
    {
        diccionarioAlumnos = new Dictionary<int, Alumno>();
    }
    public void AgregarAlumno(Alumno nuevoAlumno)
    {
        if(!diccionarioAlumnos.ContainsKey(nuevoAlumno.Id))
        {
            diccionarioAlumnos.Add(nuevoAlumno.Id, nuevoAlumno);
        }
    }
    public Dictionary<int, Alumno> ObtenerDiccionario()
    {
        return diccionarioAlumnos;
    }
    
    public Alumno BuscarPorClave(int legajo)
    {
        if(diccionarioAlumnos.TryGetValue(legajo,out Alumno? alumnoEncontrado))
        {
            return alumnoEncontrado;
        }
        return null;
    }
    public bool EliminarAlumnoClave(int legajo)
    {
        return diccionarioAlumnos.Remove(legajo);
    }





}
