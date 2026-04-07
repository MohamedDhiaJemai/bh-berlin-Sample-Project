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
    public partial class FeederForm : CcTalkDevices.CashDeviceForm
    {
        public FeederForm(whCcTalkComm lnkdev, USBSelConfig cconf, FrmMain mainfrm, int no)
        {
            InitializeComponent();
            CurrFeeder = new whCoinFeederComm();
            CurrFeeder.Port = lnkdev.Port;
            CurrFeeder.Address = lnkdev.Address;
            CurrFeeder.ChecksumType = lnkdev.ChecksumType;
            CurrFeeder.EncryptionMode = lnkdev.EncryptionMode;
            CurrFeeder.InitPINCode(lnkdev.GetPINCode());
            CurrFeeder.CcTalkReceiveTimeout = lnkdev.CcTalkReceiveTimeout;
            CurrFeeder.MdbReceiveTimeout = lnkdev.MdbReceiveTimeout;
            CurrConfig = cconf;
            FdrNo = no;
            mfrm = mainfrm;
            Category = whCcTalkCategory.CoinFeeder;
        }
        ~FeederForm()
        {
            if (CurrFeeder.IsOpen) CurrFeeder.CloseComm();
        }

        public bool CanSynchronise = true;

        // Private variables
        private FrmMain mfrm;
        private whCoinFeederComm CurrFeeder;
        private USBSelConfig CurrConfig;
        private int FdrNo;
        private long pollcnt = 0;
        private int remaining = 0;
        private bool accvalid = false;
        private bool bttnsstate = false;
        private bool showing = false;
        private bool synchronise = false;
        private bool ejectall = false;

        // Handle Coin Event
        public bool NextSelectorCoin(whSelPollResponse resp)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new whCoinNotification(NextSelectorCoin), new object[] { resp });
            }
            else if (resp.CoinInserted)
            {
                if (CurrFeeder.IsOpen && synchronise)
                {
                    if (ejectall)
                    {
                        CurrFeeder.EjectCoins(1);
                    }
                    else if (remaining > 0)
                    {
                        CurrFeeder.EjectCoins(1);
                        remaining--;
                    }
                }
            }
            return true;
        }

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
        }
        private void ShowPayStatus()
        {
            if (CurrFeeder.IsOpen)
            {
                sbStatus.Text = "Open";
                btnOpenClose.Text = "Close Feeder";
            }
            else
            {
                sbStatus.Text = "Closed";
                btnOpenClose.Text = "Open Feeder";
            }
        }
        private void ShowCommStatus()
        {
            sbLastError.Text = CurrFeeder.LastError.ToString();
        }
        private void OpenClose()
        {
            if (CurrFeeder.IsOpen)
            {
                StopPoll();
                CurrFeeder.CloseComm();
                ClearDisplay();
                ClearPollDisplay();
                if (CurrFeeder.LastError == whCcTalkErrors.Ok)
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
                CurrFeeder.OpenComm();
                CurrFeeder.ResetDevice(100);
                if (CurrFeeder.LastError == whCcTalkErrors.Ok)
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
            pollcnt = 0;
            if (CurrFeeder.LastError == whCcTalkErrors.Ok)
                SetStatus(CashDeviceStates.Open);
            else SetStatus(CashDeviceStates.Failure);
            ClearPollDisplay();
        }
        private void StartPoll()
        {
            tmrPoll.Enabled = true;
            btnPoll.Text = "Stop Poll";
            SetStatus(CashDeviceStates.Polling);
            pollcnt = 0;
        }
        private void ClearDisplay()
        {
            tbManufacturer.Text = "";
            tbProductCode.Text = "";
            tbVersion.Text = "";
            tbSerial.Text = "";
            sbLastError.Text = "";
            sbLastPoll.Text = "";
            tbFeederStatus.Text = "";
            tbFeederStatusFlags.Text = "";
            tbFeederErrorFlags.Text = "";
            tbCapStatus.Text = "";
            accvalid = false;
            Update();
        }
        private void ReadFeeder()
        {
            whCoinValue[] sccoins = new whCoinValue[16];

            ClearDisplay();
            // Read selector data
            showing = true;
            tbManufacturer.Text = CurrFeeder.Manufacturer;
            tbProductCode.Text = CurrFeeder.ProductCode;
            tbVersion.Text = CurrFeeder.SoftwareRevision;
            tbSerial.Text = string.Format("{0:d8}", CurrFeeder.SerialNumber);
            chkInhibit.Checked = CurrFeeder.MasterInhibit;
            showing = false;

            ShowCommStatus();
            accvalid = CurrFeeder.LastError == whCcTalkErrors.Ok;
        }
        private void EnableButtons(bool status)
        {
            btnQuit.Enabled = status;
            btnOpenClose.Enabled = status;
            btnRead.Enabled = status && CurrFeeder.IsOpen;
            btnPoll.Enabled = status && CurrFeeder.IsOpen;
            btnEjectCoins.Enabled = status && CurrFeeder.IsOpen;
            btnForwardMove.Enabled = status && CurrFeeder.IsOpen;
            btnCapControl.Enabled = status && CurrFeeder.IsOpen;
            btnMotorReject.Enabled = status && CurrFeeder.IsOpen;
            btnSolenoidOn.Enabled = status && CurrFeeder.IsOpen;

            chkInhibit.Enabled = status && CurrFeeder.IsOpen;
            chkSynchronise.Enabled = status && CanSynchronise;
            //if (chkSynchronise.Enabled) synchronise = false;

            cbxCapCommand.Enabled = status;

            btnForwardMove.Enabled = status && CurrFeeder.IsOpen;
            btnReverseMove.Enabled = status && CurrFeeder.IsOpen;
            btnSolenoidOn.Enabled = status && CurrFeeder.IsOpen;
            btnSolenoidOff.Enabled = status && CurrFeeder.IsOpen;
            nudNumberOfCoins.Enabled = status && CurrFeeder.IsOpen;

            if (status) Cursor.Current = Cursors.Arrow;
            else Cursor.Current = Cursors.WaitCursor;
            bttnsstate = status;
        }

        // Events
        private void FeederForm_Load(object sender, EventArgs e)
        {
            Text = "Feeder " + string.Format("{0:d}", FdrNo) + ", Address " + CurrFeeder.Address.ToString();
            CurrConfig.LoadWinPos(this, this.Text, false);
            cbxCapCommand.SelectedIndex = 0;
            EnableButtons(true);
            ShowPayStatus();
            ClearDisplay();
        }
        private void FeederForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            e.Cancel = true;
            if (btnQuit.Enabled)
            {
                CurrConfig.SaveWinPos(this, this.Text);
                Visible = false; ;
            }
        }

        private void FeederForm_VisibleChanged(object sender, EventArgs e)
        {

        }

        private void btnQuit_Click(object sender, EventArgs e)
        {
            Close();
        }
        private void btnOpenClose_Click(object sender, EventArgs e)
        {
            EnableButtons(false);
            OpenClose();
            ShowPayStatus();
            ShowCommStatus();
            EnableButtons(true);
        }
        private void btnRead_Click(object sender, EventArgs e)
        {
            EnableButtons(false);
            ReadFeeder();
            ShowCommStatus();
            EnableButtons(true);
        }
        private void btnPoll_Click(object sender, EventArgs e)
        {
            EnableButtons(false);
            if (tmrPoll.Enabled) StopPoll(); else StartPoll();
            EnableButtons(true);
        }
        private void tmrPoll_Tick(object sender, EventArgs e)
        {
            tmrPoll.Enabled = false;
            pollcnt++;

            whCoinFeederPollStatus pollstatus = new whCoinFeederPollStatus();

            // Show polling activity
            if ((pollcnt % 2) == 0)
            {
                if (CurrFeeder.LastError == whCcTalkErrors.Ok)
                    sbPollAct.BackColor = Color.Green;
                else sbPollAct.BackColor = Color.Red;
            }
            else
            {
                sbPollAct.BackColor = SystemColors.Control;
            }

            // Poll feeder and cap status
            CurrFeeder.PollFeeder(ref pollstatus);
            ShowCommStatus();
            if (CurrFeeder.LastError != whCcTalkErrors.Ok)
            {
                SetStatus(CashDeviceStates.Failure);
            }
            else
            {
                tbFeederStatus.Text = pollstatus.Status.ToString();
                tbFeederStatusFlags.Text = pollstatus.StatusFlags.ToString();
                tbFeederErrorFlags.Text = pollstatus.ErrorFlags.ToString();
                tbCapStatus.Text = pollstatus.CapStatus.ToString();
                SetStatus(CashDeviceStates.Polling);
            }
            tmrPoll.Enabled = true;
            EnableButtons(bttnsstate);
        }

        private void btnMotorReject_Click(object sender, EventArgs e)
        {
            EnableButtons(false);
            CurrFeeder.StartMotorReject();
            EnableButtons(true);
        }
        private void btnCapControl_Click(object sender, EventArgs e)
        {
            EnableButtons(false);
            whCapStatus capststatus;
            switch (cbxCapCommand.SelectedIndex)
            {
                case 0: CurrFeeder.CapControl(whCapCommand.Open, out capststatus); break;
                case 1: CurrFeeder.CapControl(whCapCommand.Close, out capststatus); break;
                case 2: CurrFeeder.CapControl(whCapCommand.Clean, out capststatus); break;
                case 3: CurrFeeder.CapControl(whCapCommand.FindPos, out capststatus); break;
                case 4: CurrFeeder.CapControl(whCapCommand.Reset, out capststatus); break;
            }
            EnableButtons(true);
        }

        private void btnSolenoidOn_Click(object sender, EventArgs e)
        {
            EnableButtons(false);
            CurrFeeder.SetSolenoid(whSolenoidSetting.Active);  
            EnableButtons(true);
        }
        private void btnSolenoidOff_Click(object sender, EventArgs e)
        {
            EnableButtons(false);
            CurrFeeder.SetSolenoid(whSolenoidSetting.Inactive);
            EnableButtons(true);
        }

        private void btnForwardMove_Click(object sender, EventArgs e)
        {
            EnableButtons(false);
            CurrFeeder.ForcedMove(whCoinFeederMove.Forward);
            EnableButtons(true);
        }
        private void btnReverseMove_Click(object sender, EventArgs e)
        {
            EnableButtons(false);
            CurrFeeder.ForcedMove(whCoinFeederMove.Reverse);
            EnableButtons(true);
        }

        private void btnEjectCoins_Click(object sender, EventArgs e)
        {
            EnableButtons(false);
            CurrFeeder.MasterInhibit = false;
            ejectall = false;

            if (synchronise)
            {
                CurrFeeder.EjectCoins(1);
                remaining = (int)nudNumberOfCoins.Value - 1;
            }
            else
            {
                CurrFeeder.EjectCoins((int)nudNumberOfCoins.Value);
            }
            EnableButtons(true);
        }

        private void chkInhibit_CheckedChanged(object sender, EventArgs e)
        {
            if (!showing) CurrFeeder.MasterInhibit = chkInhibit.Checked;
        }

        private void chkSynchronise_CheckedChanged(object sender, EventArgs e)
        {
            synchronise = chkSynchronise.Checked;
        }

    }
}

