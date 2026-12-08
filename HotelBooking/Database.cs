using System;
using System.Collections.Generic;
using System.IO;

namespace HotelBooking
{

    public static class Database
    {
        public const int BreakfastPrice = 100;
        public const int WifiPrice = 50;

        public static string DataDir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "HotelBooking");
        public static string IdPhotoDir = Path.Combine(DataDir, "IdPhotos");
        public static string FilePath = Path.Combine(DataDir, "bookings.txt");

        public static List<Room> Rooms = new List<Room>
        {
            new Room { Number="101", Type="Single", Price=500,  Capacity=1, Floor=1, ImageFile="single.jpg", Description="Cozy single room with a quiet street view.", Features="1 Single Bed | AC | TV | Private Bath" },
            new Room { Number="102", Type="Single", Price=500,  Capacity=1, Floor=1, ImageFile="single.jpg", Description="Bright single room ideal for business stays.", Features="1 Single Bed | AC | Work Desk | Bath" },
            new Room { Number="103", Type="Single", Price=500,  Capacity=1, Floor=1, ImageFile="single.jpg", Description="Quiet single room at the end of the floor.", Features="1 Single Bed | AC | TV | Private Bath" },
            new Room { Number="201", Type="Double", Price=800,  Capacity=2, Floor=2, ImageFile="double.jpg", Description="Spacious double room with a city view.", Features="1 Double Bed | AC | TV | Mini Fridge" },
            new Room { Number="202", Type="Double", Price=800,  Capacity=2, Floor=2, ImageFile="double.jpg", Description="Comfortable double room with sitting corner.", Features="1 Double Bed | AC | Sitting Corner" },
            new Room { Number="203", Type="Double", Price=800,  Capacity=2, Floor=2, ImageFile="double.jpg", Description="Double room featuring a private balcony.", Features="1 Double Bed | Balcony | AC | TV" },
            new Room { Number="301", Type="Suite",  Price=1500, Capacity=4, Floor=3, ImageFile="suite.jpg",  Description="Luxury suite with living room & panoramic view.", Features="King Bed | Living Room | Jacuzzi | Bar" },
            new Room { Number="302", Type="Suite",  Price=1500, Capacity=4, Floor=3, ImageFile="suite.jpg",  Description="Family suite with two bedrooms & dining area.", Features="2 Bedrooms | Dining Area | Smart TV" }
        };

        public static int CalculateTotal(int roomPrice, int nights, bool breakfast, bool wifi)
        {
            int perNight = roomPrice + (breakfast ? BreakfastPrice : 0) + (wifi ? WifiPrice : 0);
            return perNight * nights;
        }

        public static bool Overlaps(DateTime newIn, DateTime newOut, DateTime oldIn, DateTime oldOut)
        {
            return newIn < oldOut && newOut > oldIn;
        }

        public static List<Booking> LoadBookingsFrom(string path)
        {
            Directory.CreateDirectory(IdPhotoDir);
            List<Booking> list = new List<Booking>();
            if (!File.Exists(path)) return list;

            FileStream fs = new FileStream(path, FileMode.Open, FileAccess.Read);
            StreamReader sr = new StreamReader(fs);
            string line = sr.ReadLine();
            while (line != null)
            {
                string[] p = line.Split('|');
                if (p.Length >= 13)
                {
                    list.Add(new Booking
                    {
                        Code = p[0], GuestName = p[1], Phone = p[2], Gender = p[3],
                        RoomNumber = p[4], RoomType = p[5],
                        CheckIn = DateTime.Parse(p[6]), CheckOut = DateTime.Parse(p[7]),
                        Nights = int.Parse(p[8]), Extras = p[9],
                        Total = int.Parse(p[10]), Status = p[11], IdPhotoFile = p[12]
                    });
                }
                line = sr.ReadLine();
            }
            sr.Close();
            fs.Close();
            return list;
        }

        public static void SaveBookingsTo(string path, List<Booking> list)
        {
            Directory.CreateDirectory(IdPhotoDir);
            FileStream fs = new FileStream(path, FileMode.Create, FileAccess.Write);
            StreamWriter sw = new StreamWriter(fs);
            foreach (Booking b in list)
            {
                sw.WriteLine(b.Code + "|" + b.GuestName + "|" + b.Phone + "|" + b.Gender + "|" +
                    b.RoomNumber + "|" + b.RoomType + "|" + b.CheckIn.ToString("yyyy-MM-dd") + "|" +
                    b.CheckOut.ToString("yyyy-MM-dd") + "|" + b.Nights + "|" + b.Extras + "|" +
                    b.Total + "|" + b.Status + "|" + b.IdPhotoFile);
            }
            sw.Close();
            fs.Close();
        }

        public static List<Booking> LoadBookings() => LoadBookingsFrom(FilePath);
        public static void SaveBookings(List<Booking> list) => SaveBookingsTo(FilePath, list);

        public static bool IsRoomFree(string roomNo, DateTime checkIn, DateTime checkOut, List<Booking> all)
        {
            foreach (Booking b in all)
            {
                if (b.Status == "Active" && b.RoomNumber == roomNo && Overlaps(checkIn, checkOut, b.CheckIn, b.CheckOut))
                    return false;
            }
            return true;
        }
    }
}
