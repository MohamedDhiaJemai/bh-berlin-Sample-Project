using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

using whCcTalkCommunication;

namespace CcTalkDevices
{
    public partial class AntiPinForm : CcTalkDevices.CashDeviceForm
    {
        public AntiPinForm(whCcTalkComm lnkdev, USBSelConfig cconf, FrmMain mainfrm, int no)
        {
            InitializeComponent();
            CurrAntiPin = new whAntiPinComm();
            CurrAntiPin.Port = lnkdev.Port;
            CurrAntiPin.Address = lnkdev.Address;
            CurrAntiPin.ChecksumType = lnkdev.ChecksumType;
            CurrAntiPin.EncryptionMode = lnkdev.EncryptionMode;
            CurrAntiPin.InitPINCode(lnkdev.GetPINCode());
            CurrAntiPin.CcTalkReceiveTimeout = lnkdev.CcTalkReceiveTimeout;
            CurrAntiPin.MdbReceiveTimeout = lnkdev.MdbReceiveTimeout;
            CurrConfig = cconf;
            mfrm = mainfrm;
            Category = whCcTalkCategory.AntiPinSystem;
        }
        AntiPinForm()
        {
            if (CurrAntiPin.IsOpen) CurrAntiPin.CloseComm();
        }


        // Private variables
        private FrmMain mfrm;
        private whAntiPinComm CurrAntiPin;
        private bool showing = false;
        private bool bttnsstate = false;
        private USBSelConfig CurrConfig;
        private long pollcnt = 0;

        // Private Methods
        private void SetStatus(CashDeviceStates newst)
        {
            CashDeviceStates oldst;
            oldst = currstate;
            currstate = newst;
            if (currstate != oldst) mfrm.ShowDevicesStates();
        }
        private void ClearPollDisplay()
        {
            tbStatus.Text = "";
            tbError.Text = "";
        }
        private void ShowPolledStatus(whAntiPinStatusFlags statusflags, whAntiPinErrorCode errorcode)
        {
            tbStatus.Text = statusflags.ToString();
            tbError.Text = errorcode.ToString();
        }
        private void ShowAntiPinStatus()
        {
            if (CurrAntiPin.IsOpen)
            {
                sbStatus.Text = "Open";
                btnOpenClose.Text = "Close Anti-Pin";
            }
            else
            {
                sbStatus.Text = "Closed";
                btnOpenClose.Text = "Open Anti-Pin";
            }
        }

        private void ShowCommStatus()
        {
            sbLastError.Text = CurrAntiPin.LastError.ToString();
        }
        private void OpenClose()
        {
            if (CurrAntiPin.IsOpen)
            {
                StopPoll();
                CurrAntiPin.CloseComm();
                ClearDisplay();
                ClearPollDisplay();
                if (CurrAntiPin.LastError == whCcTalkErrors.Ok)
                {
                    SetStatus(CashDeviceStates.Closed);
                }
                else
                {
                    SetStatus(CashDeviceStates.Failure);
                }
            }
            else
            {
                CurrAntiPin.OpenComm();
                CurrAntiPin.ResetDevice(100);
                if (CurrAntiPin.LastError == whCcTalkErrors.Ok)
                {
                    SetStatus(CashDeviceStates.Open);
                }
                else
                {
                    SetStatus(CashDeviceStates.Failure);
                }
            }
        }
        private void StopPoll()
        {
            tmrPoll.Enabled = false;
            btnPoll.Text = "Start Poll";
            sbPollAct.BackColor = SystemColors.Control;
            if (CurrAntiPin.LastError == whCcTalkErrors.Ok)
            {
                SetStatus(CashDeviceStates.Open);
            }
            else
            {
                SetStatus(CashDeviceStates.Failure);
            }
            ClearPollDisplay();
        }
        private void StartPoll()
        {
            tmrPoll.Enabled = true;
            btnPoll.Text = "Stop Poll";
            SetStatus(CashDeviceStates.Polling);
        }
        private void ClearDisplay()
        {
            tbManufacturer.Text = "";
            tbProductCode.Text = "";
            tbVersion.Text = "";
            tbSerial.Text = "";
            sbLastError.Text = "";
            sbLastPoll.Text = "";
            Update();
        }
        private void ReadAntiPin()
        {
            whCoinValue[] sccoins = new whCoinValue[16];

            ClearDisplay();
            // Read selector data
            showing = true;
            tbManufacturer.Text = CurrAntiPin.Manufacturer;
            tbProductCode.Text = CurrAntiPin.ProductCode;
            tbVersion.Text = CurrAntiPin.SoftwareRevision;
            tbSerial.Text = string.Format("{0:d8}", CurrAntiPin.SerialNumber);
            showing = false;

            ShowCommStatus();
        }
        private void EnableButtons(bool status)
        {
            btnQuit.Enabled = status;
            btnOpenClose.Enabled = status;
            btnRead.Enabled = status && CurrAntiPin.IsOpen;
            btnPoll.Enabled = status && CurrAntiPin.IsOpen;

            btnModeAutomatic.Enabled = status && CurrAntiPin.IsOpen;
            btnModeStandard.Enabled = status && CurrAntiPin.IsOpen;
            btnOpen.Enabled = status && CurrAntiPin.IsOpen;
            btnClose.Enabled = status && CurrAntiPin.IsOpen;

            if (status)
            {
                Cursor.Current = Cursors.Arrow;
            }
            else
            {
                Cursor.Current = Cursors.WaitCursor;
            }
            bttnsstate = status;
        }

