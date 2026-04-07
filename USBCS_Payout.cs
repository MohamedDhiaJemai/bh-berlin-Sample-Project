using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Threading;

using whCcTalkCommunication;

namespace CcTalkDevices
{
    public partial class PayoutForm : CcTalkDevices.CashDeviceForm
    {
        public PayoutForm(whCcTalkComm lnkdev, USBSelConfig cconf, FrmMain mainfrm, int no)
        {
            InitializeComponent();
            CurrPay = new whPayoutComm();
            CurrPay.Port = lnkdev.Port;
            CurrPay.Address = lnkdev.Address;
            CurrPay.ChecksumType = lnkdev.ChecksumType;
            CurrPay.EncryptionMode = lnkdev.EncryptionMode;
            CurrPay.InitPINCode(lnkdev.GetPINCode());
            CurrPay.CcTalkReceiveTimeout = lnkdev.CcTalkReceiveTimeout;
            CurrPay.MdbReceiveTimeout = lnkdev.MdbReceiveTimeout;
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
            tbPayoutCounts = new TextBox[8];
            tbPayoutCounts[0] = tbPayouCount00;
            tbPayoutCounts[1] = tbPayouCount01;
            tbPayoutCounts[2] = tbPayouCount02;
            tbPayoutCounts[3] = tbPayouCount03;
            tbPayoutCounts[4] = tbPayouCount04;
            tbPayoutCounts[5] = tbPayouCount05;
            tbPayoutCounts[6] = tbPayouCount06;
            tbPayoutCounts[7] = tbPayouCount07;
            #endregion
        }
        ~PayoutForm()
        {
            if (CurrPay.IsOpen) CurrPay.CloseComm();
        }

        // Private variables
        private FrmMain mfrm;
        private whPayoutComm CurrPay;
        private USBSelConfig CurrConfig;
        private int PayNo;
        private long pollcnt = 0;
        private bool accvalid = false;
        private bool showing = false;
        private TextBox[] tbValues, tbCurrencies, tbPayoutCounts;
        private whCoinValue[] CoinValues = new whCoinValue[16];

