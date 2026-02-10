namespace Bonus_Task
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string vehicle = Console.ReadLine();
            int hours = Convert.ToInt32(Console.ReadLine());
            string Membership = Console.ReadLine();
            double price =0;
            double discount = 0;
            switch (vehicle)
            {
                case "Car":
                    price = 10;
                    break;
                case "Motorcycle":
                    price = 5;
                    break;
                case "Truck":
                    price = 20;
                    break;
            }
            switch (Membership)
            {
                case "No membership":
                    discount = 0;
                    break;
                case "Silver":
                    discount = 0.1;
                    break;
                case "Gold":
                    discount = 0.2;
                    break;
            }
            double TotalCost;
            if (hours <= 2)
                TotalCost = hours*price*(1-discount);
            else
                TotalCost = (2*price +(1.5*price*(hours-2)))*(1-discount);


            Console.WriteLine($"Total parking hours : {hours}");
            Console.WriteLine($"Vehicle type : {vehicle}");
            Console.WriteLine($"Membership type : {Membership}");
            Console.WriteLine($"Final price : {TotalCost}");
        }
    }
}
