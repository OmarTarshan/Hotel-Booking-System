namespace HotelBooking
{
    partial class RoomDetailsForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            if (disposing && picRoom != null && picRoom.Image != null) picRoom.Image.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.picRoom = new System.Windows.Forms.PictureBox();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblPrice = new System.Windows.Forms.Label();
            this.lblMeta = new System.Windows.Forms.Label();
            this.lblDesc = new System.Windows.Forms.Label();
            this.lblFeatures = new System.Windows.Forms.Label();
            this.lblStatusBadge = new System.Windows.Forms.Label();
            this.btnBookNow = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.picRoom)).BeginInit();
            this.SuspendLayout();

            this.picRoom.BackColor = System.Drawing.Color.FromArgb(243, 245, 248);
            this.picRoom.Location = new System.Drawing.Point(0, 0);
            this.picRoom.Name = "picRoom";
            this.picRoom.Size = new System.Drawing.Size(520, 260);
            this.picRoom.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picRoom.TabStop = false;

            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(17, 45, 78);
            this.lblTitle.Location = new System.Drawing.Point(22, 274);
            this.lblTitle.Text = "Room 101";

            this.lblPrice.AutoSize = true;
            this.lblPrice.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblPrice.ForeColor = System.Drawing.Color.FromArgb(0, 137, 123);
            this.lblPrice.Location = new System.Drawing.Point(22, 308);
            this.lblPrice.Text = "500 EGP / night";

            this.lblMeta.AutoSize = true;
            this.lblMeta.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblMeta.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblMeta.Location = new System.Drawing.Point(22, 336);
            this.lblMeta.Text = "Floor 1 | Capacity: 1";

            this.lblDesc.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblDesc.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblDesc.Location = new System.Drawing.Point(22, 364);
            this.lblDesc.Size = new System.Drawing.Size(476, 38);

            this.lblFeatures.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblFeatures.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblFeatures.Location = new System.Drawing.Point(22, 404);
            this.lblFeatures.Size = new System.Drawing.Size(476, 26);

            this.lblStatusBadge.AutoSize = true;
            this.lblStatusBadge.BackColor = System.Drawing.Color.FromArgb(46, 125, 50);
            this.lblStatusBadge.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblStatusBadge.ForeColor = System.Drawing.Color.White;
            this.lblStatusBadge.Location = new System.Drawing.Point(22, 440);
            this.lblStatusBadge.Padding = new System.Windows.Forms.Padding(8, 4, 8, 4);
            this.lblStatusBadge.Text = "Available";

            this.btnBookNow.BackColor = System.Drawing.Color.FromArgb(0, 137, 123);
            this.btnBookNow.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBookNow.FlatAppearance.BorderSize = 0;
            this.btnBookNow.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBookNow.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnBookNow.ForeColor = System.Drawing.Color.White;
            this.btnBookNow.Location = new System.Drawing.Point(246, 482);
            this.btnBookNow.Size = new System.Drawing.Size(150, 40);
            this.btnBookNow.Text = "Book This Room";
            this.btnBookNow.UseVisualStyleBackColor = false;
            this.btnBookNow.Click += new System.EventHandler(this.btnBookNow_Click);

            this.btnClose.BackColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.btnClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Location = new System.Drawing.Point(408, 482);
            this.btnClose.Size = new System.Drawing.Size(90, 40);
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);

            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(520, 540);
            this.Controls.Add(this.picRoom);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblPrice);
            this.Controls.Add(this.lblMeta);
            this.Controls.Add(this.lblDesc);
            this.Controls.Add(this.lblFeatures);
            this.Controls.Add(this.lblStatusBadge);
            this.Controls.Add(this.btnBookNow);
            this.Controls.Add(this.btnClose);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "RoomDetailsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Room Details";
            ((System.ComponentModel.ISupportInitialize)(this.picRoom)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.PictureBox picRoom;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.Label lblMeta;
        private System.Windows.Forms.Label lblDesc;
        private System.Windows.Forms.Label lblFeatures;
        private System.Windows.Forms.Label lblStatusBadge;
        private System.Windows.Forms.Button btnBookNow;
        private System.Windows.Forms.Button btnClose;
    }
}
