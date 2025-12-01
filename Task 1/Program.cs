
namespace Task1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            Rectangle rect = new Rectangle();

           
            rect.Length = 10.5;
            rect.Breadth = 5.2;

            Console.WriteLine(rect.ShowDetails());

           
            Console.WriteLine("Area: " + rect.GetArea());
        }
    }
}
