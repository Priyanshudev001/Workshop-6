namespace Task2
{
    internal class Program

    {
       
        public delegate double DiscountStrategy(double price);

        
        public static double FestivalDiscount(double price)
        {
            return price - (price * 0.20);  
        }

        public static double SeasonalDiscount(double price)
        {
            return price - (price * 0.10);   
        }

        public static double NoDiscount(double price)
        {
            return price;                    
        }

        public static double CalculateFinalPrice(double originalPrice,
                                         DiscountStrategy strategy)
        {
            return strategy(originalPrice);  
        }

        public static int Add(int x, int y) => x + y;
        public static int Subtract(int x, int y) => x - y;

        static void Main(string[] args)
        {
            double price = 1000;

           
            Console.WriteLine("Festival Discount: " +
                CalculateFinalPrice(price, FestivalDiscount));

            Console.WriteLine("Seasonal Discount: " +
                CalculateFinalPrice(price, SeasonalDiscount));

            Console.WriteLine("No Discount: " +
                CalculateFinalPrice(price, NoDiscount));

            
            Console.WriteLine("Lambda 30% Discount: " +
                CalculateFinalPrice(price, p => p - (p * 0.30)));

       
            Calculate calc = Add;
            Console.WriteLine("Addition: " + calc(10, 5));

            
            calc = Subtract;
            Console.WriteLine("Subtraction: " + calc(10, 3));



        }
    }
}
