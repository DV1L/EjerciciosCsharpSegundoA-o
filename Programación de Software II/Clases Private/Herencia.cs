class Base
{
    //Declaración de atributos y métodos de la clase "Base"
};

//Relación de herencia pública entre las clases "Base" y "Derivada"

class Derivada : Base
{
    //Declaración de atributos y métodos de la clase "Derivada"
};

public Derivada() : Base (parámetros propios de la clase Base)

{
//Cuerpo del constructor de la clase "Derivada"
}


EJEMPLO 1

//Clase base
public class Animal
{
    public void Comer()
    {
        Console.WriteLine("El animal come.")
    }
}

//Clase derivada
public class Perro: Animal
{
    public void Ladrar()
    {
        Console.WriteLine("El perro ladra.")
    }
}

//Uso de la herencia
class program
{
    static void Main()
    {
        Perro miPerro = new Perro();
        miPerro.Comer(); //Accede al método de la clase base
        miPerro.Ladrar(); //Accede al método de la clase derivada
    }
}

EJEMPLO 2

//Clase base
public class Vehículo
{
    public string Marca {get; set; }
    public int Año {get; set; }

    public void Arrancar()
    {
        Console.WriteLine("El vehículo arranca.")
    }
}

//Clase derivada
public class Coche : Vehículo
{
    public int NúmeroPuertas {get; set; }

    public void Acelerar()
    {
        Console.WriteLine("El coche acelera.")
    }
}

//Uso de la herencia
class program
{
    static void Main()
    {
        Coche miCoche = newCoche();
        miCoche.Marca = "Toyota";
        miCoche.Año = 2022;
        miCoche.NúmeroPuertas = 4;

        miCoche.Arrancar(); // Accede al método de la clase base
        miCoche.Acelerar(); // Accede al método de la clase derivada
        Console.WriteLine($"Marca: {miCoche.Marca}, Año: {miCoche.Año}, Puertas: {miCoche.NúmeroPuertas}")
    }
}


EJEMPLO 3
using System;

//Clase base
public class Persona
{
    public string Nombre {get; set; }
    public int Edad {get; set; }

    public Persona (string nombre, int edad)
    {
        Nombre = nombre;
        Edad = edad;
    }

    public void Presentarse()
    {
        Console.WriteLine($"Hola, soy {Nombre} y tengo {Edad} años.");
    }
}

//Clase derivada
public class Empleado : Persona
{
    public string Puesto {get; set; }
    
    public Empleado (string nombre, int edad, string puesto) : base (nombre,edad)
    {
        Puesto = puesto;
    }

    public void Trabajar()
    {
        Console.WriteLine($"(Nombre) está trabajando como {Puesto}.");
    }
}

//Uso de herencia
class program
{
    static void Main()
    {
        Persona persona = new Persona("Juan", 25);
        Empleado empleado = new Empleado("María", 30, "Secretaria");

        persona.Presentarse();
        empleado.Presentarse();
        empleado.Trabajar();
    }
}