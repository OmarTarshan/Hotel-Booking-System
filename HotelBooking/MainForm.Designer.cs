namespace HotelBooking
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.importFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.fileMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.menuNewBooking = new System.Windows.Forms.ToolStripMenuItem();
            this.menuExport = new System.Windows.Forms.ToolStripMenuItem();
            this.menuImport = new System.Windows.Forms.ToolStripMenuItem();
            this.menuExit = new System.Windows.Forms.ToolStripMenuItem();
            this.viewMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.menuRooms = new System.Windows.Forms.ToolStripMenuItem();
            this.menuBookings = new System.Windows.Forms.ToolStripMenuItem();
            this.helpMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.menuAbout = new System.Windows.Forms.ToolStripMenuItem();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.ctxCancel = new System.Windows.Forms.ToolStripMenuItem();
            this.ctxExport = new System.Windows.Forms.ToolStripMenuItem();
            this.pnlDbBar = new System.Windows.Forms.Panel();
            this.lblDbMode = new System.Windows.Forms.Label();
            this.cmbDbMode = new System.Windows.Forms.ComboBox();
            this.lblDbStatus = new System.Windows.Forms.Label();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabRooms = new System.Windows.Forms.TabPage();
            this.lblFilterType = new System.Windows.Forms.Label();
            this.cmbFilterType = new System.Windows.Forms.ComboBox();
            this.lblFilterDate = new System.Windows.Forms.Label();
            this.dtpFrom = new System.Windows.Forms.DateTimePicker();
            this.lblFilterNights = new System.Windows.Forms.Label();
            this.numFilterNights = new System.Windows.Forms.NumericUpDown();
            this.lstRooms = new System.Windows.Forms.ListBox();
            this.picRoomTabPreview = new System.Windows.Forms.PictureBox();
            this.lblRoomTabInfo = new System.Windows.Forms.Label();
            this.btnViewDetails = new System.Windows.Forms.Button();
            this.tabNewBooking = new System.Windows.Forms.TabPage();
            this.grpGuest = new System.Windows.Forms.GroupBox();
            this.lblName = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblPhone = new System.Windows.Forms.Label();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.lblGender = new System.Windows.Forms.Label();
            this.radMale = new System.Windows.Forms.RadioButton();
            this.radFemale = new System.Windows.Forms.RadioButton();
            this.grpRoom = new System.Windows.Forms.GroupBox();
            this.lblType = new System.Windows.Forms.Label();
            this.cmbRoomType = new System.Windows.Forms.ComboBox();
            this.lblNo = new System.Windows.Forms.Label();
            this.cmbRoomNo = new System.Windows.Forms.ComboBox();
            this.lblIn = new System.Windows.Forms.Label();
            this.dtpCheckIn = new System.Windows.Forms.DateTimePicker();
            this.lblNights = new System.Windows.Forms.Label();
            this.numNights = new System.Windows.Forms.NumericUpDown();
            this.lblCheckOut = new System.Windows.Forms.Label();
            this.chkBreakfast = new System.Windows.Forms.CheckBox();
            this.chkWifi = new System.Windows.Forms.CheckBox();
            this.grpPreview = new System.Windows.Forms.GroupBox();
            this.picRoomPreview = new System.Windows.Forms.PictureBox();
            this.grpPhoto = new System.Windows.Forms.GroupBox();
            this.btnBrowse = new System.Windows.Forms.Button();
            this.btnClearPhoto = new System.Windows.Forms.Button();
            this.lblPath = new System.Windows.Forms.Label();
            this.picIdPhoto = new System.Windows.Forms.PictureBox();
            this.lblTotal = new System.Windows.Forms.Label();
            this.btnBook = new System.Windows.Forms.Button();
            this.lblStatus = new System.Windows.Forms.Label();
            this.progressBar1 = new System.Windows.Forms.ProgressBar();
            this.lblProgress = new System.Windows.Forms.Label();
            this.lblFull = new System.Windows.Forms.Label();
            this.tabBookings = new System.Windows.Forms.TabPage();
            this.lblSearch = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.chkShowCancelled = new System.Windows.Forms.CheckBox();
            this.lstBookings = new System.Windows.Forms.ListBox();
            this.picBookingId = new System.Windows.Forms.PictureBox();
            this.btnCancelBooking = new System.Windows.Forms.Button();
            this.btnExport = new System.Windows.Forms.Button();
            this.btnImport = new System.Windows.Forms.Button();
            this.menuStrip1.SuspendLayout();
            this.contextMenuStrip1.SuspendLayout();
            this.pnlDbBar.SuspendLayout();
            this.tabControl1.SuspendLayout();
            this.tabRooms.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numFilterNights)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picRoomTabPreview)).BeginInit();
            this.tabNewBooking.SuspendLayout();
            this.grpGuest.SuspendLayout();
            this.grpRoom.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numNights)).BeginInit();
            this.grpPreview.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picRoomPreview)).BeginInit();
            this.grpPhoto.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picIdPhoto)).BeginInit();
            this.tabBookings.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picBookingId)).BeginInit();
            this.SuspendLayout();

            this.toolTip1.IsBalloon = true;
            this.toolTip1.ToolTipIcon = System.Windows.Forms.ToolTipIcon.Info;
            this.toolTip1.ToolTipTitle = "Help :";
            this.timer1.Interval = 3000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            this.openFileDialog1.Filter = "Images (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp";
            this.importFileDialog1.Filter = "Bookings File (*.txt)|*.txt";
            this.saveFileDialog1.Filter = "Bookings File (*.txt)|*.txt";

            this.menuStrip1.BackColor = System.Drawing.Color.White;
            this.menuStrip1.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { this.fileMenu, this.viewMenu, this.helpMenu });
            this.fileMenu.Text = "File";
            this.fileMenu.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { this.menuNewBooking, this.menuExport, this.menuImport, this.menuExit });
            this.menuNewBooking.Text = "New Booking";
            this.menuNewBooking.Click += new System.EventHandler(this.menuNewBooking_Click);
            this.menuExport.Text = "Export Local Data (.txt)...";
            this.menuExport.Click += new System.EventHandler(this.btnExport_Click);
            this.menuImport.Text = "Import Local Data (.txt)...";
            this.menuImport.Click += new System.EventHandler(this.btnImport_Click);
            this.menuExit.Text = "Exit";
            this.menuExit.Click += new System.EventHandler(this.menuExit_Click);
            this.viewMenu.Text = "View";
            this.viewMenu.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { this.menuRooms, this.menuBookings });
            this.menuRooms.Text = "Rooms";
            this.menuRooms.Click += new System.EventHandler(this.menuRooms_Click);
            this.menuBookings.Text = "Bookings";
            this.menuBookings.Click += new System.EventHandler(this.menuBookings_Click);
            this.helpMenu.Text = "Help";
            this.helpMenu.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { this.menuAbout });
            this.menuAbout.Text = "About";
            this.menuAbout.Click += new System.EventHandler(this.menuAbout_Click);

            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { this.ctxCancel, this.ctxExport });
            this.ctxCancel.Text = "Cancel Booking";
            this.ctxCancel.Click += new System.EventHandler(this.btnCancelBooking_Click);
            this.ctxExport.Text = "Export Local Data...";
            this.ctxExport.Click += new System.EventHandler(this.btnExport_Click);

            this.pnlDbBar.BackColor = System.Drawing.Color.FromArgb(17, 45, 78);
            this.pnlDbBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlDbBar.Height = 42;
            this.pnlDbBar.Controls.AddRange(new System.Windows.Forms.Control[] { this.lblDbMode, this.cmbDbMode, this.lblDbStatus });

            this.lblDbMode.AutoSize = true;
            this.lblDbMode.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblDbMode.ForeColor = System.Drawing.Color.White;
            this.lblDbMode.Location = new System.Drawing.Point(20, 12);
            this.lblDbMode.Text = "Database :";

            this.cmbDbMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDbMode.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.cmbDbMode.Location = new System.Drawing.Point(100, 9);
            this.cmbDbMode.Size = new System.Drawing.Size(165, 24);
            this.cmbDbMode.SelectedIndexChanged += new System.EventHandler(this.cmbDbMode_SelectedIndexChanged);

            this.lblDbStatus.AutoSize = true;
            this.lblDbStatus.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblDbStatus.ForeColor = System.Drawing.Color.FromArgb(186, 230, 253);
            this.lblDbStatus.Location = new System.Drawing.Point(285, 13);
            this.lblDbStatus.Text = "Active: Local File";

            this.tabControl1.Controls.Add(this.tabRooms);
            this.tabControl1.Controls.Add(this.tabNewBooking);
            this.tabControl1.Controls.Add(this.tabBookings);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.tabControl1.Padding = new System.Drawing.Point(18, 6);
            this.tabControl1.SelectedIndexChanged += new System.EventHandler(this.tabControl1_SelectedIndexChanged);

            this.tabRooms.BackColor = System.Drawing.Color.FromArgb(243, 245, 248);
            this.tabRooms.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.tabRooms.Text = "Rooms";
            this.tabRooms.UseVisualStyleBackColor = false;
            this.tabRooms.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblFilterType, this.cmbFilterType, this.lblFilterDate, this.dtpFrom,
                this.lblFilterNights, this.numFilterNights, this.lstRooms,
                this.picRoomTabPreview, this.lblRoomTabInfo, this.btnViewDetails });

            this.lblFilterType.AutoSize = true; this.lblFilterType.Location = new System.Drawing.Point(20, 20); this.lblFilterType.Text = "Type :";
            this.cmbFilterType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList; this.cmbFilterType.Location = new System.Drawing.Point(68, 17); this.cmbFilterType.Size = new System.Drawing.Size(130, 24);
            this.cmbFilterType.SelectedIndexChanged += new System.EventHandler(this.RoomsFilter_Changed);
            this.lblFilterDate.AutoSize = true; this.lblFilterDate.Location = new System.Drawing.Point(224, 20); this.lblFilterDate.Text = "Check-in :";
            this.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short; this.dtpFrom.Location = new System.Drawing.Point(296, 17); this.dtpFrom.Size = new System.Drawing.Size(130, 24);
            this.dtpFrom.ValueChanged += new System.EventHandler(this.RoomsFilter_Changed);
            this.lblFilterNights.AutoSize = true; this.lblFilterNights.Location = new System.Drawing.Point(448, 20); this.lblFilterNights.Text = "Nights :";
            this.numFilterNights.Location = new System.Drawing.Point(508, 17); this.numFilterNights.Maximum = new decimal(new int[] { 30, 0, 0, 0 }); this.numFilterNights.Minimum = new decimal(new int[] { 1, 0, 0, 0 }); this.numFilterNights.Size = new System.Drawing.Size(70, 24); this.numFilterNights.Value = new decimal(new int[] { 1, 0, 0, 0 });
            this.numFilterNights.ValueChanged += new System.EventHandler(this.RoomsFilter_Changed);
            this.lstRooms.BackColor = System.Drawing.Color.White; this.lstRooms.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle; this.lstRooms.ItemHeight = 22;
            this.lstRooms.Location = new System.Drawing.Point(20, 56); this.lstRooms.Size = new System.Drawing.Size(752, 260);
            this.lstRooms.SelectedIndexChanged += new System.EventHandler(this.lstRooms_SelectedIndexChanged);
            this.picRoomTabPreview.BackColor = System.Drawing.Color.White; this.picRoomTabPreview.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picRoomTabPreview.Location = new System.Drawing.Point(20, 334); this.picRoomTabPreview.Size = new System.Drawing.Size(370, 220); this.picRoomTabPreview.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.lblRoomTabInfo.BackColor = System.Drawing.Color.White; this.lblRoomTabInfo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle; this.lblRoomTabInfo.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblRoomTabInfo.Location = new System.Drawing.Point(408, 334); this.lblRoomTabInfo.Padding = new System.Windows.Forms.Padding(12); this.lblRoomTabInfo.Size = new System.Drawing.Size(364, 148); this.lblRoomTabInfo.Text = "Select a room to preview.";
            this.btnViewDetails.BackColor = System.Drawing.Color.FromArgb(0, 137, 123); this.btnViewDetails.Cursor = System.Windows.Forms.Cursors.Hand; this.btnViewDetails.FlatAppearance.BorderSize = 0; this.btnViewDetails.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnViewDetails.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold); this.btnViewDetails.ForeColor = System.Drawing.Color.White;
            this.btnViewDetails.Location = new System.Drawing.Point(408, 502); this.btnViewDetails.Size = new System.Drawing.Size(364, 52); this.btnViewDetails.Text = "View Details & Book Room"; this.btnViewDetails.UseVisualStyleBackColor = false;
            this.btnViewDetails.Click += new System.EventHandler(this.btnViewDetails_Click);

            this.tabNewBooking.BackColor = System.Drawing.Color.FromArgb(243, 245, 248);
            this.tabNewBooking.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.tabNewBooking.Text = "New Booking";
            this.tabNewBooking.UseVisualStyleBackColor = false;
            this.tabNewBooking.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.grpGuest, this.grpRoom, this.grpPreview, this.grpPhoto,
                this.lblTotal, this.btnBook, this.lblStatus, this.progressBar1, this.lblProgress, this.lblFull });

            this.grpGuest.BackColor = System.Drawing.Color.White; this.grpGuest.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold); this.grpGuest.ForeColor = System.Drawing.Color.FromArgb(17, 45, 78);
            this.grpGuest.Location = new System.Drawing.Point(20, 14); this.grpGuest.Size = new System.Drawing.Size(356, 178); this.grpGuest.Text = "Guest Information";
            this.grpGuest.Controls.AddRange(new System.Windows.Forms.Control[] { this.lblName, this.txtName, this.lblPhone, this.txtPhone, this.lblGender, this.radMale, this.radFemale });
            this.lblName.AutoSize = true; this.lblName.Font = new System.Drawing.Font("Segoe UI", 9.5F); this.lblName.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59); this.lblName.Location = new System.Drawing.Point(16, 36); this.lblName.Text = "Name :";
            this.txtName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle; this.txtName.Font = new System.Drawing.Font("Segoe UI", 9.5F); this.txtName.Location = new System.Drawing.Point(92, 33); this.txtName.Size = new System.Drawing.Size(244, 24);
            this.lblPhone.AutoSize = true; this.lblPhone.Font = new System.Drawing.Font("Segoe UI", 9.5F); this.lblPhone.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59); this.lblPhone.Location = new System.Drawing.Point(16, 80); this.lblPhone.Text = "Phone :";
            this.txtPhone.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle; this.txtPhone.Font = new System.Drawing.Font("Segoe UI", 9.5F); this.txtPhone.MaxLength = 11; this.txtPhone.Location = new System.Drawing.Point(92, 77); this.txtPhone.Size = new System.Drawing.Size(244, 24);
            this.txtPhone.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtPhone_KeyPress);
            this.lblGender.AutoSize = true; this.lblGender.Font = new System.Drawing.Font("Segoe UI", 9.5F); this.lblGender.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59); this.lblGender.Location = new System.Drawing.Point(16, 126); this.lblGender.Text = "Gender :";
            this.radMale.AutoSize = true; this.radMale.BackColor = System.Drawing.Color.White; this.radMale.Font = new System.Drawing.Font("Segoe UI", 9.5F); this.radMale.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59); this.radMale.Location = new System.Drawing.Point(92, 124); this.radMale.Text = "Male"; this.radMale.UseVisualStyleBackColor = false;
            this.radFemale.AutoSize = true; this.radFemale.BackColor = System.Drawing.Color.White; this.radFemale.Font = new System.Drawing.Font("Segoe UI", 9.5F); this.radFemale.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59); this.radFemale.Location = new System.Drawing.Point(176, 124); this.radFemale.Text = "Female"; this.radFemale.UseVisualStyleBackColor = false;

            this.grpRoom.BackColor = System.Drawing.Color.White; this.grpRoom.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold); this.grpRoom.ForeColor = System.Drawing.Color.FromArgb(17, 45, 78);
            this.grpRoom.Location = new System.Drawing.Point(392, 14); this.grpRoom.Size = new System.Drawing.Size(380, 178); this.grpRoom.Text = "Room & Stay Dates";
            this.grpRoom.Controls.AddRange(new System.Windows.Forms.Control[] { this.lblType, this.cmbRoomType, this.lblNo, this.cmbRoomNo, this.lblIn, this.dtpCheckIn, this.lblNights, this.numNights, this.lblCheckOut, this.chkBreakfast, this.chkWifi });
            this.lblType.AutoSize = true; this.lblType.Font = new System.Drawing.Font("Segoe UI", 9.5F); this.lblType.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59); this.lblType.Location = new System.Drawing.Point(16, 32); this.lblType.Text = "Type :";
            this.cmbRoomType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList; this.cmbRoomType.Font = new System.Drawing.Font("Segoe UI", 9.5F); this.cmbRoomType.Location = new System.Drawing.Point(96, 29); this.cmbRoomType.Size = new System.Drawing.Size(116, 24);
            this.cmbRoomType.SelectedIndexChanged += new System.EventHandler(this.BookingInputs_Changed);
            this.lblNo.AutoSize = true; this.lblNo.Font = new System.Drawing.Font("Segoe UI", 9.5F); this.lblNo.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59); this.lblNo.Location = new System.Drawing.Point(224, 32); this.lblNo.Text = "Room :";
            this.cmbRoomNo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList; this.cmbRoomNo.Font = new System.Drawing.Font("Segoe UI", 9.5F); this.cmbRoomNo.Location = new System.Drawing.Point(280, 29); this.cmbRoomNo.Size = new System.Drawing.Size(82, 24);
            this.lblIn.AutoSize = true; this.lblIn.Font = new System.Drawing.Font("Segoe UI", 9.5F); this.lblIn.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59); this.lblIn.Location = new System.Drawing.Point(16, 70); this.lblIn.Text = "Check-in :";
            this.dtpCheckIn.Format = System.Windows.Forms.DateTimePickerFormat.Short; this.dtpCheckIn.Font = new System.Drawing.Font("Segoe UI", 9.5F); this.dtpCheckIn.Location = new System.Drawing.Point(96, 67); this.dtpCheckIn.Size = new System.Drawing.Size(116, 24);
            this.dtpCheckIn.ValueChanged += new System.EventHandler(this.BookingInputs_Changed);
            this.lblNights.AutoSize = true; this.lblNights.Font = new System.Drawing.Font("Segoe UI", 9.5F); this.lblNights.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59); this.lblNights.Location = new System.Drawing.Point(224, 70); this.lblNights.Text = "Nights :";
            this.numNights.Font = new System.Drawing.Font("Segoe UI", 9.5F); this.numNights.Maximum = new decimal(new int[] { 30, 0, 0, 0 }); this.numNights.Minimum = new decimal(new int[] { 1, 0, 0, 0 }); this.numNights.Value = new decimal(new int[] { 1, 0, 0, 0 }); this.numNights.Location = new System.Drawing.Point(280, 67); this.numNights.Size = new System.Drawing.Size(82, 24);
            this.numNights.ValueChanged += new System.EventHandler(this.BookingInputs_Changed);
            this.lblCheckOut.AutoSize = true; this.lblCheckOut.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold); this.lblCheckOut.ForeColor = System.Drawing.Color.FromArgb(0, 137, 123); this.lblCheckOut.Location = new System.Drawing.Point(16, 106); this.lblCheckOut.Text = "Check-out : --";
            this.chkBreakfast.AutoSize = true; this.chkBreakfast.BackColor = System.Drawing.Color.White; this.chkBreakfast.Font = new System.Drawing.Font("Segoe UI", 9.5F); this.chkBreakfast.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59); this.chkBreakfast.Location = new System.Drawing.Point(16, 138); this.chkBreakfast.Text = "Breakfast (+100)"; this.chkBreakfast.UseVisualStyleBackColor = false;
            this.chkBreakfast.CheckedChanged += new System.EventHandler(this.BookingInputs_Changed);
            this.chkWifi.AutoSize = true; this.chkWifi.BackColor = System.Drawing.Color.White; this.chkWifi.Font = new System.Drawing.Font("Segoe UI", 9.5F); this.chkWifi.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59); this.chkWifi.Location = new System.Drawing.Point(174, 138); this.chkWifi.Text = "WiFi (+50)"; this.chkWifi.UseVisualStyleBackColor = false;
            this.chkWifi.CheckedChanged += new System.EventHandler(this.BookingInputs_Changed);

            this.grpPreview.BackColor = System.Drawing.Color.White; this.grpPreview.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold); this.grpPreview.ForeColor = System.Drawing.Color.FromArgb(17, 45, 78);
            this.grpPreview.Location = new System.Drawing.Point(20, 206); this.grpPreview.Size = new System.Drawing.Size(356, 178); this.grpPreview.Text = "Room Preview";
            this.grpPreview.Controls.Add(this.picRoomPreview);
            this.picRoomPreview.BackColor = System.Drawing.Color.FromArgb(243, 245, 248); this.picRoomPreview.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle; this.picRoomPreview.Location = new System.Drawing.Point(16, 26); this.picRoomPreview.Size = new System.Drawing.Size(324, 136); this.picRoomPreview.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;

            this.grpPhoto.BackColor = System.Drawing.Color.White; this.grpPhoto.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold); this.grpPhoto.ForeColor = System.Drawing.Color.FromArgb(17, 45, 78);
            this.grpPhoto.Location = new System.Drawing.Point(392, 206); this.grpPhoto.Size = new System.Drawing.Size(380, 178); this.grpPhoto.Text = "Guest ID Photo (Optional)";
            this.grpPhoto.Controls.AddRange(new System.Windows.Forms.Control[] { this.btnBrowse, this.btnClearPhoto, this.lblPath, this.picIdPhoto });
            this.btnBrowse.BackColor = System.Drawing.Color.FromArgb(0, 137, 123); this.btnBrowse.FlatAppearance.BorderSize = 0; this.btnBrowse.FlatStyle = System.Windows.Forms.FlatStyle.Flat; this.btnBrowse.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold); this.btnBrowse.ForeColor = System.Drawing.Color.White; this.btnBrowse.Location = new System.Drawing.Point(16, 30); this.btnBrowse.Size = new System.Drawing.Size(130, 34); this.btnBrowse.Text = "Browse..."; this.btnBrowse.UseVisualStyleBackColor = false;
            this.btnBrowse.Click += new System.EventHandler(this.btnBrowse_Click);
            this.btnClearPhoto.BackColor = System.Drawing.Color.FromArgb(100, 116, 139); this.btnClearPhoto.FlatAppearance.BorderSize = 0; this.btnClearPhoto.FlatStyle = System.Windows.Forms.FlatStyle.Flat; this.btnClearPhoto.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold); this.btnClearPhoto.ForeColor = System.Drawing.Color.White; this.btnClearPhoto.Location = new System.Drawing.Point(16, 72); this.btnClearPhoto.Size = new System.Drawing.Size(130, 32); this.btnClearPhoto.Text = "Clear Photo"; this.btnClearPhoto.UseVisualStyleBackColor = false;
            this.btnClearPhoto.Click += new System.EventHandler(this.btnClearPhoto_Click);
            this.lblPath.Font = new System.Drawing.Font("Segoe UI", 8.5F); this.lblPath.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139); this.lblPath.Location = new System.Drawing.Point(16, 112); this.lblPath.Size = new System.Drawing.Size(140, 50); this.lblPath.Text = "No file selected";
            this.picIdPhoto.BackColor = System.Drawing.Color.FromArgb(243, 245, 248); this.picIdPhoto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle; this.picIdPhoto.Location = new System.Drawing.Point(166, 26); this.picIdPhoto.Size = new System.Drawing.Size(198, 136); this.picIdPhoto.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;

            this.lblTotal.AutoSize = true; this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold); this.lblTotal.ForeColor = System.Drawing.Color.FromArgb(46, 125, 50); this.lblTotal.Location = new System.Drawing.Point(20, 398); this.lblTotal.Text = "Total Cost : 0 EGP";
            this.btnBook.BackColor = System.Drawing.Color.FromArgb(17, 45, 78); this.btnBook.Cursor = System.Windows.Forms.Cursors.Hand; this.btnBook.FlatAppearance.BorderSize = 0; this.btnBook.FlatStyle = System.Windows.Forms.FlatStyle.Flat; this.btnBook.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold); this.btnBook.ForeColor = System.Drawing.Color.White; this.btnBook.Location = new System.Drawing.Point(20, 430); this.btnBook.Size = new System.Drawing.Size(752, 44); this.btnBook.Text = "Confirm Room Booking"; this.btnBook.UseVisualStyleBackColor = false;
            this.btnBook.Click += new System.EventHandler(this.btnBook_Click);
            this.lblStatus.AutoSize = true; this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold); this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(46, 125, 50); this.lblStatus.Location = new System.Drawing.Point(20, 486);
            this.progressBar1.Location = new System.Drawing.Point(20, 514); this.progressBar1.Size = new System.Drawing.Size(580, 22);
            this.lblProgress.AutoSize = true; this.lblProgress.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold); this.lblProgress.ForeColor = System.Drawing.Color.FromArgb(17, 45, 78); this.lblProgress.Location = new System.Drawing.Point(612, 516); this.lblProgress.Text = "0 / 8 booked (0%)";
            this.lblFull.AutoSize = true; this.lblFull.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold); this.lblFull.ForeColor = System.Drawing.Color.FromArgb(198, 40, 40); this.lblFull.Location = new System.Drawing.Point(20, 544); this.lblFull.Text = "All rooms are booked for these dates!"; this.lblFull.Visible = false;

            this.tabBookings.BackColor = System.Drawing.Color.FromArgb(243, 245, 248);
            this.tabBookings.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.tabBookings.Text = "Bookings";
            this.tabBookings.UseVisualStyleBackColor = false;
            this.tabBookings.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblSearch, this.txtSearch, this.chkShowCancelled, this.lstBookings,
                this.picBookingId, this.btnCancelBooking, this.btnExport, this.btnImport });

            this.lblSearch.AutoSize = true; this.lblSearch.Location = new System.Drawing.Point(20, 20); this.lblSearch.Text = "Search :";
            this.txtSearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle; this.txtSearch.Location = new System.Drawing.Point(80, 17); this.txtSearch.Size = new System.Drawing.Size(320, 24);
            this.txtSearch.TextChanged += new System.EventHandler(this.BookingsFilter_Changed);
            this.chkShowCancelled.AutoSize = true; this.chkShowCancelled.Location = new System.Drawing.Point(424, 19); this.chkShowCancelled.Text = "Show cancelled bookings";
            this.chkShowCancelled.CheckedChanged += new System.EventHandler(this.BookingsFilter_Changed);
            this.lstBookings.BackColor = System.Drawing.Color.White; this.lstBookings.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle; this.lstBookings.ContextMenuStrip = this.contextMenuStrip1; this.lstBookings.ItemHeight = 20;
            this.lstBookings.Location = new System.Drawing.Point(20, 56); this.lstBookings.Size = new System.Drawing.Size(752, 268);
            this.lstBookings.SelectedIndexChanged += new System.EventHandler(this.lstBookings_SelectedIndexChanged);
            this.picBookingId.BackColor = System.Drawing.Color.White; this.picBookingId.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picBookingId.Location = new System.Drawing.Point(20, 342); this.picBookingId.Size = new System.Drawing.Size(380, 212); this.picBookingId.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.btnCancelBooking.BackColor = System.Drawing.Color.FromArgb(198, 40, 40); this.btnCancelBooking.Cursor = System.Windows.Forms.Cursors.Hand; this.btnCancelBooking.FlatAppearance.BorderSize = 0; this.btnCancelBooking.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancelBooking.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold); this.btnCancelBooking.ForeColor = System.Drawing.Color.White;
            this.btnCancelBooking.Location = new System.Drawing.Point(420, 342); this.btnCancelBooking.Size = new System.Drawing.Size(352, 48); this.btnCancelBooking.Text = "Cancel Selected Booking"; this.btnCancelBooking.UseVisualStyleBackColor = false;
            this.btnCancelBooking.Click += new System.EventHandler(this.btnCancelBooking_Click);
            this.btnExport.BackColor = System.Drawing.Color.FromArgb(17, 45, 78); this.btnExport.Cursor = System.Windows.Forms.Cursors.Hand; this.btnExport.FlatAppearance.BorderSize = 0; this.btnExport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExport.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold); this.btnExport.ForeColor = System.Drawing.Color.White;
            this.btnExport.Location = new System.Drawing.Point(420, 406); this.btnExport.Size = new System.Drawing.Size(352, 48); this.btnExport.Text = "Export Local Data (.txt)"; this.btnExport.UseVisualStyleBackColor = false;
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);
            this.btnImport.BackColor = System.Drawing.Color.FromArgb(0, 137, 123); this.btnImport.Cursor = System.Windows.Forms.Cursors.Hand; this.btnImport.FlatAppearance.BorderSize = 0; this.btnImport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnImport.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold); this.btnImport.ForeColor = System.Drawing.Color.White;
            this.btnImport.Location = new System.Drawing.Point(420, 470); this.btnImport.Size = new System.Drawing.Size(352, 48); this.btnImport.Text = "Import Local Data (.txt)"; this.btnImport.UseVisualStyleBackColor = false;
            this.btnImport.Click += new System.EventHandler(this.btnImport_Click);

            this.AcceptButton = this.btnBook;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(243, 245, 248);
            this.ClientSize = new System.Drawing.Size(800, 682);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.pnlDbBar);
            this.Controls.Add(this.menuStrip1);
            this.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MainMenuStrip = this.menuStrip1;
            this.MaximizeBox = false;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Hotel Booking System";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.contextMenuStrip1.ResumeLayout(false);
            this.pnlDbBar.ResumeLayout(false);
            this.pnlDbBar.PerformLayout();
            this.tabControl1.ResumeLayout(false);
            this.tabRooms.ResumeLayout(false);
            this.tabRooms.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numFilterNights)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picRoomTabPreview)).EndInit();
            this.tabNewBooking.ResumeLayout(false);
            this.tabNewBooking.PerformLayout();
            this.grpGuest.ResumeLayout(false);
            this.grpGuest.PerformLayout();
            this.grpRoom.ResumeLayout(false);
            this.grpRoom.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numNights)).EndInit();
            this.grpPreview.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picRoomPreview)).EndInit();
            this.grpPhoto.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picIdPhoto)).EndInit();
            this.tabBookings.ResumeLayout(false);
            this.tabBookings.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picBookingId)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.ToolTip toolTip1;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.OpenFileDialog openFileDialog1, importFileDialog1;
        private System.Windows.Forms.SaveFileDialog saveFileDialog1;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem fileMenu, menuNewBooking, menuExport, menuImport, menuExit, viewMenu, menuRooms, menuBookings, helpMenu, menuAbout;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem ctxCancel, ctxExport;
        private System.Windows.Forms.Panel pnlDbBar;
        private System.Windows.Forms.Label lblDbMode, lblDbStatus;
        private System.Windows.Forms.ComboBox cmbDbMode;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabRooms, tabNewBooking, tabBookings;
        private System.Windows.Forms.Label lblFilterType, lblFilterDate, lblFilterNights, lblRoomTabInfo;
        private System.Windows.Forms.ComboBox cmbFilterType;
        private System.Windows.Forms.DateTimePicker dtpFrom;
        private System.Windows.Forms.NumericUpDown numFilterNights;
        private System.Windows.Forms.ListBox lstRooms;
        private System.Windows.Forms.PictureBox picRoomTabPreview;
        private System.Windows.Forms.Button btnViewDetails;
        private System.Windows.Forms.GroupBox grpGuest, grpRoom, grpPreview, grpPhoto;
        private System.Windows.Forms.Label lblName, lblPhone, lblGender, lblType, lblNo, lblIn, lblNights, lblCheckOut, lblPath, lblTotal, lblStatus, lblProgress, lblFull;
        private System.Windows.Forms.TextBox txtName, txtPhone;
        private System.Windows.Forms.RadioButton radMale, radFemale;
        private System.Windows.Forms.ComboBox cmbRoomType, cmbRoomNo;
        private System.Windows.Forms.DateTimePicker dtpCheckIn;
        private System.Windows.Forms.NumericUpDown numNights;
        private System.Windows.Forms.CheckBox chkBreakfast, chkWifi;
        private System.Windows.Forms.PictureBox picRoomPreview, picIdPhoto;
        private System.Windows.Forms.Button btnBrowse, btnClearPhoto, btnBook;
        private System.Windows.Forms.ProgressBar progressBar1;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.CheckBox chkShowCancelled;
        private System.Windows.Forms.ListBox lstBookings;
        private System.Windows.Forms.PictureBox picBookingId;
        private System.Windows.Forms.Button btnCancelBooking, btnExport, btnImport;
    }
}
