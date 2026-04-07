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
    public partial class ScaleForm : CcTalkDevices.CashDeviceForm
    {
        public ScaleForm(whCcTalkComm lnkdev, USBSelConfig cconf, FrmMain mainfrm, int no)
        {
            InitializeComponent();
            CurrScale = new whCoinScaleComm();
            CurrScale.Port = lnkdev.Port;
            CurrScale.Address = lnkdev.Address;
            CurrScale.ChecksumType = lnkdev.ChecksumType;
            CurrScale.EncryptionMode = lnkdev.EncryptionMode;
            CurrScale.InitPINCode(lnkdev.GetPINCode());
            CurrScale.CcTalkReceiveTimeout = lnkdev.CcTalkReceiveTimeout;
            CurrScale.MdbReceiveTimeout = lnkdev.MdbReceiveTimeout;
            CurrConfig = cconf;
            SclNo = no;
            mfrm = mainfrm;
            Category = whCcTalkCategory.CoinScale;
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
            Labels = new Label[16];
            Labels[00] = label001;
            Labels[01] = label002;
            Labels[02] = label003;
            Labels[03] = label004;
            Labels[04] = label005;
            Labels[05] = label006;
            Labels[06] = label007;
            Labels[07] = label008;
            Labels[08] = label009;
            Labels[09] = label010;
            Labels[10] = label011;
            Labels[11] = label012;
            Labels[12] = label013;
            Labels[13] = label014;
            Labels[14] = label015;
            Labels[15] = label016;
            #endregion
        }
        ~ScaleForm()
        {
            if (CurrScale.IsOpen) CurrScale.CloseComm();
        }

        // Private variables
        private FrmMain mfrm;
        private whCoinScaleComm CurrScale;
        private USBSelConfig CurrConfig;
        private int SclNo;
        private long pollcnt = 0;
        private bool accvalid = false;
        private bool bttnsstate = false;
        private TextBox[] tbValues, tbCurrencies;
        private Label[] Labels;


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
            if (CurrScale.IsOpen)
            {
                sbStatus.Text = "Open";
                btnOpenClose.Text = "Close Scale";
            }
            else
            {
                sbStatus.Text = "Closed";
                btnOpenClose.Text = "Open Scale";
            }
        }
        private void ShowCommStatus()
        {
            sbLastError.Text = CurrScale.LastError.ToString();
        }
        private void OpenClose()
        {
            if (CurrScale.IsOpen)
            {
                StopPoll();
                CurrScale.CloseComm();
                ClearDisplay();
                ClearPollDisplay();
                if (CurrScale.LastError == whCcTalkErrors.Ok)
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
                CurrScale.OpenComm();
                CurrScale.ResetDevice(100);
                if (CurrScale.LastError == whCcTalkErrors.Ok)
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
            if (CurrScale.LastError == whCcTalkErrors.Ok)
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
            tbCoinCount.Text = "";
            tbWeight.Text = "";
            sbLastError.Text = "";
            sbLastPoll.Text = "";
            accvalid = false;
            for (int i = 0; i < 16; i++)
            {
                tbValues[i].Text = "";
                tbCurrencies[i].Text = "";
            }
            Update();
        }
        private void ReadScale()
        {
            whCoinValue[] sccoins = new whCoinValue[16];
            int active = -1;

            ClearDisplay();
            // Read selector data
            tbManufacturer.Text = CurrScale.Manufacturer;
            tbProductCode.Text = CurrScale.ProductCode;
            tbVersion.Text = CurrScale.SoftwareRevision;
            tbSerial.Text = string.Format("{0:d8}", CurrScale.SerialNumber);

            CurrScale.GetCoinValues(ref sccoins, ref active);
            for (int i = 0; i < 16; i++)
            {
                if (sccoins[i].Value > 0.0001)
                {
                    tbValues[i].Text = string.Format("{0:f2}", sccoins[i].Value);
                    tbCurrencies[i].Text = sccoins[i].ID;

                    if (i == active)
                    {
                        Labels[i].Text = "[ " + (i + 1).ToString() + " ]";
                    }
                    else
                    {
                        Labels[i].Text = (i + 1).ToString();
                    }
                }
            }
            ShowCommStatus();
            accvalid = CurrScale.LastError == whCcTalkErrors.Ok;
        }
        private void EnableButtons(bool status)
        {
            btnQuit.Enabled = status;
            btnOpenClose.Enabled = status;
            btnRead.Enabled = status && CurrScale.IsOpen && !tmrPoll.Enabled;
            btnPoll.Enabled = status && CurrScale.IsOpen;
            btnSetTara.Enabled = status && CurrScale.IsOpen;
            if (status) Cursor.Current = Cursors.Arrow;
            else Cursor.Current = Cursors.WaitCursor;
            bttnsstate = status;
        }

        // Events
        private void ScaleForm_Load(object sender, EventArgs e)
        {
            Text = "Scale " + string.Format("{0:d}", SclNo) + ", Address " + CurrScale.Address.ToString();
            CurrConfig.LoadWinPos(this, this.Text, false);
            EnableButtons(true);
            ShowPayStatus();
            ClearDisplay();
        }
        private void ScaleForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            e.Cancel = true;
            if (btnQuit.Enabled)
            {
                CurrConfig.SaveWinPos(this, this.Text);
                Visible = false; ;
            }
        }

        private void ScaleForm_VisibleChanged(object sender, EventArgs e)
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
            ReadScale();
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
            int cncnt = 0, weight = 0;
            whCcTalkErrors ccres = whCcTalkErrors.Unknown, wtres = whCcTalkErrors.Unknown;

            tmrPoll.Enabled = false;
            pollcnt++;

            // Poll Coin Count or Weight and display
            if ((pollcnt % 2) == 0)
            {
                ccres = CurrScale.GetCoinCount((int)nudActiveCoin.Value - 1, ref cncnt);
                if (ccres == whCcTalkErrors.Ok)
                    tbCoinCount.Text = cncnt.ToString();
                else
                    tbCoinCount.Text = "????";
            }
            else
            {
                wtres = CurrScale.GetWeight(ref weight);
                if (wtres == whCcTalkErrors.Ok)
                    tbWeight.Text = weight.ToString();
                else
                    tbWeight.Text = "????";
            }
            
            // Show polling activity
            if ((pollcnt % 2) == 0)
            {
                if (CurrScale.LastError == whCcTalkErrors.Ok)
                    sbPollAct.BackColor = Color.Green;
                else sbPollAct.BackColor = Color.Red;
            }
            else
            {
                sbPollAct.BackColor = SystemColors.Control;
            }

            if (CurrScale.LastError != whCcTalkErrors.Ok)
            {
                ShowCommStatus();
                if (CurrScale.LastError == whCcTalkErrors.Ok)
                    SetStatus(CashDeviceStates.Polling);
                else
                    SetStatus(CashDeviceStates.Failure);
            }
            tmrPoll.Enabled = true;
            EnableButtons(bttnsstate);
        }

        private void btnSetTara_Click(object sender, EventArgs e)
        {
            EnableButtons(false);
            CurrScale.SetTara();
            EnableButtons(true);
        }

    }
}

