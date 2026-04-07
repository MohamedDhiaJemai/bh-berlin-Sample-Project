//#define CHECK_PROTOCOL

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
    public partial class ChangeGiverForm : CashDeviceForm
    {
        public ChangeGiverForm(whCcTalkComm lnkdev, USBSelConfig cconf, FrmMain mainfrm, int no)
        {
            InitializeComponent();
            CurrChg = new whChangeGiverComm();
            CurrChg.Port = lnkdev.Port;
            CurrChg.Address = lnkdev.Address;
            CurrChg.ChecksumType = lnkdev.ChecksumType;
            CurrChg.EncryptionMode = lnkdev.EncryptionMode;
            CurrChg.InitPINCode(lnkdev.GetPINCode());
            CurrChg.CcTalkReceiveTimeout = lnkdev.CcTalkReceiveTimeout;
            CurrChg.MdbReceiveTimeout = lnkdev.MdbReceiveTimeout;
            CurrConfig = cconf;
            ChgNo = no;
            mfrm = mainfrm;
            currstate = CashDeviceStates.Closed;
            Category = whCcTalkCategory.ChangeGiver;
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
            tbTubes = new TextBox[16];
            tbTubes[00] = tbPath00;
            tbTubes[01] = tbPath01;
            tbTubes[02] = tbPath02;
            tbTubes[03] = tbPath03;
            tbTubes[04] = tbPath04;
            tbTubes[05] = tbPath05;
            tbTubes[06] = tbPath06;
            tbTubes[07] = tbPath07;
            tbTubes[08] = tbPath08;
            tbTubes[09] = tbPath09;
            tbTubes[10] = tbPath10;
            tbTubes[11] = tbPath11;
            tbTubes[12] = tbPath12;
            tbTubes[13] = tbPath13;
            tbTubes[14] = tbPath14;
            tbTubes[15] = tbPath15;
            tbPayouts = new TextBox[16];
            tbPayouts[00] = tbPayout00;
            tbPayouts[01] = tbPayout01;
            tbPayouts[02] = tbPayout02;
            tbPayouts[03] = tbPayout03;
            tbPayouts[04] = tbPayout04;
            tbPayouts[05] = tbPayout05;
            tbPayouts[06] = tbPayout06;
            tbPayouts[07] = tbPayout07;
            tbPayouts[08] = tbPayout08;
            tbPayouts[09] = tbPayout09;
            tbPayouts[10] = tbPayout10;
            tbPayouts[11] = tbPayout11;
            tbPayouts[12] = tbPayout12;
            tbPayouts[13] = tbPayout13;
            tbPayouts[14] = tbPayout14;
            tbPayouts[15] = tbPayout15;
            cbInhibits = new CheckBox[16];
            cbInhibits[00] = cbInhibit00;
            cbInhibits[01] = cbInhibit01;
            cbInhibits[02] = cbInhibit02;
            cbInhibits[03] = cbInhibit03;
            cbInhibits[04] = cbInhibit04;
            cbInhibits[05] = cbInhibit05;
            cbInhibits[06] = cbInhibit06;
            cbInhibits[07] = cbInhibit07;
            cbInhibits[08] = cbInhibit08;
            cbInhibits[09] = cbInhibit09;
            cbInhibits[10] = cbInhibit10;
            cbInhibits[11] = cbInhibit11;
            cbInhibits[12] = cbInhibit12;
            cbInhibits[13] = cbInhibit13;
            cbInhibits[14] = cbInhibit14;
            cbInhibits[15] = cbInhibit15;
            #endregion
        }
        ~ChangeGiverForm()
        {
            if (CurrChg.IsOpen) CurrChg.CloseComm();
        }

        // Private variables
        private FrmMain mfrm;
        private whChangeGiverComm CurrChg;
        private USBSelConfig CurrConfig;
        private int ChgNo;
        private long pollcnt = 0;
        private bool accvalid = false;
        private TextBox[] tbValues, tbCurrencies, tbTubes, tbPayouts;
        private CheckBox[] cbInhibits;
        // ChangeGiver Coins
        private whCoinValue[] ChgCoinValues = new whCoinValue[16];
        private whCoinTube[] ChgCoinTubes = new whCoinTube[16];
        private whSelCoinStatus[] ChgCoinStates = new whSelCoinStatus[16];
        private int[] CoinCount = new int[16];

        // Private Methods
        private void SetStatus(CashDeviceStates newst)
        {
            CashDeviceStates oldst;
            oldst = currstate;
            currstate = newst;
            if (currstate != oldst) mfrm.ShowDevicesStates();
        }
        private void ShowSelStatus()
        {
            if (CurrChg.IsOpen)
            {
                sbStatus.Text = "Open";
                btnOpenClose.Text = "Close Changer";
            }
            else
            {
                sbStatus.Text = "Closed";
                btnOpenClose.Text = "Open Changer";
            }
        }
        private void ShowCommStatus()
        {
            sbLastError.Text = CurrChg.LastError.ToString();
        }
        private void ShowCreditList()
        {
            int i;
            lvCredits.Items.Clear();
            for (i = 0; i < 16; i++)
            {
                if (ChgCoinValues[i].Value > 0.0001)
                {
                    string[] newItems = new string[]
                    {
                        "",
                        string.Format("{0:d}", i + 1),
                        ChgCoinValues[i].ID,
                        string.Format("{0:f2}", ChgCoinValues[i].Value),
                        string.Format("{0:d}", CoinCount[i]),
                        string.Format("{0:f2}", ChgCoinValues[i].Value * CoinCount[i]),
                    };
                    ListViewItem lvi = new ListViewItem(newItems);
                    lvCredits.Items.Add(lvi);
                }
                else
                {
                    string[] newItems = new string[]
                    {
                        "",
                        string.Format("{0:d}", i + 1),
                        "",
                        "",
                        "",
                        "",
                    };
                    ListViewItem lvi = new ListViewItem(newItems);
                    lvCredits.Items.Add(lvi);
                }
            }
        }
        private void UpdateCreditList()
        {
            int i;

            for (i = 0; i < 16; i++)
            {
                lvCredits.Items[i].SubItems[4].Text = string.Format("{0:d}", CoinCount[i]);
                lvCredits.Items[i].SubItems[5].Text = string.Format("{0:f2}", ChgCoinValues[i].Value * CoinCount[i]);
            }
        }
        private void ReadCoinStates()
        {
            int i;
            for (i = 0; i < 16; i++)
            {
                ChgCoinStates[i].Inhibit = cbInhibits[i].Checked;
            }
        }
        private void OpenClose()
        {
            if (CurrChg.IsOpen)
            {
                StopPoll();
                CurrChg.CloseComm();
                ClearDisplay();
                if (CurrChg.LastError == whCcTalkErrors.Ok)
                    SetStatus(CashDeviceStates.Closed);
                else SetStatus(CashDeviceStates.Failure);
            }
            else
            {
                CurrChg.OpenComm();
                CurrChg.ResetDevice(100);
                if (CurrChg.LastError == whCcTalkErrors.Ok)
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
            if (CurrChg.LastError == whCcTalkErrors.Ok)
                SetStatus(CashDeviceStates.Open);
            else SetStatus(CashDeviceStates.Failure);
        }
        private void StartPoll()
        {
            tmrPoll.Enabled = true;
            btnPoll.Text = "Stop Poll";
            pollcnt = 0;
        }
        private void ClearDisplay()
        {
            int i;

            tbManufacturer.Text = "";
            tbProductCode.Text = "";
            tbVersion.Text = "";
            tbSerial.Text = "";
            tbFeatures.Text = "";
            sbLastError.Text = "";
            sbLastPoll.Text = "";
            lvCredits.Items.Clear();
            for (i = 0; i < 16; i++)
            {
                tbValues[i].Text = "";
                tbCurrencies[i].Text = "";
                tbTubes[i].Text = "";
                tbPayouts[i].Text = "";
                cbInhibits[i].Checked = false;
                string[] newItems = new string[]
                {
                    "",
                    string.Format("{0:d}", i + 1),
                    "",
                    "",
                    "",
                    "",
                };
                ListViewItem lvi = new ListViewItem(newItems);
                lvCredits.Items.Add(lvi);
            }
            cbInhAll0.Checked = false;
            cbInhAll1.Checked = false;
            accvalid = false;
            Update();
        }
        private void ReadChangeGiver(bool cleardisp)
        {
            int i, j;
            bool fnd;

            if (cleardisp) ClearDisplay();
            // Read selector data
            tbManufacturer.Text = CurrChg.Manufacturer;
            tbProductCode.Text = CurrChg.ProductCode;
            tbVersion.Text = CurrChg.SoftwareRevision;
            tbSerial.Text = string.Format("{0:d8}", CurrChg.SerialNumber);
            tbFeatures.Text = CurrChg.Features.ToString();
            CurrChg.GetCoinValues(ref ChgCoinValues);
            CurrChg.GetCoinTubes(ref ChgCoinTubes);
            // Display coins
            for (i = 0; i < 16; i++)
            {
                tbTubes[i].Text = "";
                tbTubes[i].ForeColor = SystemColors.ControlText;
                tbTubes[i].BackColor = SystemColors.Control;
                tbPayouts[i].ReadOnly = !ChgCoinTubes[i].Present;
                if (ChgCoinValues[i].Value > 0.0001)
                {
                    tbValues[i].Text = string.Format("{0:f2}", ChgCoinValues[i].Value);
                    tbCurrencies[i].Text = ChgCoinValues[i].ID;
                    if (ChgCoinTubes[i].Present)
                    {
                        tbTubes[i].Text = ChgCoinTubes[i].Coins.ToString();
                        if (ChgCoinTubes[i].Full) tbTubes[i].BackColor = Color.Yellow;
                        if (ChgCoinTubes[i].Error) tbTubes[i].BackColor = Color.Red;

                    }
                }
                else
                {
                    tbValues[i].Text = "";
                    tbCurrencies[i].Text = "";
                }
            }
            ShowCommStatus();
            // Build credit list;
            for (i = 0; i < 16; i++)
            {
                if (ChgCoinValues[i].Value > 0.0001)
                {
                    // Add to global credit list
                    fnd = false;
                    for (j = 0; j < mfrm.SelCreditCount; j++)
                    {
                        if (mfrm.GlobalCredits[j].ID == ChgCoinValues[i].ID)
                        {
                            fnd = true;
                            break;
                        }
                    }
                    if (!fnd)
                    {
                        mfrm.SelCreditCount++;
                        mfrm.GlobalCredits[mfrm.SelCreditCount - 1].ID = ChgCoinValues[i].ID;
                        mfrm.GlobalCredits[mfrm.SelCreditCount - 1].Total = 0;
                    }
                }
            }
            accvalid = CurrChg.LastError == whCcTalkErrors.Ok;
            ShowCreditList();
            mfrm.ShowCredits();
        }
        private void EnableButtons(bool status)
        {
            btnQuit.Enabled = status;
            btnOpenClose.Enabled = status;
            btnRead.Enabled = status && CurrChg.IsOpen; // && !tmrPoll.Enabled;
            btnPoll.Enabled = status && CurrChg.IsOpen;
            btnPayout.Enabled = status && CurrChg.IsOpen; // && !tmrPoll.Enabled;
            btnInhibit.Enabled = status && CurrChg.IsOpen; // && !tmrPoll.Enabled;
            btnEnableFeaures.Enabled = status && CurrChg.IsOpen; // && !tmrPoll.Enabled;
            btnSendBreak.Enabled = status && CurrChg.IsOpen; // && !tmrPoll.Enabled;
            btnEnableFeaures.Enabled = status && CurrChg.IsOpen;
            if (status) Cursor.Current = Cursors.Arrow;
            else Cursor.Current = Cursors.WaitCursor;
        }

        private bool ShowProgress(whProgressState clst)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new whProgressNotification(ShowProgress), new object[] { clst });
            }
            else
            {
                //if (clst.Value > 0)
                //    sbLastPoll.Text = string.Format("Payout: {0:d} Coins", clst.Value);
                //else
                //    sbLastPoll.Text = "";
                Application.DoEvents();
            }
            return true;
        }

        // Events
        private void ChangeGiverForm_Load(object sender, EventArgs e)
        {
            if (CurrChg.Address == whCcTalkComm.MdbChangeGiverAddress)
                Text = "Change Giver " + string.Format("{0:d}, MDB", ChgNo);
            else
                Text = "Change Giver " + string.Format("{0:d}, Address {1:d}", ChgNo, CurrChg.Address);
            CurrConfig.LoadWinPos(this, this.Text, false);
            nudPollingRate.Value = tmrPoll.Interval;
            CurrChg.ShowPayoutProgress += new whProgressNotification(ShowProgress);
            EnableButtons(true);
            ShowSelStatus();
            ClearDisplay();
        }
        private void ChangeGiverForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            e.Cancel = true;
            if (btnQuit.Enabled)
            {
                CurrConfig.SaveWinPos(this, this.Text);
                Visible = false; ;
            }
        }
        private void ChangeGiverForm_VisibleChanged(object sender, EventArgs e)
        {
            /*
            if (Visible)
            {
                Text = "ChangeGiver " + string.Format("{0:d}", ChgNo);
                nudPollingRate.Value = tmrPoll.Interval;
                EnableButtons(true);
                ShowSelStatus();
                ClearDisplay();
            }
            else
            {
                StopPoll();
                if (CurrChg.IsOpen) CurrChg.CloseComm();
                ShowSelStatus();
                ShowCommStatus();
                ClearDisplay();
                EnableButtons(true);
            }
            */
        }

        private void btnQuit_Click(object sender, EventArgs e)
        {
            Close();
        }
        private void btnOpenClose_Click(object sender, EventArgs e)
        {
            EnableButtons(false);
            OpenClose();
            ShowSelStatus();
            ShowCommStatus();
            EnableButtons(true);
        }
        private void btnRead_Click(object sender, EventArgs e)
        {
            EnableButtons(false);
            ReadChangeGiver(true);
            ShowCommStatus();
            EnableButtons(true);
        }
        private void btnSendBreak_Click(object sender, EventArgs e)
        {
            EnableButtons(false);
            CurrChg.SendBreak();
            EnableButtons(true);
        }
        private void btnInhibit_Click(object sender, EventArgs e)
        {
            EnableButtons(false);
            ReadCoinStates();
            CurrChg.SetCoinInhibit(ChgCoinStates, chkManualDispense.Checked);
            EnableButtons(true);
        }
        private void btnPoll_Click(object sender, EventArgs e)
        {
            EnableButtons(false);
            if (tmrPoll.Enabled) StopPoll(); else StartPoll();
            EnableButtons(true);
        }
        private void btnClearCredits_Click(object sender, EventArgs e)
        {
            int i;

            for (i = 0; i < 16; i++) CoinCount[i] = 0;
            UpdateCreditList();
        }

        private void btnPayout_Click(object sender, EventArgs e)
        {
            int[] coincounts = new int[16];
            bool doit = false;

            tmrPoll.Enabled = false;
            EnableButtons(false);
            for (int i = 0; i < 16; i++)
            {
                if (tbPayouts[i].Enabled)
                {
                    try
                    {
                        coincounts[i] = int.Parse(tbPayouts[i].Text);
                    }
                    catch { coincounts[i] = 0; }
                }
                else
                {
                    coincounts[i] = 0;
                }
                doit = doit || (coincounts[i] > 0);
            }
            if (doit)
            {
                CurrChg.PayoutCoins(ref coincounts);
                ReadChangeGiver(false);
            }
            EnableButtons(true);
            tmrPoll.Enabled = true;
        }

        private void btnEnableFeaures_Click(object sender, EventArgs e)
        {
            EnableButtons(false);
            CurrChg.EnableFeatures(whChangeGiverFeatures.ExtendedDiagostics);
            EnableButtons(true);
        }

        private void cbInhAll1_CheckedChanged(object sender, EventArgs e)
        {
            int i;

            for (i = 0; i < 16; i++)
                cbInhibits[i].Checked = ((CheckBox)sender).Checked;
        }
        private void nudPollingRate_ValueChanged(object sender, EventArgs e)
        {
            tmrPoll.Interval = (int)nudPollingRate.Value;
        }

        private void tmrPoll_Tick(object sender, EventArgs e)
        {
            int i, j, cidx, EvtCnt;
            whChgPollResponse[] PollResps = new whChgPollResponse[whChangeGiverComm.MaxPollEvents];
            whChangeGiverDiagState Diagnostics = whChangeGiverDiagState.Unknown;

            tmrPoll.Enabled = false;
            pollcnt++;

            CurrChg.PollChangeGiver(ref PollResps, out EvtCnt);
            // Show polling activity
            if ((pollcnt % 2) == 0)
            {
                if (CurrChg.LastError == whCcTalkErrors.Ok)
                    sbPollAct.BackColor = Color.Green;
                else sbPollAct.BackColor = Color.Red;
            }
            else
            {
                sbPollAct.BackColor = SystemColors.Control;
            }

            // Process poll response(s)
            if (EvtCnt > 0)
            {
                sbLastPoll.Text = "";
                for (i = 0; i < EvtCnt; i++)
                {
                    // Show last poll
                    if (PollResps[i].Status == whSelPollEvent.Coin)
                    {
                        cidx = PollResps[i].CoinIndex;
                        sbLastPoll.Text = string.Format("{0:f2} {1} - {2}", ChgCoinValues[cidx].Value, ChgCoinValues[cidx].ID, PollResps[i].Routing.ToString());
                        // Show counts
                        switch (PollResps[i].Routing)
                        {
                            case whCoinRouting.CashBox:
                                CoinCount[cidx]++;
                                break;
                            case whCoinRouting.Tube:
                                CoinCount[cidx]++;
                                ReadChangeGiver(false);
                                break;
                            case whCoinRouting.Dispense:
                                ReadChangeGiver(false);
                                break;
                        }

                        UpdateCreditList();
                        for (j = 0; j < mfrm.SelCreditCount; j++)
                        {
                            if (mfrm.GlobalCredits[j].ID == ChgCoinValues[cidx].ID)
                            {
                                mfrm.GlobalCredits[j].Total += ChgCoinValues[cidx].Value;
                                mfrm.ShowCredits();
                            }
                        }
                    }
                    else
                    {
                        switch (PollResps[i].Status)
                        {
                            case whSelPollEvent.Reset:
                                break;
                        }
                        sbLastPoll.Text = PollResps[i].Status.ToString();
                    }
                }
            }
            if ((PollResps.Length > 0) || (CurrChg.LastError != whCcTalkErrors.Ok))
            {
                ShowCommStatus();
                if (CurrChg.LastError == whCcTalkErrors.Ok)
                {
                    SetStatus(CashDeviceStates.Polling);
                }
                else
                {
                    SetStatus(CashDeviceStates.Failure);
                }
            }
            if (CurrChg.GetDiagnostics(ref Diagnostics) == whCcTalkErrors.Ok)
            {
                if (Diagnostics != whChangeGiverDiagState.OK)
                {
                    if (EvtCnt == 0)
                    {
                        sbLastPoll.Text = "";
                    }
                    if (sbLastPoll.Text != "")
                    {
                        sbLastPoll.Text += " /";
                    }
                    sbLastPoll.Text += Diagnostics.ToString();
                }
            }
#if CHECK_PROTOCOL && DEBUG
            bool allzero = true;
            CurrChg.GetCoinTubes(ref ChgCoinTubes);
            for (i = 0; i < 16; i++)
            {
                if (ChgCoinTubes[i].Present)
                {
                    if (ChgCoinTubes[i].Coins > 0)
                    {
                        allzero = false;
                        break;
                    }
                }
            }
            if (allzero)
            {
                allzero = false;
            }
#endif
            tmrPoll.Enabled = true;
        }

    }
}