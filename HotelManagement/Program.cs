
using System;

namespace HotelManagement
{
    class Program
    {
        static void Main(string[] args)
        {
            HotelManager manager = new HotelManager();

            while (true)
            {
                Console.WriteLine("\n===== HOTEL MANAGEMENT =====");
                Console.WriteLine("1. Add Room");
                Console.WriteLine("2. Show All Rooms");
                Console.WriteLine("3. Book Room");
                Console.WriteLine("4. Cancel Booking");
                Console.WriteLine("5. Search Room");
                Console.WriteLine("6. Show Available Rooms");
                Console.WriteLine("7. Exit");

                Console.Write("Enter your choice: ");
                int choice = Convert.ToInt32(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        Console.Write("Enter Room Number: ");
                        int number = Convert.ToInt32(Console.ReadLine());

                        Console.Write("Enter Room Type: ");
                        string type = Console.ReadLine() ?? "";

                        Console.Write("Enter Room Price: ");
                        decimal price = Convert.ToDecimal(Console.ReadLine());

                        Room room = new Room(number, type, price);
                        manager.AddRoom(room);
                        break;

                    case 2:
                        manager.ShowRooms();
                        break;

                    case 3:
                        Console.Write("Enter Room Number: ");
                        int bookNumber = Convert.ToInt32(Console.ReadLine());

                        manager.BookRoom(bookNumber);
                        break;

                    case 4:
                        Console.Write("Enter Room Number: ");
                        int cancelNumber = Convert.ToInt32(Console.ReadLine());

                        manager.CancelBooking(cancelNumber);
                        break;

                    case 5:
                        Console.Write("Enter Room Number: ");
                        int searchNumber = Convert.ToInt32(Console.ReadLine());

                        manager.SearchRoom(searchNumber);
                        break;

                    case 6:
                        manager.ShowAvailableRooms();
                        break;

                    case 7:
                        Console.WriteLine("Thank you!");
                        return;

                    default:
                        Console.WriteLine("Invalid choice.");
                        break;
                }
            }
        }
    }
}
