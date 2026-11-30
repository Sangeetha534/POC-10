using System;
using System.Collections.Generic;
using System.Linq;

namespace HotelManagement
{
    class HotelManager
    {
        private List<Room> rooms = new List<Room>();

        public void AddRoom(Room room)
        {
            if (rooms.Any(r => r.RoomNumber == room.RoomNumber))
            {
                Console.WriteLine("Room number already exists.");
                return;
            }

            rooms.Add(room);
            Console.WriteLine("Room added successfully!");
        }

        public void ShowRooms()
        {
            if (rooms.Count == 0)
            {
                Console.WriteLine("No rooms found.");
                return;
            }

            foreach (Room r in rooms)
            {
                Console.WriteLine("Room Number: " + r.RoomNumber);
                Console.WriteLine("Room Type: " + r.RoomType);
                Console.WriteLine("Price: " + r.Price);
                Console.WriteLine("Booked: " + r.IsBooked);
                Console.WriteLine("-------------------");
            }
        }

        public void BookRoom(int roomNumber)
        {
            Room room = rooms.FirstOrDefault(r => r.RoomNumber == roomNumber);

            if (room == null)
            {
                Console.WriteLine("Room not found.");
            }
            else if (room.IsBooked)
            {
                Console.WriteLine("Room is already booked.");
            }
            else
            {
                room.IsBooked = true;
                Console.WriteLine("Room booked successfully!");
            }
        }

        public void CancelBooking(int roomNumber)
        {
            Room room = rooms.FirstOrDefault(r => r.RoomNumber == roomNumber);

            if (room == null)
            {
                Console.WriteLine("Room not found.");
            }
            else if (!room.IsBooked)
            {
                Console.WriteLine("Room is not booked.");
            }
            else
            {
                room.IsBooked = false;
                Console.WriteLine("Booking cancelled successfully!");
            }
        }

        public void SearchRoom(int roomNumber)
        {
            Room room = rooms.FirstOrDefault(r => r.RoomNumber == roomNumber);

            if (room == null)
            {
                Console.WriteLine("Room not found.");
            }
            else
            {
                Console.WriteLine("Room Number: " + room.RoomNumber);
                Console.WriteLine("Room Type: " + room.RoomType);
                Console.WriteLine("Price: " + room.Price);
                Console.WriteLine("Booked: " + room.IsBooked);
            }
        }

        public void ShowAvailableRooms()
        {
            var availableRooms = rooms.Where(r => !r.IsBooked);

            foreach (Room r in availableRooms)
            {
                Console.WriteLine(r.RoomNumber + " - " + r.RoomType + " - " + r.Price);
            }
        }
    }
}
