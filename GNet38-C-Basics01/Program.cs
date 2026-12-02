using System.Drawing;
using System.Dynamic;

namespace GNet38_C_Basics01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1
            // Create a Book class with a Title (string) and Pages (int). Create a Book object and store it in a variable of type object.Print it.
            //Books b1 = new Books();
            //b1.Title = "The Great Gatsby";
            //b1.Pages = 180;
            //object book = b1;
            //Console.WriteLine();
            #endregion

            #region Q2
            //Using the Book class above, print the result of calling ToString(), Equals() (compare book with itself), GetHashCode(), and GetType() on book.
            Books B1 = new Books();

            B1.Title = "The Great Gatsby";
            B1.Pages = 180;

            Console.WriteLine(B1.ToString());
            Console.WriteLine(B1.Equals(B1));
            Console.WriteLine(B1.GetHashCode());
            Console.WriteLine(B1.GetType());
            #endregion
        }
}
}