        private whPayoutStatus PayStat = new whPayoutStatus();
        private whPayoutValueStatus PayValStat = new whPayoutValueStatus();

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
            tbPayoutStatus.Text = "";
            tbRemainingCoins.Text = "";
            tbLastPaidOut.Text = "";
            tbLastUnpaid.Text = "";
            tbHighLevel.Text = "";
            tbLowLevel.Text = "";
        }
        private void ShowPayStatus()
        {
            if (CurrPay.IsOpen)
            {
                sbStatus.Text = "Open";
                btnOpenClose.Text = "Close Payout";
            }
            else
            {
                sbStatus.Text = "Closed";
                btnOpenClose.Text = "Open Payout";
            }
        }
        private void ShowCommStatus()
        {
            sbLastError.Text = CurrPay.LastError.ToString();
        }
        private void OpenClose()
        {
            if (CurrPay.IsOpen)
            {
                StopPoll();
                CurrPay.CloseComm();
                ClearDisplay();
                ClearPollDisplay();
                if (CurrPay.LastError == whCcTalkErrors.Ok)
                    SetStatus(CashDeviceStates.Closed);
                else SetStatus(CashDeviceStates.Failure);
            }
            else
            {
                CurrPay.OpenComm();
                CurrPay.ResetDevice(100);
                if (CurrPay.LastError == whCcTalkErrors.Ok)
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
            if (CurrPay.LastError == whCcTalkErrors.Ok)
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
            tbFailedPayout.Text = "";
            sbLastError.Text = "";
            sbLastPoll.Text = "";
            accvalid = false;
            cbxPayoutMode.SelectedIndex = 1;
            for (int i = 0; i < 8; i++)
            {
                tbPayoutCounts[i].Text = "";
            }
            Update();
        }
        private void ReadPayout()
        {
            showing = true;
            ClearDisplay();
            tclPayout.SelectedTab = tpPayout;
            // Read selector data
            tbManufacturer.Text = CurrPay.Manufacturer;
            tbProductCode.Text = CurrPay.ProductCode;
            tbVersion.Text = CurrPay.SoftwareRevision;
            tbSerial.Text = string.Format("{0:d8}", CurrPay.SerialNumber);
            chkPayoutEnabled.Checked = CurrPay.PayoutEnabled;

            CurrPay.GetHopperCoins(ref CoinValues);
            chkMultiCoin.Checked = CurrPay.MultiCoin;
            if (CurrPay.MultiCoin)
            {
                nudNumberOfCoins.Enabled = false;
                tbValueOfCoins.Enabled = true;
            }
            else
            {
                nudNumberOfCoins.Enabled = true;
                tbValueOfCoins.Enabled = false;
            }
            for (int i = 0; i < 16; i++)
            {
                if (i < CurrPay.NumberOfCoins)
                {
                    tbValues[i].Text = string.Format("{0:f2}", CoinValues[i].Value);
                    tbCurrencies[i].Text = CoinValues[i].ID;
                }
                else
                {
                    tbValues[i].Text = "";
                    tbCurrencies[i].Text = "";
                }
            }
            cbxPayoutMode.SelectedIndex = -1;
            switch (CurrPay.PayoutMode)
            {
                case whPayoutMode.Encrypted:
                    cbxPayoutMode.SelectedIndex = 0;
                    break;
                case whPayoutMode.NoEncryption:
                    cbxPayoutMode.SelectedIndex = 1;
                    break;
                case whPayoutMode.SerialNumber:
                    cbxPayoutMode.SelectedIndex = 2;
                    break;
            }

            ShowCommStatus();
            accvalid = CurrPay.LastError == whCcTalkErrors.Ok;
            showing = false;
        }
        private void EnableButtons(bool status)
        {
            btnQuit.Enabled = status;
            btnOpenClose.Enabled = status;
            btnRead.Enabled = status && CurrPay.IsOpen && !tmrPoll.Enabled;
            btnPayOut.Enabled = status && CurrPay.IsOpen;
            btnPayoutCounts.Enabled = status && CurrPay.IsOpen && CurrPay.MultiCoin;
            btnRechargePockets.Enabled = status && CurrPay.IsOpen && CurrPay.MultiCoin;
            chkAlwayFromPockets.Enabled = status && CurrPay.IsOpen && CurrPay.MultiCoin;
            btnPoll.Enabled = status && CurrPay.IsOpen;
            btnEmergencyStop.Enabled = status && CurrPay.IsOpen;
            btnPurge.Enabled = status && CurrPay.IsOpen;
            chkPayoutEnabled.Enabled = status && CurrPay.IsOpen;
            if (status)
            {
                Cursor.Current = Cursors.Arrow;
            }
            else
            {
                Cursor.Current = Cursors.WaitCursor;
            }
            for (int i = 0; i < 8; i++)
            {
                tbPayoutCounts[i].Enabled = status && CurrPay.IsOpen && CurrPay.MultiCoin;
            }
        }

        // Events
        private void PayoutForm_Load(object sender, EventArgs e)
        {
            Text = "Payout " + string.Format("{0:d}", PayNo) + ", Address " + CurrPay.Address.ToString();
            CurrConfig.LoadWinPos(this, this.Text, false);
            nudPollingRate.Value = tmrPoll.Interval;
            EnableButtons(true);
            ShowPayStatus();
            ClearDisplay();
        }
        private void PayoutForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            e.Cancel = true;
            if (btnQuit.Enabled)
            {
                CurrConfig.SaveWinPos(this, this.Text);
                Visible = false; ;
            }
        }

