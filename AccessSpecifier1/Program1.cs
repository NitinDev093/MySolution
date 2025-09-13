using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AccessSpecifier1
{
    //Public
    public class class1
    {
        /*
         It is applicable to everwhere where we want to use in our solution.
         */
        public void show1()
        {
            Console.WriteLine("This Is Public Method");
        }
    }

    //Private
    public class class2
    {
        /*
         It Is only applicbale to the current class
         */
        private void show2()
        {
            Console.WriteLine("this is private method");
        }
        
    }
    //Protcted
    public class class3
    {
        /*
        1:- It Is applicatble to the current class.
        2:- It is applicable to the derived class.
        3:- It is applicable to outside the namespace but in derived class.
         */
        protected void show3()
        {
            Console.WriteLine("this is protected method");
        }

    }
    //Internal
    public class class4
    {
        /*
         1:-Applicable to the application.Means we can use this metod only 
            in this project or namespace.
         2:-Applicable to the current class.
         3:-Applicable to the derived class.
         */
        internal void show4()
        {
            Console.WriteLine("This is internal method");
        }
    }
    internal class Program1:class3
    {
        static void Main(string[] args)
        {
            Program1 p=new Program1();
            p.show3();
        }
    }
}
