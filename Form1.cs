using System;
using System.Drawing;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class MainForm : Form
    {
        private bool isLocked = false;
        private System.Windows.Forms.Timer unlockTimer;
        private int remainingSeconds = 60;

        public MainForm()
        {
            InitializeComponent();

            unlockTimer = new System.Windows.Forms.Timer();
            unlockTimer.Interval = 1000;
            unlockTimer.Tick += UnlockTimer_Tick;

            UpdateInterface();
        }

        private void btnLock_Click(object sender, EventArgs e)
        {
            if (isLocked)
                UnlockKeyboard();
            else
                LockKeyboard();
        }

        private void LockKeyboard()
        {
            isLocked = true;
            remainingSeconds = 60;

            KeyboardHook.Start();
            unlockTimer.Start();

            UpdateInterface();
        }

        private void UnlockKeyboard()
        {
            isLocked = false;

            KeyboardHook.Stop();
            unlockTimer.Stop();
            remainingSeconds = 60;

            UpdateInterface();
        }

        private void UnlockTimer_Tick(object sender, EventArgs e)
        {
            remainingSeconds--;

            if (remainingSeconds <= 0)
            {
                UnlockKeyboard();
                return;
            }

            UpdateInterface();
        }

        private void UpdateInterface()
        {
            if (isLocked)
            {
                lblStatus.Text = "KEYBOARD LOCKED";
                lblStatus.ForeColor = Color.FromArgb(255, 190, 90);
                lblStatusDot.ForeColor = Color.FromArgb(255, 190, 90);
                lblDescription.Text = "Keyboard input is temporarily disabled.";
                lblTimer.Text = "Automatic unlock in " +
                    remainingSeconds.ToString("00") + " seconds";
                btnLock.Text = "Unlock keyboard";
                btnLock.BackColor = Color.FromArgb(255, 190, 90);
                btnLock.ForeColor = Color.FromArgb(25, 28, 36);
            }
            else 
            {
                lblStatus.Text = "READY";
                lblStatus.ForeColor = Color.FromArgb(112, 220, 164);
                lblStatusDot.ForeColor = Color.FromArgb(112, 220, 164);
                lblDescription.Text = "Lock your keyboard while you clean it.";
                lblTimer.Text = "The keyboard unlocks automatically after 60 seconds.";
                btnLock.Text = "Lock keyboard";
                btnLock.BackColor = Color.FromArgb(104, 126, 255);
                btnLock.ForeColor = Color.White;
            }
        }

        private void lblTitle_Click(object sender, EventArgs e)
        {
            // No action needed.
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            KeyboardHook.Stop();

            if (unlockTimer != null)
            {
                unlockTimer.Stop();
                unlockTimer.Dispose();
            }

            base.OnFormClosing(e);
        }
    }
}