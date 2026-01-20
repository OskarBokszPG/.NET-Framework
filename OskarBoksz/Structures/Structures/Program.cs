using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Structures
{
    internal class Program
    {
        private int qqq01;
        public Int32 qqq02;
        static void Main(string[] args)
        {
            MyTime time1;
            time1 = new MyTime();
            MyTime time2;
            time2 = new MyTime(72,23,12);
        }
    }
    public class AnyClass
    {
        private int seconds = 0;
        public AnyClass()
        {

        }
    }

    public struct MyTime
    {
        private int hours;
        private int minutes;
        private int seconds;

        public MyTime(int hh, int mm, int ss)
        {
            this.hours = hh % 24;
            this.minutes = mm % 60;
            this.seconds = ss % 60; 
        }
        public int GetHours()
        {
            return this.hours;
        }
        public int Minutes
        {
            get { return this.minutes; }
        }
    
    }

}