        private void PayoutForm_VisibleChanged(object sender, EventArgs e)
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
            ReadPayout();
            ShowCommStatus();
            EnableButtons(true);
        }
        private void btnPoll_Click(object sender, EventArgs e)
        {
            EnableButtons(false);
            if (tmrPoll.Enabled) StopPoll(); else StartPoll();
            EnableButtons(true);
        }
        private void btnPayOut_Click(object sender, EventArgs e)
        {
            EnableButtons(false);
            tbFailedPayout.Text = "";
            if (CurrPay.MultiCoin)
            {
                try
                {
                    double povalue = Convert.ToDouble(tbValueOfCoins.Text);
                    CurrPay.PayoutCoins(povalue);
                }
                catch { };
            }
            else
            {
                CurrPay.PayoutCoins((int)nudNumberOfCoins.Value);
            }
            ShowCommStatus();
            EnableButtons(true);
        }
        private void btnPayoutCounts_Click(object sender, EventArgs e)
        {
            int[] counts = new int[8];
            int[] actcnts = new int[8];

            EnableButtons(false);
            tbFailedPayout.Text = "";
            if (CurrPay.MultiCoin)
            {
                for (int i = 0; i < 8; i++)
                {
                    try
                    {
                        counts[i] = int.Parse(tbPayoutCounts[i].Text);
                    }
                    catch { counts[i] = 0; }
                }
                if (chkAlwayFromPockets.Checked)
                {
                    for (int c = 0; c < 8; c++)
                    {
                        if (counts[c] > 0)
                        {
                            for (int p = 0; p < 8; p++)
                            {
                                if (p == c)
                                {
                                    actcnts[p] = 1;
                                }
                                else
                                {
                                    actcnts[p] = 0;
                                }
                            }
                            for (int i = 0; i < counts[c]; i++)
                            {
                                CurrPay.RechargePockets();
                                do
                                {
                                    Application.DoEvents();
                                } while (CurrPay.IsPurging);
                                CurrPay.PayoutCoins(actcnts);
                                Thread.Sleep(1000);
                            }
                        }
                    }
                }
                else
                {
                    CurrPay.PayoutCoins(counts);
                }
            }
            ShowCommStatus();
            EnableButtons(true);
        }
        private void btnEmergencyStop_Click(object sender, EventArgs e)
        {
            int count = 0;
            double value = 0.0;
            EnableButtons(false);
            if (CurrPay.MultiCoin)
            {
                CurrPay.EmergencyStop(ref value);
                tbFailedPayout.Text = string.Format("{0:f2}", value);
            }
            else
            {
                CurrPay.EmergencyStop(ref count);
                tbFailedPayout.Text = count.ToString();
            }
            chkPayoutEnabled.Checked = CurrPay.PayoutEnabled;
            ShowCommStatus();
            EnableButtons(true);
        }

        private void btnRechargePockets_Click(object sender, EventArgs e)
        {
            EnableButtons(false);
            CurrPay.RechargePockets();
            EnableButtons(true);
        }

        private void btnPurge_Click(object sender, EventArgs e)
        {
            EnableButtons(false);
            CurrPay.PurgeHopper();
            EnableButtons(true);
        }

        private void chkPayoutEnabled_CheckedChanged(object sender, EventArgs e)
        {
            if (!showing) CurrPay.PayoutEnabled = chkPayoutEnabled.Checked;
        }

        private void cbxPayoutMode_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!showing)
            {
                switch (cbxPayoutMode.SelectedIndex)
                {
                    case 0:
                        CurrPay.PayoutMode = whPayoutMode.Encrypted;
                        break;
                    case 1:
                        CurrPay.PayoutMode = whPayoutMode.NoEncryption;
                        break;
                    case 2:
                        CurrPay.PayoutMode = whPayoutMode.SerialNumber;
                        break;
                }
            }
        }

        private void tmrPoll_Tick(object sender, EventArgs e)
        {
            tmrPoll.Enabled = false;
            pollcnt++;

            if (CurrPay.MultiCoin)
            {
                CurrPay.GetPayoutStatus(ref PayValStat);
                // Process response
                tbPayoutStatus.Text = PayValStat.Status.ToString();
                tbRemainingCoins.Text = string.Format("{0:f2}", PayValStat.Remaining);
                tbLastPaidOut.Text = string.Format("{0:f2}", PayValStat.LastPaidout);
                tbLastUnpaid.Text = string.Format("{0:f2}", PayValStat.LastUnpaid);
                tbHighLevel.Text = PayValStat.HighLevelSensor.ToString();
                tbLowLevel.Text = PayValStat.LowLevelSensor.ToString();
            }
            else
            {
                CurrPay.GetPayoutStatus(ref PayStat);

                // Process response
                tbPayoutStatus.Text = PayStat.Status.ToString();
                tbRemainingCoins.Text = PayStat.Remaining.ToString();
                tbLastPaidOut.Text = PayStat.LastPaidout.ToString();
                tbLastUnpaid.Text = PayStat.LastUnpaid.ToString();
                tbHighLevel.Text = PayStat.HighLevelSensor.ToString();
                tbLowLevel.Text = PayStat.LowLevelSensor.ToString();
            }

            // Show polling activity
            if ((pollcnt % 2) == 0)
            {
                if (CurrPay.LastError == whCcTalkErrors.Ok)
                    sbPollAct.BackColor = Color.Green;
                else sbPollAct.BackColor = Color.Red;
            }
            else
            {
                sbPollAct.BackColor = SystemColors.Control;
            }

            if (CurrPay.LastError != whCcTalkErrors.Ok)
            {
                ShowCommStatus();
                if (CurrPay.LastError == whCcTalkErrors.Ok)
                    SetStatus(CashDeviceStates.Polling);
                else
                    SetStatus(CashDeviceStates.Failure);
            }
            tmrPoll.Enabled = true;
        }



    }
}

