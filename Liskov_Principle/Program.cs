using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Liskov_Principle
{
    public abstract class Father
    {
        public abstract void Prof();
    }
    class Child:Father
    {
        public override void Prof()
        {
            Console.WriteLine("Doctor");
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            //Father father = new Child();
            //father.Prof();
            Child child = new Child();
            child.Prof();
            Console.ReadLine();
        }
    }
}
