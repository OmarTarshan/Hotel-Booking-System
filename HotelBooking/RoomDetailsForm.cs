using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace HotelBooking
{

    public partial class RoomDetailsForm : Form
    {
        public RoomDetailsForm(Room room, DateTime checkIn, DateTime checkOut, bool isFree)
        {
            InitializeComponent();

            this.Text = "Room " + room.Number + " Details";
            lblTitle.Text = "Room " + room.Number + " — " + room.Type;
            lblPrice.Text = room.Price + " EGP / night";
            lblMeta.Text = "Floor " + room.Floor + "   |   Capacity: " + room.Capacity + " guest(s)";
            lblDesc.Text = room.Description;
            lblFeatures.Text = room.Features;

            int nights = (checkOut.Date - checkIn.Date).Days;
            lblStatusBadge.Text = (isFree ? "Available: " : "Booked: ") +
                checkIn.ToString("yyyy-MM-dd") + " -> " + checkOut.ToString("yyyy-MM-dd") + " (" + nights + "n)";
            lblStatusBadge.BackColor = isFree ? Color.FromArgb(46, 125, 50) : Color.FromArgb(198, 40, 40);
            btnBookNow.Enabled = isFree;

            string imgPath = Path.Combine(Application.StartupPath, "RoomImages", room.ImageFile);
            if (File.Exists(imgPath))
            {
                using (Image temp = Image.FromFile(imgPath))
                    picRoom.Image = new Bitmap(temp);
            }
        }

        private void btnBookNow_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
