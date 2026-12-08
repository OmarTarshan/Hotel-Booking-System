using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace HotelBooking
{

    public static class SupabaseHelper
    {

        public static string SupabaseUrl = "https://gevzvgrksqodurvcrlsh.supabase.co";
        public static string SupabaseKey = "sb_publishable_SjBSMB_QBtm9_TFjhWn_gw_wJi3_wQQ";

        private static readonly HttpClient client = new HttpClient();

        public static bool IsConfigured()
        {
            return !string.IsNullOrWhiteSpace(SupabaseUrl) &&
                   !string.IsNullOrWhiteSpace(SupabaseKey) &&
                   !SupabaseKey.Contains("YOUR_SUPABASE_KEY");
        }

        private static HttpRequestMessage BuildRequest(HttpMethod method, string endpoint, string json = null)
        {
            HttpRequestMessage req = new HttpRequestMessage(method, SupabaseUrl.TrimEnd('/') + endpoint);
            req.Headers.Add("apikey", SupabaseKey);

            if (SupabaseKey.StartsWith("eyJ"))
                req.Headers.Add("Authorization", "Bearer " + SupabaseKey);

            if (json != null)
            {
                req.Headers.Add("Prefer", "return=minimal");
                req.Content = new StringContent(json, Encoding.UTF8, "application/json");
            }
            return req;
        }

        public static async Task<List<Booking>> LoadBookingsAsync()
        {
            List<Booking> list = new List<Booking>();
            using (HttpRequestMessage req = BuildRequest(HttpMethod.Get, "/rest/v1/bookings?select=*&order=id.desc"))
            using (HttpResponseMessage res = await client.SendAsync(req))
            {
                res.EnsureSuccessStatusCode();
                string json = await res.Content.ReadAsStringAsync();
                using (JsonDocument doc = JsonDocument.Parse(json))
                {
                    foreach (JsonElement el in doc.RootElement.EnumerateArray())
                    {
                        list.Add(new Booking
                        {
                            Code = el.GetProperty("booking_id").GetString() ?? "",
                            GuestName = el.GetProperty("guest_name").GetString() ?? "",
                            Phone = el.GetProperty("phone").GetString() ?? "",
                            Gender = el.GetProperty("gender").GetString() ?? "",
                            RoomNumber = el.GetProperty("room_no").GetString() ?? "",
                            RoomType = el.GetProperty("room_type").GetString() ?? "",
                            CheckIn = DateTime.Parse(el.GetProperty("check_in").GetString()),
                            CheckOut = DateTime.Parse(el.GetProperty("check_out").GetString()),
                            Nights = el.GetProperty("nights").GetInt32(),
                            Extras = el.GetProperty("extras").GetString() ?? "No extras",
                            Total = el.GetProperty("total_cost").GetInt32(),
                            Status = el.GetProperty("status").GetString() ?? "Active",
                            IdPhotoFile = el.GetProperty("image_file").GetString() ?? ""
                        });
                    }
                }
            }
            return list;
        }

        public static async Task InsertBookingAsync(Booking b)
        {
            var data = new
            {
                booking_id = b.Code,
                guest_name = b.GuestName,
                phone = b.Phone,
                gender = b.Gender,
                room_no = b.RoomNumber,
                room_type = b.RoomType,
                check_in = b.CheckIn.ToString("yyyy-MM-dd"),
                check_out = b.CheckOut.ToString("yyyy-MM-dd"),
                nights = b.Nights,
                extras = b.Extras,
                total_cost = b.Total,
                status = b.Status,
                image_file = b.IdPhotoFile
            };
            using (HttpRequestMessage req = BuildRequest(HttpMethod.Post, "/rest/v1/bookings", JsonSerializer.Serialize(data)))
            using (HttpResponseMessage res = await client.SendAsync(req))
                res.EnsureSuccessStatusCode();
        }

        public static async Task CancelBookingAsync(string code)
        {
            string url = "/rest/v1/bookings?booking_id=eq." + Uri.EscapeDataString(code);
            using (HttpRequestMessage req = BuildRequest(new HttpMethod("PATCH"), url, "{\"status\":\"Cancelled\"}"))
            using (HttpResponseMessage res = await client.SendAsync(req))
                res.EnsureSuccessStatusCode();
        }
    }
}
