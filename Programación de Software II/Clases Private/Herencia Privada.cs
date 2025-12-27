EJEMPLO 1
using System;

class Animal
{
    private string nombre;

    public Animal(string nombre)

    {
        this.nombre = nombre;
    }

    public void Comer{}
    {
        Console.WriteLine($"{nombre} está comiendo.");
    }
}

class Perro : Animal
{
    public Perro(string nombre) : base(nombre){}

    public void Ladrar()
    {
        Console.WriteLine("¡Guau, guau!");
    }
}

class program
{
    static void Main{string[] args}
    {
        Perro miPerro = new Perro("Max");

        miPerro.Comer(); //Aunque el nombre es privado en la clase Animal, es accesible a través del constructor y del método Comer

        miPerro.Ladrar();
    }
}


EJERCICIO 1
//Crear una clase CuentaBancaria con un campo privado saldo. Implementa métodos públicos para depositar (Depositar) y retirar (Retirar) dinero, así como un método para obtener el saldo actual(ObtenerSaldo).

using System;

class CuentaBancaria
{
    private decimal saldo;

    public CuentaBancaria(decimal saldoInicial)
    {
        saldo = saldoInicial;
    }

    public void Depositar(decimal cantidad)
    {
        saldo += cantidad;
    }

    public void Retirar(decimal cantidad)
    {
        if(cantidad > saldo)
        {
            Console.WriteLine("Fondos insuficientes");
        }

        else
        {
            saldo < cantidad;
        }
    }

    public decimal ObtenerSaldo()
    {
        return saldo;
    }
}

class program
{
    static void Main(string[] args)
    {
        CuentaBancaria cuenta = new CuentaBancaria(1000);
        cuenta.Depositar(500);
        cuenta.Retirar(200);
        Console.WriteLine("Saldo actual: " + cuenta.ObtenerSaldo());
    }
}


EJERCICIO 2: Clase de Empleado
//Crea una clase Empleado con campos privados para nombre, apellido y salario. Implementa métodos públicos para establecer (EstablecerNombre, EstablecerApellido, EstablecerSalario) y obtener (ObtenerNombre, ObtenerApellido, ObtenerSalario) cada uno de estos valores.

EJERCICIO 3: Clase de Libro
//Crea una clase Libro con campos privados para titulo, autor y paginas. Implementa métodos públicos para establecer (EstablecerTitulo, EstablecerAutor, EstablecerPaginas) y obtener (ObtenerTitulo, ObtenerAutor, ObtenerPaginas) cada uno de estos valores.

EJERCICIO 4: Clase de Rectángulo
//Crea una clase Rectangulo con campos privados para largo y ancho. Implementa métodos públicos para establecer (EstablecerLargo, EstablecerAncho) y obtener (ObtenerLargo, ObtenerAncho) los valores de largo y ancho. También, agrega un método CalcularArea que devuelva el área del rectángulo.

EJERCICIO 5: Clase de Círculo
//Crea una clase Circulo con un campo privado para el radio. Implementa métodos públicos para establecer (EstablecerRadio) y obtener (ObtenerRadio) el radio del círculo, así como un método CalcularArea que devuelva el área del círculo (π * radio^2).