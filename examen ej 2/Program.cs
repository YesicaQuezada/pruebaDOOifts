using System;

namespace examen_ej_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            PersonalClub[] listapersonal = new PersonalClub[3];
            listapersonal[0] = new Jugador("juan", 1500000, 25);
            listapersonal[1] = new Entrenador("pedro", 1000000, 3);
            listapersonal[2] = new Jugador("luis", 800000, -1);

            foreach (PersonalClub item in listapersonal)
            {
                Console.WriteLine("el nombre es: " + item.nombre + " El sueldo es: "+ item.CalcularSueldo());
            }

            IValidabe[] valido = new IValidabe[2];
            valido[0] = new Jugador("juan", 1500000, 25);
            valido[1] = new Jugador("luis", 800000, -1);

            foreach (IValidabe item in valido)
            {
                Console.WriteLine(item.ValidarDatos());
            }

        }
    }
    public abstract class PersonalClub
    {
        public string nombre;
        public double SueldoBase;

        public PersonalClub() { }

        public PersonalClub(string nombre, double sueldoBase)
        {
            this.nombre=nombre;
            this.SueldoBase=sueldoBase;
        }

        public abstract double CalcularSueldo();
    }

    public class Jugador : PersonalClub, IValidabe
    {
        public int PartidosJugados;
        public Jugador() : base() { }
        public Jugador(string nombre, double sueldoBase, int PartidosJugados) : base(nombre, sueldoBase)
        {
            this.PartidosJugados = PartidosJugados;
        }

        public override double CalcularSueldo()
        {
            return SueldoBase + (PartidosJugados * 1000);
        }

        public bool ValidarDatos()
        {
            Console.WriteLine("El jugador "+ this.nombre+ " realizo goles en la temporada: "); 
            return PartidosJugados >= 0;
        }
    }

    public class Entrenador : PersonalClub
    {
        public int TitulosGanados;

        public Entrenador() : base() { }

        public Entrenador(string nombre, double sueldoBase, int TitulosGanados) : base(nombre, sueldoBase)
        {
            this.TitulosGanados = TitulosGanados;
        }
        public override double CalcularSueldo()
        {
             return SueldoBase + (TitulosGanados * 5000); 
        }
    }

    public interface IValidabe
    {
        bool ValidarDatos();
    }

}


