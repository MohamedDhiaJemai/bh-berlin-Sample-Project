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
    public partial class SmartHopperForm : CcTalkDevices.CashDeviceForm
    {
        public SmartHopperForm(whCcTalkComm lnkdev, USBSelConfig cconf, FrmMain mainfrm, int no)
        {
            InitializeComponent();
            CurrSmart = new whSmartHopperComm();
            CurrSmart.Port = lnkdev.Port;
            CurrSmart.Address = lnkdev.Address;
            CurrSmart.ChecksumType = lnkdev.ChecksumType;
            CurrSmart.EncryptionMode = lnkdev.EncryptionMode;
            CurrSmart.InitPINCode(lnkdev.GetPINCode());
            CurrConfig = cconf;
            PayNo = no;
            mfrm = mainfrm;
            Category = whCcTalkCategory.PayOut;
            #region Get controls into arrays
            tbValues = new TextBox[16];
            tbValues[00] = tbValue00;
            tbValues[01] = tbValue01;
            tbValues[02] = tbValue02;
            tbValues[03] = tbValue03;
            tbValues[04] = tbValue04;
            tbValues[05] = tbValue05;
            tbValues[06] = tbValue06;
            tbValues[07] = tbValue07;
            tbValues[08] = tbValue08;
            tbValues[09] = tbValue09;
            tbValues[10] = tbValue10;
            tbValues[11] = tbValue11;
            tbValues[12] = tbValue12;
            tbValues[13] = tbValue13;
            tbValues[14] = tbValue14;
            tbValues[15] = tbValue15;
            tbCurrencies = new TextBox[16];
            tbCurrencies[00] = tbCurrency00;
            tbCurrencies[01] = tbCurrency01;
            tbCurrencies[02] = tbCurrency02;
            tbCurrencies[03] = tbCurrency03;
            tbCurrencies[04] = tbCurrency04;
            tbCurrencies[05] = tbCurrency05;
            tbCurrencies[06] = tbCurrency06;
            tbCurrencies[07] = tbCurrency07;
            tbCurrencies[08] = tbCurrency08;
            tbCurrencies[09] = tbCurrency09;
            tbCurrencies[10] = tbCurrency10;
            tbCurrencies[11] = tbCurrency11;
            tbCurrencies[12] = tbCurrency12;
            tbCurrencies[13] = tbCurrency13;
            tbCurrencies[14] = tbCurrency14;
            tbCurrencies[15] = tbCurrency15;
            tbAmounts = new TextBox[16];
            tbAmounts[00] = tbAmount00;
            tbAmounts[01] = tbAmount01;
            tbAmounts[02] = tbAmount02;
            tbAmounts[03] = tbAmount03;
            tbAmounts[04] = tbAmount04;
            tbAmounts[05] = tbAmount05;
            tbAmounts[06] = tbAmount06;
            tbAmounts[07] = tbAmount07;
            tbAmounts[08] = tbAmount08;
            tbAmounts[09] = tbAmount09;
            tbAmounts[10] = tbAmount10;
            tbAmounts[11] = tbAmount11;
            tbAmounts[12] = tbAmount12;
            tbAmounts[13] = tbAmount13;
            tbAmounts[14] = tbAmount14;
            tbAmounts[15] = tbAmount15;
            chkCashBoxes = new CheckBox[16];
            chkCashBoxes[00] = chkCashBox00;
            chkCashBoxes[01] = chkCashBox01;
            chkCashBoxes[02] = chkCashBox02;
            chkCashBoxes[03] = chkCashBox03;
            chkCashBoxes[04] = chkCashBox04;
            chkCashBoxes[05] = chkCashBox05;
            chkCashBoxes[06] = chkCashBox06;
            chkCashBoxes[07] = chkCashBox07;
            chkCashBoxes[08] = chkCashBox08;
            chkCashBoxes[09] = chkCashBox09;
            chkCashBoxes[10] = chkCashBox10;
            chkCashBoxes[11] = chkCashBox11;
            chkCashBoxes[12] = chkCashBox12;
            chkCashBoxes[13] = chkCashBox13;
            chkCashBoxes[14] = chkCashBox14;
            chkCashBoxes[15] = chkCashBox15;
            #endregion
        }
        ~SmartHopperForm()
        {
            if (CurrSmart.IsOpen) CurrSmart.CloseComm();
        }

        // Private variables
        private FrmMain mfrm;
        private whSmartHopperComm CurrSmart;
        private USBSelConfig CurrConfig;
        private int PayNo;
        private long pollcnt = 0;
        private bool accvalid = false;
        private bool showing;
        private TextBox[] tbValues, tbCurrencies, tbAmounts;
        private CheckBox[] chkCashBoxes;
        private whCoinValue[] CoinValues = new whCoinValue[16];
        // Selector Coins
        private whCoinValue[] HopperCoinValues = new whCoinValue[16];
        private int[] HopperCoinAmounts = new int[16];
        private bool[] HopperCoinCashBox = new bool[16];
 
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
            if (CurrSmart.IsOpen)
            {
                sbStatus.Text = "Open";
                btnOpenClose.Text = "Close Hopper";
            }
            else
            {
                sbStatus.Text = "Closed";
                btnOpenClose.Text = "Open Hopper";
            }
        }
        private void ShowCommStatus()
        {
            sbLastError.Text = CurrSmart.LastError.ToString();
        }
        private void OpenClose()
        {
            if (CurrSmart.IsOpen)
            {
                StopPoll();
                CurrSmart.CloseComm();
                ClearDisplay();
                ClearPollDisplay();
                if (CurrSmart.LastError == whCcTalkErrors.Ok)
                    SetStatus(CashDeviceStates.Closed);
                else SetStatus(CashDeviceStates.Failure);
            }
            else
            {
                CurrSmart.OpenComm();
                CurrSmart.ResetDevice(100);
                if (CurrSmart.LastError == whCcTalkErrors.Ok)
                    SetStatus(CashDeviceStates.Open);
                else SetStatus(CashDeviceStates.Failure);
            }
        }
        private void StopPoll()
        {
            tmrPoll.Enabled = false;
            btnPoll.Text = "Start Poll";
            sbPollAct.BackColor = SystemColors.Control;
            pollcnt = 0;
            if (CurrSmart.LastError == whCcTalkErrors.Ok)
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
            for (int i = 0; i < 16; i++) tbValues[i].Text = "";
            sbLastError.Text = "";
            sbLastPoll.Text = "";
            ClearPollDisplay();
            Update();
        }
        private void ReadHopper()
        {
            showing = true;
            ClearDisplay();
            tclHopper.SelectedTab = tpCoins;
            // Read selector data
            tbSerial.Text = string.Format("{0:d8}", CurrSmart.SerialNumber);
            tbManufacturer.Text = CurrSmart.Manufacturer;
            tbProductCode.Text = CurrSmart.ProductCode;
            tbVersion.Text = CurrSmart.SoftwareRevision;

            if (CurrSmart.LastError == whCcTalkErrors.Ok)
            {
                CurrSmart.GetHopperCoins(ref CoinValues);
                for (int i = 0; i < 16; i++)
                {
                    if (CoinValues[i].Value > 0.0001)
                    {
                        string fmtstr = "{0:f" + CoinValues[i].Decimals + "}";
                        tbValues[i].Text = string.Format(fmtstr, CoinValues[i].Value);
                        tbCurrencies[i].Text = CoinValues[i].ID;
                    }
                    else
                    {
                        tbValues[i].Text = "";
                        tbCurrencies[i].Text = "";
                    }
                }
            }

            ShowCommStatus();
            accvalid = CurrSmart.LastError == whCcTalkErrors.Ok;
            showing = false;
        }
        private void EnableButtons(bool status)
        {
            btnQuit.Enabled = status;
            btnOpenClose.Enabled = status;
            btnRead.Enabled = status && CurrSmart.IsOpen && !tmrPoll.Enabled;
            btnPoll.Enabled = status && CurrSmart.IsOpen;
            btnEmpty.Enabled = status && CurrSmart.IsOpen;
            btnReset.Enabled = status && CurrSmart.IsOpen;
            btnSetAmounts.Enabled = status && CurrSmart.IsOpen && !tmrPoll.Enabled;
            btnSetRouting.Enabled = status && CurrSmart.IsOpen && !tmrPoll.Enabled; 
            if (status) Cursor.Current = Cursors.Arrow;
            else Cursor.Current = Cursors.WaitCursor;
        }

        // Events
        private void HopperForm_Load(object sender, EventArgs e)
        {
            Text = "Smart Hopper " + string.Format("{0:d}", PayNo) + ", Address " + CurrSmart.Address.ToString();
            CurrConfig.LoadWinPos(this, this.Text, false);
            nudPollingRate.Value = tmrPoll.Interval;
            EnableButtons(true);
            ShowPayStatus();
            ClearDisplay();
        }
        private void HopperForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            e.Cancel = true;
            if (btnQuit.Enabled)
            {
                CurrConfig.SaveWinPos(this, this.Text);
                Visible = false; ;
            }
        }

        private void HopperForm_VisibleChanged(object sender, EventArgs e)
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
            ReadHopper();
            ShowCommStatus();
            EnableButtons(true);
        }
        private void btnPoll_Click(object sender, EventArgs e)
        {
            EnableButtons(false);
            if (tmrPoll.Enabled) StopPoll(); else StartPoll();
            EnableButtons(true);
        }
  
        private void btnReset_Click(object sender, EventArgs e)
        {
            EnableButtons(false);
            CurrSmart.ResetDevice(100);
            ShowCommStatus();
            EnableButtons(true);
        }
 
        private void tmrPoll_Tick(object sender, EventArgs e)
        {
            tmrPoll.Enabled = false;
            pollcnt++;

            // Show polling activity
            if ((pollcnt % 2) == 0)
            {
                if (CurrSmart.LastError == whCcTalkErrors.Ok)
                    sbPollAct.BackColor = Color.Green;
                else sbPollAct.BackColor = Color.Red;
            }
            else
            {
                sbPollAct.BackColor = SystemColors.Control;
            }

            if (CurrSmart.LastError != whCcTalkErrors.Ok)
            {
                ShowCommStatus();
                if (CurrSmart.LastError == whCcTalkErrors.Ok)
                    SetStatus(CashDeviceStates.Polling);
                else 
                    SetStatus(CashDeviceStates.Failure);
            }
            tmrPoll.Enabled = true;
        }

    }
}

