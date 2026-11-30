using System;
namespace HotelManagement
{
    class Room
    {
        public int RoomNumber { get; set; }
        public string RoomType { get; set; }
        public decimal Price { get; set; }
        public bool IsBooked { get; set; }

        public Room(int roomNumber, string roomType, decimal price)
        {
            RoomNumber = roomNumber;
            RoomType = roomType;
            Price = price;
            IsBooked = false;
        }
    }
}
