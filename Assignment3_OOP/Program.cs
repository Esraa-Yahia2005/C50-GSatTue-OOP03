using System.Numerics;
using System.Text;
using System.Xml.Linq;

namespace Assignment3_OOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part 01
            // Q1 Overloading, Overriding, and Binding
            //a) What is the difference between Method Overloading and Method Overriding?
            //Overloading: Same method name but different parameters in the same class.
            //Overriding: A child class changes the implementation of a method inherited from the parent class using override.


            //b) What is the difference between Static Binding and Dynamic Binding?
            //Static Binding: Method call is decided at compile time.
            //Dynamic Binding: Method call is decided at runtime.


            //Q2 Sealed Classes and Methods
            //a) What is the purpose of the sealed keyword when applied to a class?
            //It prevents other classes from inheriting from it.



            //b) What is the difference between a sealed class and a sealed method?
            //Sealed Class: Cannot be inherited.
            //Sealed Method: Cannot be overridden in further derived classes.


            //c) Can a sealed method be overridden? Why?
            //No, because the sealed keyword prevents further overriding of the method.
            #endregion
        }
    }
}
