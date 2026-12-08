using System;

namespace HotelBooking
{

    public class Room
    {
        public string Number;
        public string Type;
        public int Price;
        public int Capacity;
        public int Floor;
        public string Description;
        public string Features;
        public string ImageFile;

        public override string ToString()
        {
            return "Room " + Number + " (" + Type + ") - " + Price + " EGP/night";
        }
    }

    public class Booking
    {
        public string Code;
        public string GuestName;
        public string Phone;
        public string Gender;
        public string RoomNumber;
        public string RoomType;
        public DateTime CheckIn;
        public DateTime CheckOut;
        public int Nights;
        public string Extras;
        public int Total;
        public string Status;
        public string IdPhotoFile;

        public string ToDisplayText()
        {
            return Code + " | Room " + RoomNumber + " (" + RoomType + ") | " + GuestName +
                   " | " + CheckIn.ToString("yyyy-MM-dd") + " -> " + CheckOut.ToString("yyyy-MM-dd") +
                   " (" + Nights + "n) | " + Total + " EGP | " + Status;
        }
    }
}
