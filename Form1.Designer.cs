using System.Drawing;
using System.Windows.Forms;

namespace WinFormsApp1
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.mainPanel = new Panel();
            this.lblBrand = new Label();
            this.lblTitle = new Label();
            this.lblSubtitle = new Label();
            this.cardPanel = new Panel();
            this.lblStatusDot = new Label();
            this.lblStatus = new Label();
            this.lblDescription = new Label();
            this.btnLock = new Button();
            this.lblTimer = new Label();
            this.lblFooter = new Label();

            this.mainPanel.SuspendLayout();
            this.cardPanel.SuspendLayout();
            this.SuspendLayout();

            // mainPanel
            this.mainPanel.BackColor = Color.FromArgb(19, 22, 30);
            this.mainPanel.Controls.Add(this.lblFooter);
            this.mainPanel.Controls.Add(this.cardPanel);
            this.mainPanel.Controls.Add(this.lblSubtitle);
            this.mainPanel.Controls.Add(this.lblTitle);
            this.mainPanel.Controls.Add(this.lblBrand);
            this.mainPanel.Dock = DockStyle.Fill;
            this.mainPanel.Name = "mainPanel";
            this.mainPanel.TabIndex = 0;

            // lblBrand
            this.lblBrand.AutoSize = true;
            this.lblBrand.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblBrand.ForeColor = Color.FromArgb(145, 155, 180);
            this.lblBrand.Location = new Point(38, 27);
            this.lblBrand.Name = "lblBrand";
            this.lblBrand.TabIndex = 0;
            this.lblBrand.Text = "KEYBOARD  /  UTILITY";

            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new Font("Segoe UI", 25F, FontStyle.Bold);
            this.lblTitle.ForeColor = Color.FromArgb(245, 247, 252);
            this.lblTitle.Location = new Point(34, 65);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "Keyboard Cleaner";
            this.lblTitle.Click += new System.EventHandler(this.lblTitle_Click);

            // lblSubtitle
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            this.lblSubtitle.ForeColor = Color.FromArgb(155, 163, 183);
            this.lblSubtitle.Location = new Point(39, 119);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.TabIndex = 2;
            this.lblSubtitle.Text = "A little peace and quiet for your keyboard.";

            // cardPanel
            this.cardPanel.BackColor = Color.FromArgb(31, 36, 48);
            this.cardPanel.Controls.Add(this.lblTimer);
            this.cardPanel.Controls.Add(this.btnLock);
            this.cardPanel.Controls.Add(this.lblDescription);
            this.cardPanel.Controls.Add(this.lblStatus);
            this.cardPanel.Controls.Add(this.lblStatusDot);
            this.cardPanel.Location = new Point(39, 165);
            this.cardPanel.Name = "cardPanel";
            this.cardPanel.Size = new Size(542, 190);
            this.cardPanel.TabIndex = 3;

            // lblStatusDot
            this.lblStatusDot.AutoSize = true;
            this.lblStatusDot.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            this.lblStatusDot.ForeColor = Color.FromArgb(112, 220, 164);
            this.lblStatusDot.Location = new Point(27, 20);
            this.lblStatusDot.Name = "lblStatusDot";
            this.lblStatusDot.TabIndex = 0;
            this.lblStatusDot.Text = "●";

            // lblStatus
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.lblStatus.ForeColor = Color.FromArgb(112, 220, 164);
            this.lblStatus.Location = new Point(51, 26);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.TabIndex = 1;
            this.lblStatus.Text = "READY";

            // lblDescription
            this.lblDescription.AutoSize = true;
            this.lblDescription.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            this.lblDescription.ForeColor = Color.FromArgb(231, 234, 242);
            this.lblDescription.Location = new Point(30, 63);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.TabIndex = 2;
            this.lblDescription.Text = "Lock your keyboard while you clean it.";

            // btnLock
            this.btnLock.BackColor = Color.FromArgb(104, 126, 255);
            this.btnLock.Cursor = Cursors.Hand;
            this.btnLock.FlatAppearance.BorderSize = 0;
            this.btnLock.FlatStyle = FlatStyle.Flat;
            this.btnLock.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnLock.ForeColor = Color.White;
            this.btnLock.Location = new Point(30, 101);
            this.btnLock.Name = "btnLock";
            this.btnLock.Size = new Size(482, 43);
            this.btnLock.TabIndex = 3;
            this.btnLock.Text = "Lock keyboard";
            this.btnLock.UseVisualStyleBackColor = false;
            this.btnLock.Click += new System.EventHandler(this.btnLock_Click);

            // lblTimer
            this.lblTimer.AutoSize = true;
            this.lblTimer.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular);
            this.lblTimer.ForeColor = Color.FromArgb(151, 160, 181);
            this.lblTimer.Location = new Point(30, 155);
            this.lblTimer.Name = "lblTimer";
            this.lblTimer.TabIndex = 4;
            this.lblTimer.Text = "The keyboard unlocks automatically after 60 seconds.";

            // lblFooter
            this.lblFooter.AutoSize = true;
            this.lblFooter.Font = new Font("Segoe UI", 8F, FontStyle.Regular);
            this.lblFooter.ForeColor = Color.FromArgb(105, 114, 137);
            this.lblFooter.Location = new Point(40, 378);
            this.lblFooter.Name = "lblFooter";
            this.lblFooter.TabIndex = 4;
            this.lblFooter.Text = "Keep it clean. Keep it simple.";

            // MainForm
            this.AutoScaleDimensions = new SizeF(7F, 15F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.BackColor = Color.FromArgb(19, 22, 30);
            this.ClientSize = new Size(620, 430);
            this.Controls.Add(this.mainPanel);
            this.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "MainForm";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Keyboard Cleaner";

            this.mainPanel.ResumeLayout(false);
            this.mainPanel.PerformLayout();
            this.cardPanel.ResumeLayout(false);
            this.cardPanel.PerformLayout();
            this.ResumeLayout(false);
        }

        private Panel mainPanel;
        private Label lblBrand;
        private Label lblTitle;
        private Label lblSubtitle;
        private Panel cardPanel;
        private Label lblStatusDot;
        private Label lblStatus;
        private Label lblDescription;
        private Button btnLock;
        private Label lblTimer;
        private Label lblFooter;
    }
}