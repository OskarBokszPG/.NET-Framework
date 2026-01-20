using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace klasy01
{
    internal class RotatingMachine
    {
        //fileds - pola danych
        private double _Pn; //reprezentje moc znamionową
        private double _rpmp;//prędkość brotowa
        //properties- właściwości
        public double Pn
        {
            get { return _Pn; } //metoda dostępowa get
            set //metoda dostępowa set
            {
                if (value > 0)
                    _Pn = value;
                else
                    throw new ArgumentException("moc musi byc wieksza od zera");
            }
        }
        public double rpm //wlasciwosc reprezentujaca predkosc obrotowa
        {
            get { return _rpmp; }
            set
            { _rpmp = value; }
        }
        public double Mass { get; set; }//Właściwość automatyczna reprezentujaca mase
        //Constructors - konstruktory
        public RotatingMachine() //konstruktor domyślny
        {
            _Pn = 1000;
            _rpm = 1500;
            Console.WriteLine("Uruchomił się konstruktor domyślny"); //ta funkcja pozwala wyzwalac komunikat dla użytkownika

            //-- Konstruktor parametryczny 01 (bo może być ich więcej)
            public RotatingMachine(double pn, double rpm, double mass) //dajemy konsruktorowi dwie zmienne pn i rpm 
        {

            _Pn = pn;//muszą być podłogi zeby nie bylo tożsamości ewnetualnie komenda this.pn
            _rpm = rpm;
            Mass = 100;
            Console.WriteLine("Uruchomił się konstruktor parametryczny 01"); //ta funkcja pozwala wyzwalac komunikat dla użytkownika
        }
        public RotatingMachine(double pn, double rpm, double mass) //dajemy konsruktorowi dwie zmienne pn i rpm 

        {

            _Pn = pn;//muszą być podłogi zeby nie bylo tożsamości ewnetualnie komenda this.pn
            _rpm = rpm;
            Mass = mass;
            Console.WriteLine("Uruchomił się konstruktor parametryczny 02"); //ta funkcja pozwala wyzwalac komunikat dla użytkownika
        }
        //Metody klasy, czyli inaczej funckje zawsze powinny cos zwrocic np cos co jest typem duoble 
        public double GetTorqe()//zwraca wartość momentu obrotowego
        {
            double torque = 0;
            torque = _Pn / (Math.PI * _rpmp / 30);
            return torque;
        }
        //Metody statyczne klasy
        public static double DegToRad(double deg)
        {
            return Math.PI * deg / 180;
        }
        public static double RadToDeg(double rad)
        { 
        return 180 * rad /Math.PI;
        }

    }
}