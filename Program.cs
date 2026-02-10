namespace Task2
{
    internal class Program
    {
        static void Main(string[] args)
        {

            //problem 1
            int days = Convert.ToInt32(Console.ReadLine());
            if(days <10 )
                Console.WriteLine("Not Eligible");
            else if (days >= 10 && days <=19)
                Console.WriteLine("Eligible");
            else if (days >=20)
                Console.WriteLine("Excellent Attendance");



            //problem 2
            int choice = Convert.ToInt32(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    Console.WriteLine("Add Item");
                    break;
                case 2:
                    Console.WriteLine("Delete Item");
                    break;
                case 3:
                    Console.WriteLine("Update Item");
                    break;
                case 4:
                    Console.WriteLine("Exit");
                    break;
                default:
                    Console.WriteLine("Invalid Choice");
                    break;
            }

        }
    }
}
