using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assigment_5
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region Theoritcal Questions
            //Answer 1: An interface in C# is a contract that defines a set of methods, properties, events, or indexers without providing any implementation. It specifies what a class must do, but not how it does it. We use interfaces instead of depending on concrete classes directly for several reasons: 
            //1. Abstraction: Interfaces allow us to abstract away the implementation details and focus on the behavior of the objects. This promotes a cleaner and more modular design.
            //2. Polymorphism: Interfaces enable polymorphism, allowing us to treat different classes that implement the same interface as the same type. This makes our code more flexible and extensible.
            //3. Multiple Inheritance: C# does not support multiple inheritance of classes, but a class can implement multiple interfaces. This allows us to achieve a form of multiple inheritance and enables us to create more complex and versatile designs.
            //Answer 2:a: the two interfaces have the same method name , so both of them will the use the same implementation of the method in the class
            //b:
            //        void IEnglishSpeaker.Greet()
            //        {
            //            Console.WriteLine("Hello");
            //        }

            //        void IArabicSpeaker.Greet()
            //{
            //            Console.WriteLine("Ahlan");
            //        }
            //c: No, Because the methods are implemented explicitly. 
            //Translator t = new Translator();

            //((IEnglishSpeaker)t).Greet();
            //((IArabicSpeaker)t).Greet();

            //Answer 3: Shallow Copy: Copies the object but not the referenced objects.
            //Deep Copy: Copies the object and all the objects it references.
            // when to use each: Shallow copy is used when the object being copied does not contain any reference types or when the referenced objects are immutable.
            // Deep copy is used when the object being copied contains reference types.
            // risk of shallow copy: If the object has reference type fields, both copies share the same object. Changing one  them would of affects the other.

            //Answer 4: the output:  Dev - Testing  ,  QA - Testing
            //explaination: Title changed only for e2 , Department name changed for both because of shallow copy.


            #endregion
            #region Practical Questions

            Cinema cinema = new Cinema();
            cinema.OpenCinema();

            StandardTicket t1 = new StandardTicket("Inception", 80, "A5");
            VIPTicket t2 = new VIPTicket("Avengers", 200, true);
            IMAXTicket t3 = new IMAXTicket("Dune", 100, true);

            t1.Book();
            t2.Book();
            t3.Book();

            cinema.AddTicket(t1);
            cinema.AddTicket(t2);
            cinema.AddTicket(t3);

            cinema.PrintAllTickets();

            Console.WriteLine("\n--- Clone Test ---");

            VIPTicket clone = (VIPTicket)t2.Clone();
            clone.MovieName = "Interstellar";

            Console.Write("Original : ");
            t2.Print();

            Console.Write("Clone    : ");
            clone.Print();

            Console.WriteLine("\n--- After Cancellation ---");

            t1.Cancel();
            t1.Print();

            BookingHelper.PrintAll(new IPrintable[] { t1, t2, t3 });

            cinema.CloseCinema();


            #endregion


        }
    }
}