        // Events
        private void AntiPinForm_Load(object sender, EventArgs e)
        {
            Text = "Anti-Pin " + ", Address " + CurrAntiPin.Address.ToString();
            CurrConfig.LoadWinPos(this, this.Text, false);
            EnableButtons(true);
            ShowAntiPinStatus();
            ClearDisplay();
        }
        private void AntiPinForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            e.Cancel = true;
            if (btnQuit.Enabled)
            {
                CurrConfig.SaveWinPos(this, this.Text);
                Visible = false; ;
            }
        }

        private void btnQuit_Click(object sender, EventArgs e)
        {
            Close();
        }
        private void btnOpenClose_Click(object sender, EventArgs e)
        {
            EnableButtons(false);
            OpenClose();
            ShowAntiPinStatus();
            ShowCommStatus();
            EnableButtons(true);
        }
        private void btnRead_Click(object sender, EventArgs e)
        {
            EnableButtons(false);
            ReadAntiPin();
            ShowCommStatus();
            EnableButtons(true);
        }
        private void btnPoll_Click(object sender, EventArgs e)
        {
            EnableButtons(false);
            if (tmrPoll.Enabled) StopPoll(); else StartPoll();
            EnableButtons(true);
        }

        private void btnModeStandard_Click(object sender, EventArgs e)
        {
            EnableButtons(false);
            CurrAntiPin.SetMode(whAntiPinMode.Standard);
            sbLastError.Text = CurrAntiPin.LastError.ToString();
            EnableButtons(true);
        }
        private void btnModeAutomatic_Click(object sender, EventArgs e)
        {
            EnableButtons(false);
            CurrAntiPin.SetMode(whAntiPinMode.Automatic);
            sbLastError.Text = CurrAntiPin.LastError.ToString();
            EnableButtons(true);
        }
        private void btnOpen_Click(object sender, EventArgs e)
        {
            EnableButtons(false);
            CurrAntiPin.AcceptCoin(whAntiPinAcceptCommand.Open);
            sbLastError.Text = CurrAntiPin.LastError.ToString();
            EnableButtons(true);
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            EnableButtons(false);
            CurrAntiPin.AcceptCoin(whAntiPinAcceptCommand.Close);
            sbLastError.Text = CurrAntiPin.LastError.ToString();
            EnableButtons(true);
        }

        private void tmrPoll_Tick(object sender, EventArgs e)
        {
            whAntiPinStatusFlags statusflags = whAntiPinStatusFlags.Nothing;
            whAntiPinErrorCode errorcode = whAntiPinErrorCode.None;
            whCcTalkErrors cres = whCcTalkErrors.Ok;

            tmrPoll.Enabled = false;

            // Show polling activity
            pollcnt++;
            if ((pollcnt % 2) == 0)
            {
                if (CurrAntiPin.LastError == whCcTalkErrors.Ok)
                    sbPollAct.BackColor = Color.Green;
                else sbPollAct.BackColor = Color.Red;
            }
            else
            {
                sbPollAct.BackColor = SystemColors.Control;
            }

            if (CurrAntiPin.IsOpen)
            {
                if (cres == whCcTalkErrors.Ok)
                {
                    cres = CurrAntiPin.GetStatus(ref statusflags);
                }
                if (cres == whCcTalkErrors.Ok)
                {
                    cres = CurrAntiPin.RequestErrorCode(ref errorcode);
                }

                if (cres == whCcTalkErrors.Ok)
                {
                    ShowPolledStatus(statusflags, errorcode);
                }
                else
                {
                    ClearDisplay();
                }

                sbLastError.Text = CurrAntiPin.LastError.ToString(); 
            }
            else
            {
                ClearDisplay();
                sbLastError.Text = "";
            }

            tmrPoll.Enabled = true;
            EnableButtons(bttnsstate);
        }
    }
}

