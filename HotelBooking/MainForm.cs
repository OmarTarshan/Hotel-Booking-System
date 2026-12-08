using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HotelBooking
{
    public partial class MainForm : Form
    {
        private List<Booking> allBookings = new List<Booking>();
        private List<Booking> displayedBookings = new List<Booking>();
        private List<Room> displayedRooms = new List<Room>();
        private string selectedIdPhoto = "";
        private bool useSupabase = false;

        public MainForm()
        {
            InitializeComponent();
        }

        private async void MainForm_Load(object sender, EventArgs e)
        {
            cmbDbMode.Items.AddRange(new object[] { "Local File", "Supabase Cloud" });
            cmbDbMode.SelectedIndex = 0;

            cmbFilterType.Items.AddRange(new object[] { "All Types", "Single", "Double", "Suite" });
            cmbFilterType.SelectedIndex = 0;

            cmbRoomType.Items.AddRange(new object[] { "Single", "Double", "Suite" });

            dtpFrom.MinDate = DateTime.Today;
            dtpCheckIn.MinDate = DateTime.Today;

            progressBar1.Minimum = 0;
            progressBar1.Maximum = Database.Rooms.Count;

            toolTip1.SetToolTip(cmbDbMode, "Switch between Local File and Supabase Cloud Database");
            toolTip1.SetToolTip(txtName, "Enter guest full name");
            toolTip1.SetToolTip(txtPhone, "Egyptian mobile (11 digits: 010/011/012/015)");
            toolTip1.SetToolTip(btnBrowse, "Attach guest ID photo (optional)");
            toolTip1.SetToolTip(progressBar1, "Booked rooms for selected dates");

            await ReloadActiveDatabaseAsync();
        }

        private async void cmbDbMode_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbDbMode.SelectedIndex == 1)
            {
                if (!SupabaseHelper.IsConfigured())
                {
                    MessageBox.Show("Please paste your Supabase Key in SupabaseHelper.cs first!",
                        "Supabase Not Configured", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cmbDbMode.SelectedIndex = 0;
                    return;
                }
                useSupabase = true;
            }
            else
            {
                useSupabase = false;
            }
            await ReloadActiveDatabaseAsync();
        }

        private async Task ReloadActiveDatabaseAsync()
        {
            try
            {
                if (useSupabase)
                {
                    lblDbStatus.Text = "Connecting to Supabase...";
                    allBookings = await SupabaseHelper.LoadBookingsAsync();
                    lblDbStatus.Text = "Active: Supabase Cloud (" + allBookings.Count + " records)";
                }
                else
                {
                    allBookings = Database.LoadBookings();
                    lblDbStatus.Text = "Active: Local File (" + allBookings.Count + " records)";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not connect to Supabase:\n" + ex.Message + "\n\nSwitching back to Local File.",
                    "Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                useSupabase = false;
                cmbDbMode.SelectedIndex = 0;
                allBookings = Database.LoadBookings();
                lblDbStatus.Text = "Active: Local File (" + allBookings.Count + " records)";
            }

            RefreshRoomsTab();
            RefreshBookingTab();
            RefreshBookingsTab();
        }

        private void LoadImageSafely(PictureBox pb, string path)
        {
            if (pb.Image != null) { pb.Image.Dispose(); pb.Image = null; }
            if (string.IsNullOrEmpty(path) || !File.Exists(path)) return;
            try
            {
                using (Image temp = Image.FromFile(path))
                    pb.Image = new Bitmap(temp);
            }
            catch { }
        }

        private void RefreshRoomsTab()
        {
            DateTime checkIn = dtpFrom.Value.Date;
            DateTime checkOut = checkIn.AddDays((int)numFilterNights.Value);
            string filterType = cmbFilterType.Text;

            displayedRooms.Clear();
            lstRooms.Items.Clear();

            foreach (Room r in Database.Rooms)
            {
                if (filterType != "All Types" && r.Type != filterType) continue;
                bool free = Database.IsRoomFree(r.Number, checkIn, checkOut, allBookings);
                displayedRooms.Add(r);
                lstRooms.Items.Add("Room " + r.Number + " (" + r.Type + ")  |  " + r.Price +
                    " EGP/n  |  Floor " + r.Floor + "  |  " + (free ? "Available" : "Booked"));
            }
            LoadImageSafely(picRoomTabPreview, "");
            lblRoomTabInfo.Text = "Select a room to preview or view full details.";
        }

        private void RoomsFilter_Changed(object sender, EventArgs e) => RefreshRoomsTab();

        private void lstRooms_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstRooms.SelectedIndex < 0) return;
            Room r = displayedRooms[lstRooms.SelectedIndex];
            LoadImageSafely(picRoomTabPreview, Path.Combine(Application.StartupPath, "RoomImages", r.ImageFile));
            lblRoomTabInfo.Text = r.Description + "\n" + r.Features;
        }

        private void btnViewDetails_Click(object sender, EventArgs e)
        {
            if (lstRooms.SelectedIndex < 0) { MessageBox.Show("Please select a room first."); return; }
            Room r = displayedRooms[lstRooms.SelectedIndex];
            DateTime checkIn = dtpFrom.Value.Date;
            DateTime checkOut = checkIn.AddDays((int)numFilterNights.Value);
            bool free = Database.IsRoomFree(r.Number, checkIn, checkOut, allBookings);

            RoomDetailsForm details = new RoomDetailsForm(r, checkIn, checkOut, free);
            if (details.ShowDialog() == DialogResult.OK)
            {
                dtpCheckIn.Value = checkIn;
                numNights.Value = numFilterNights.Value;
                cmbRoomType.SelectedItem = r.Type;
                RefreshBookingTab();
                cmbRoomNo.SelectedItem = r.Number;
                tabControl1.SelectedIndex = 1;
            }
        }

        private void RefreshBookingTab()
        {
            DateTime checkIn = dtpCheckIn.Value.Date;
            DateTime checkOut = checkIn.AddDays((int)numNights.Value);
            lblCheckOut.Text = "Check-out : " + checkOut.ToString("yyyy-MM-dd");

            int bookedCount = 0;
            foreach (Room r in Database.Rooms)
                if (!Database.IsRoomFree(r.Number, checkIn, checkOut, allBookings)) bookedCount++;

            int totalRooms = Database.Rooms.Count;
            progressBar1.Value = bookedCount;
            lblProgress.Text = bookedCount + " / " + totalRooms + " booked (" + (bookedCount * 100 / totalRooms) + "%)";

            string prevRoom = cmbRoomNo.Text;
            cmbRoomNo.Items.Clear();
            int selectedPrice = 0;

            foreach (Room r in Database.Rooms)
            {
                if (r.Type == cmbRoomType.Text)
                {
                    selectedPrice = r.Price;
                    if (Database.IsRoomFree(r.Number, checkIn, checkOut, allBookings))
                        cmbRoomNo.Items.Add(r.Number);
                }
            }
            if (cmbRoomNo.Items.Contains(prevRoom)) cmbRoomNo.SelectedItem = prevRoom;

            int total = Database.CalculateTotal(selectedPrice, (int)numNights.Value, chkBreakfast.Checked, chkWifi.Checked);
            lblTotal.Text = "Total Cost : " + total + " EGP";

            Room sample = Database.Rooms.Find(x => x.Type == cmbRoomType.Text);
            LoadImageSafely(picRoomPreview, sample == null ? "" : Path.Combine(Application.StartupPath, "RoomImages", sample.ImageFile));

            btnBook.Enabled = (totalRooms - bookedCount) > 0;
            lblFull.Visible = (totalRooms - bookedCount) == 0;
        }

        private void BookingInputs_Changed(object sender, EventArgs e) => RefreshBookingTab();

        private void txtPhone_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar)) e.Handled = true;
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                selectedIdPhoto = openFileDialog1.FileName;
                lblPath.Text = Path.GetFileName(selectedIdPhoto);
                LoadImageSafely(picIdPhoto, selectedIdPhoto);
            }
            else if (selectedIdPhoto == "") lblPath.Text = "No file selected";
        }

        private void btnClearPhoto_Click(object sender, EventArgs e)
        {
            selectedIdPhoto = "";
            lblPath.Text = "No file selected";
            LoadImageSafely(picIdPhoto, "");
        }

        private async void btnBook_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim().Replace('|', ' ');
            string phone = txtPhone.Text.Trim();

            if (name == "") { MessageBox.Show("Please enter the guest name."); return; }
            if (!Regex.IsMatch(phone, @"^01[0125]\d{8}$"))
            {
                MessageBox.Show("Phone must be a valid Egyptian number (11 digits: 010/011/012/015).");
                return;
            }
            if (!radMale.Checked && !radFemale.Checked) { MessageBox.Show("Please choose gender."); return; }
            if (cmbRoomType.SelectedIndex == -1 || cmbRoomNo.SelectedIndex == -1)
            {
                MessageBox.Show("Please select an available room.");
                return;
            }

            Room room = Database.Rooms.Find(x => x.Number == cmbRoomNo.Text);
            DateTime checkIn = dtpCheckIn.Value.Date;
            DateTime checkOut = checkIn.AddDays((int)numNights.Value);
            string code = "HB-" + DateTime.Now.ToString("yyMMddHHmmss");

            string savedPhoto = "";
            if (selectedIdPhoto != "" && File.Exists(selectedIdPhoto))
            {
                savedPhoto = code + Path.GetExtension(selectedIdPhoto);
                File.Copy(selectedIdPhoto, Path.Combine(Database.IdPhotoDir, savedPhoto), true);
            }

            string extras = (chkBreakfast.Checked && chkWifi.Checked) ? "Breakfast + WiFi"
                          : chkBreakfast.Checked ? "Breakfast"
                          : chkWifi.Checked ? "WiFi" : "No extras";

            Booking b = new Booking
            {
                Code = code, GuestName = name, Phone = phone,
                Gender = radFemale.Checked ? "Female" : "Male",
                RoomNumber = room.Number, RoomType = room.Type,
                CheckIn = checkIn, CheckOut = checkOut, Nights = (int)numNights.Value,
                Extras = extras,
                Total = Database.CalculateTotal(room.Price, (int)numNights.Value, chkBreakfast.Checked, chkWifi.Checked),
                Status = "Active", IdPhotoFile = savedPhoto
            };

            try
            {
                if (useSupabase) await SupabaseHelper.InsertBookingAsync(b);
                else { allBookings.Add(b); Database.SaveBookings(allBookings); }

                if (useSupabase) allBookings.Insert(0, b);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to save booking:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            lblDbStatus.Text = (useSupabase ? "Active: Supabase Cloud (" : "Active: Local File (") + allBookings.Count + " records)";
            MessageBox.Show("Booking Confirmed!\n\nCode: " + b.Code + "\nGuest: " + b.GuestName +
                "\nRoom: " + b.RoomNumber + " (" + b.RoomType + ")\nTotal: " + b.Total + " EGP",
                "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

            lblStatus.Text = "Booking " + b.Code + " saved (" + (useSupabase ? "Supabase" : "Local") + ")!";
            timer1.Start();

            txtName.Clear(); txtPhone.Clear();
            radMale.Checked = false; radFemale.Checked = false;
            cmbRoomType.SelectedIndex = -1; cmbRoomNo.Items.Clear();
            numNights.Value = 1; chkBreakfast.Checked = false; chkWifi.Checked = false;
            btnClearPhoto_Click(null, EventArgs.Empty);
            RefreshBookingTab();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            lblStatus.Text = "";
            timer1.Stop();
        }

        private void RefreshBookingsTab()
        {
            string q = txtSearch.Text.Trim().ToLower();
            displayedBookings.Clear();
            lstBookings.Items.Clear();
            LoadImageSafely(picBookingId, "");

            foreach (Booking b in allBookings)
            {
                if (!chkShowCancelled.Checked && b.Status != "Active") continue;
                if (q != "" && !b.GuestName.ToLower().Contains(q) && !b.Phone.Contains(q) && !b.RoomNumber.Contains(q)) continue;
                displayedBookings.Add(b);
                lstBookings.Items.Add(b.ToDisplayText());
            }
        }

        private void BookingsFilter_Changed(object sender, EventArgs e) => RefreshBookingsTab();

        private void lstBookings_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstBookings.SelectedIndex < 0) { LoadImageSafely(picBookingId, ""); return; }
            Booking b = displayedBookings[lstBookings.SelectedIndex];
            string path = string.IsNullOrEmpty(b.IdPhotoFile) ? "" : Path.Combine(Database.IdPhotoDir, b.IdPhotoFile);
            LoadImageSafely(picBookingId, path);
        }

        private async void btnCancelBooking_Click(object sender, EventArgs e)
        {
            if (lstBookings.SelectedIndex < 0) { MessageBox.Show("Please select a booking first."); return; }
            Booking b = displayedBookings[lstBookings.SelectedIndex];
            if (b.Status == "Cancelled") { MessageBox.Show("Already cancelled."); return; }

            if (MessageBox.Show("Cancel booking " + b.Code + "?", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    if (useSupabase) await SupabaseHelper.CancelBookingAsync(b.Code);
                    b.Status = "Cancelled";
                    if (!useSupabase) Database.SaveBookings(allBookings);
                    RefreshBookingsTab();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error cancelling booking:\n" + ex.Message);
                }
            }
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            if (allBookings.Count == 0) { MessageBox.Show("No bookings to export."); return; }
            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                Database.SaveBookingsTo(saveFileDialog1.FileName, allBookings);
                MessageBox.Show("Exported " + allBookings.Count + " booking(s) to:\n" + saveFileDialog1.FileName);
            }
        }

        private async void btnImport_Click(object sender, EventArgs e)
        {
            if (importFileDialog1.ShowDialog() != DialogResult.OK) return;

            try
            {
                List<Booking> imported = Database.LoadBookingsFrom(importFileDialog1.FileName);
                int added = 0;

                foreach (Booking b in imported)
                {
                    bool exists = allBookings.Exists(x => x.Code == b.Code);
                    if (!exists)
                    {
                        if (useSupabase) await SupabaseHelper.InsertBookingAsync(b);
                        allBookings.Add(b);
                        added++;
                    }
                }

                if (!useSupabase && added > 0) Database.SaveBookings(allBookings);

                lblDbStatus.Text = (useSupabase ? "Active: Supabase Cloud (" : "Active: Local File (") + allBookings.Count + " records)";
                RefreshRoomsTab();
                RefreshBookingTab();
                RefreshBookingsTab();
                MessageBox.Show("Imported " + added + " new booking(s) successfully!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error importing file:\n" + ex.Message);
            }
        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabControl1.SelectedIndex == 0) RefreshRoomsTab();
            else if (tabControl1.SelectedIndex == 1) RefreshBookingTab();
            else RefreshBookingsTab();
        }

        private void menuRooms_Click(object sender, EventArgs e) => tabControl1.SelectedIndex = 0;
        private void menuNewBooking_Click(object sender, EventArgs e) => tabControl1.SelectedIndex = 1;
        private void menuBookings_Click(object sender, EventArgs e) => tabControl1.SelectedIndex = 2;
        private void menuExit_Click(object sender, EventArgs e) => Application.Exit();
        private void menuAbout_Click(object sender, EventArgs e) =>
            MessageBox.Show("Hotel Booking System (IT202)\nLocal File + Supabase Cloud Switcher | Import & Export", "About");
    }
}
