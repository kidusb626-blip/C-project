using System;

namespace method_override
{
    class Base_class
    {
        public virtual void showoverride()
        {
            Console.WriteLine("this is base class");
        }
    }

    class Derived_class : Base_class
    {
        public override void showoverride()
        {
            Console.WriteLine("this is derived class");
        }
    }

    class mainmethod
    {
        static void Main(string[] args)
        {
            Base_class b = new Base_class();
            b.showoverride();

            //Base_class d
            b = new Derived_class();
            b.showoverride();

            Console.ReadKey();
        }
    }
}