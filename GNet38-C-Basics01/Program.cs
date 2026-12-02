namespace GNet38_C_Basics01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1
            // Create a Book class with a Title (string) and Pages (int). Create a Book object and store it in a variable of type object.Print it.
            Books b1 = new Books();
            b1.Title = "The Great Gatsby";
            b1.Pages = 180;
            object book = b1;
            Console.WriteLine();
            #endregion
        }
    }
}
