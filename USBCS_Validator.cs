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
    public partial class ValidatorForm : CashDeviceForm
    {
        public ValidatorForm(whCcTalkComm lnkdev, USBSelConfig cconf, FrmMain mainfrm, int no)
        {
            InitializeComponent();
            CurrVal = new whValidatorComm();
            CurrVal.Port = lnkdev.Port;
            CurrVal.Address = lnkdev.Address;
            CurrVal.ChecksumType = lnkdev.ChecksumType;
            CurrVal.EncryptionMode = lnkdev.EncryptionMode;
            CurrVal.InitPINCode(lnkdev.GetPINCode());
            CurrVal.CcTalkReceiveTimeout = lnkdev.CcTalkReceiveTimeout;
            CurrVal.MdbReceiveTimeout = lnkdev.MdbReceiveTimeout;
            CurrConfig = cconf;
            chkEscrow.Checked = CurrConfig.ValidatorEscrow;
            ValNo = no;
            mfrm = mainfrm;
            currstate = CashDeviceStates.Closed;
            Category = whCcTalkCategory.BillValidator;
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
        ~ValidatorForm()
        {
            CurrConfig.ValidatorEscrow = chkEscrow.Checked;
            if (CurrVal.IsOpen) CurrVal.CloseComm();
        }

        // Private variables
        private FrmMain mfrm;
        private whValidatorComm CurrVal;
        private USBSelConfig CurrConfig;
        private int ValNo;
        private long pollcnt = 0;
        private bool accvalid = false;
        private bool btnstate = false;
        private TextBox[] tbValues, tbCurrencies;
        private CheckBox[] cbInhibits;
        // Validator Bill
        private whBillValue[] ValBillValues = new whBillValue[20];
        private whValBillStatus[] ValBillStates = new whValBillStatus[20];
        private int[] BillCount = new int[16];
        private int[] StackerCounts = new int[16];
        private int[] DispenserCounts = new int[3];
        private int[] LastStackerCounts = new int[16];
        private int[] LastDispenserCounts = new int[3];

        private bool Showing = false;

        // Private Methods
        private void SetStatus(CashDeviceStates newst)
        {
            CashDeviceStates oldst;
            oldst = currstate;
            currstate = newst;
            if (currstate != oldst) mfrm.ShowDevicesStates();
        }
        private void ShowValStatus()
        {
            if (CurrVal.IsOpen)
            {
                sbStatus.Text = "Open";
                btnOpenClose.Text = "Close Validator";
            }
            else
            {
                sbStatus.Text = "Closed";
                btnOpenClose.Text = "Open Validator";
            }
        }
        private void ShowCommStatus()
        {
            sbLastError.Text = CurrVal.LastError.ToString();
        }
        private void ShowCreditList()
        {
            lvCredits.Items.Clear();
            for (int i = 0; i < 16; i++)
            {
                if (ValBillValues[i].Value > 0.0001)
                {
                    string[] newItems = new string[] 
                    {
                        "",
                        string.Format("{0:d}", i + 1),
                        ValBillValues[i].ID,
                        string.Format("{0:f2}", ValBillValues[i].Value),
                        string.Format("{0:d}", BillCount[i]),
                        string.Format("{0:f2}", ValBillValues[i].Value * BillCount[i]),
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
        private void ShowInventory()
        {
            whBillRecyclerStatus RecyclerStatus = new whBillRecyclerStatus();
            whBillRecyclerTotalCounts RecyclerTotalCounts = new whBillRecyclerTotalCounts();

            Showing = true;
            nudRecyclerCount.Text = "";
            tbRemainingBills.Text = "";
            tbDispenseStatus.Text = "";
            tbLastDispensed.Text = "";
            tbLastUndispensed.Text = "";
            tbBillsStored.Text = "";
            tbBillsStoring.Text = "";
            tbAvailableBills.Text = "";
            tbDispensedBills.Text = "";
            tbCollectedBills.Text = "";

            nudRecyclerCount.Text = CurrVal.RecyclerBillCount.ToString();
            CurrVal.GetRecyclerStatus(ref RecyclerStatus);
            if (CurrVal.LastError == whCcTalkErrors.Ok)
            {
                tbRemainingBills.Text = RecyclerStatus.Remaining.ToString();
                tbDispenseStatus.Text = RecyclerStatus.Status.ToString() + " / " + RecyclerStatus.PayOutReject.ToString();
                tbLastDispensed.Text = RecyclerStatus.LastDispensed.ToString();
                tbLastUndispensed.Text = RecyclerStatus.LastUndispensed.ToString();
                tbBillsStored.Text = RecyclerStatus.Stored.ToString();
                tbBillsStoring.Text = RecyclerStatus.Storing.ToString(); ;
            }
            CurrVal.GetRecyclerTotalCounts(ref RecyclerTotalCounts);
            if (CurrVal.LastError == whCcTalkErrors.Ok)
            {
                tbAvailableBills.Text = RecyclerTotalCounts.Filled.ToString();
                tbDispensedBills.Text = RecyclerTotalCounts.Dispensed.ToString();
                tbCollectedBills.Text = RecyclerTotalCounts.Collected.ToString();
            }
            Showing = false;
        }
        private void ShowRecyclerBill()
        {
            Showing = true;
            chkRecyclerConnected.Checked = CurrVal.RecyclerConnected;
            int rbidx = CurrVal.RecyclerBill;
            if ((rbidx > -1) && (rbidx < 16))
            {
                cbxRecyclerBill.SelectedIndex = rbidx + 1;
                nudMaxBillCount.Value = CurrVal.MaximumRecyclerBills;
            }
            else
            {
                cbxRecyclerBill.SelectedIndex = 0;
                nudMaxBillCount.Value = -1;
            }
            Showing = false;
        }
        private void ShowMasterInhibit()
        {
            if (CurrVal.MasterInhibit)
                btnMasterInhibit.Text = "Reset Master Inhibit";
            else btnMasterInhibit.Text = "Set Master Inhibit";
        }
        private void UpdateCreditList()
        {
            int i;

            for (i = 0; i < 16; i++)
            {
                lvCredits.Items[i].SubItems[4].Text = string.Format("{0:d}", BillCount[i]);
                lvCredits.Items[i].SubItems[5].Text = string.Format("{0:f2}", ValBillValues[i].Value * BillCount[i]);
            }
        }
        private void ReadBillStates()
        {
            int i;
            for (i = 0; i < 16; i++)
            {
                ValBillStates[i].Inhibit = cbInhibits[i].Checked;
            }
        }
        private void OpenClose()
        {
            if (CurrVal.IsOpen)
            {
                StopPoll();
                CurrVal.CloseComm();
                ClearDisplay();
                if (CurrVal.LastError == whCcTalkErrors.Ok)
                    SetStatus(CashDeviceStates.Closed);
                else SetStatus(CashDeviceStates.Failure);
            }
            else
            {
                CurrVal.OpenComm();
                CurrVal.ResetDevice(500);
                if (CurrVal.LastError == whCcTalkErrors.Ok)
                {
#if !DEBUG
                    CurrVal.ResetDevice(3000);
#endif
                    SetStatus(CashDeviceStates.Open);
                }
                else SetStatus(CashDeviceStates.Failure);
            }
            for (int i = 0; i < StackerCounts.Length; i++) LastStackerCounts[i] = -1;
            for (int i = 0; i < DispenserCounts.Length; i++) LastDispenserCounts[i] = -1;
            ShowCommStatus();
        }
        private void StopPoll()
        {
            tmrPoll.Enabled = false;
            btnPoll.Text = "Start Poll";
            sbPollAct.BackColor = SystemColors.Control;
            pollcnt = 0;
            if (CurrVal.LastError == whCcTalkErrors.Ok)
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
            Showing = true;
            tbManufacturer.Text = "";
            tbProductCode.Text = "";
            tbVersion.Text = "";
            tbSerial.Text = "";
            sbLastError.Text = "";
            sbLastPoll.Text = "";
            lvCredits.Items.Clear();
            for (int i = 0; i < 16; i++)
            {
                tbValues[i].Text = "";
                tbCurrencies[i].Text = "";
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

            cbxRecyclerBill.Items.Clear();
            cbxRecyclerBill.Items.Add("None");
            for (int i = 0; i < 16; i++) cbxRecyclerBill.Items.Add(string.Format("{0:d02}:", i + 1));
            cbxRecyclerBill.SelectedIndex = 0;
            cbxOperatingMode.SelectedIndex = 0;
            tbFailedDispense.Text = "";

            tbAvailableBills.Text = "";
            tbDispensedBills.Text = "";
            tbCollectedBills.Text = "";

            tbRemainingBills.Text = "";
            tbDispenseStatus.Text = "";
            tbLastDispensed.Text = "";
            tbLastUndispensed.Text = "";
            tbBillsStored.Text = "";
            tbBillsStoring.Text = "";
            Showing = false;
        }
        private void ReadValidator()
        {
            int i, j;
            bool fnd;
            string frmstr;

            ClearDisplay();
            Showing = true;
            CurrVal.RecyclerBox = (byte)nudRecyclerNumber.Value;
            #region Read validator data
            tbManufacturer.Text = CurrVal.Manufacturer;
            tbProductCode.Text = CurrVal.ProductCode;
            tbVersion.Text = CurrVal.SoftwareRevision;
            tbSerial.Text = string.Format("{0:d8}", CurrVal.SerialNumber);
            ValBillValues = new whBillValue[16];
            ValBillStates = new whValBillStatus[16];
            CurrVal.GetBillValues(ref ValBillValues);
            CurrVal.GetBillStates(ref ValBillStates);
            tbRecyclerType.Text = CurrVal.RecyclerType.ToString();
            if (CurrVal.RecyclerType != whBillRecyclerType.None)
            {
                if (CurrVal.RecyclerBoxCount == 1)
                    tbRecyclerType.Text += " (1 Box)";
                else
                    tbRecyclerType.Text += string.Format(" ({0:d} Boxes)", CurrVal.RecyclerBoxCount);
            }
            #endregion
            #region Display bills
            cbxRecyclerBill.Items.Clear();
            cbxRecyclerBill.Items.Add("None");
            for (i = 0; i < 16; i++)
            {
                if (ValBillValues[i].Value > 0.0001)
                {
                    frmstr = "{0:f" + ValBillValues[i].Decimals.ToString() + "}";
                    tbValues[i].Text = string.Format(frmstr, ValBillValues[i].Value);
                    tbCurrencies[i].Text = ValBillValues[i].ID;
                    cbxRecyclerBill.Items.Add(string.Format("{0:d02}: {1} {2}", i + 1, tbValues[i].Text, tbCurrencies[i].Text));
                }
                else
                {
                    tbValues[i].Text = "";
                    tbCurrencies[i].Text = "";
                    cbxRecyclerBill.Items.Add(string.Format("{0:d02}:", i + 1));
                }
                cbInhibits[i].Checked = ValBillStates[i].Inhibit;
            }
            ShowCommStatus();
            #endregion
            #region Build credit list;
            for (i = 0; i < 16; i++)
            {
                if (ValBillValues[i].Value > 0.0001)
                {
                    // Add to global credit list
                    fnd = false;
                    for (j = 0; j < mfrm.SelCreditCount; j++)
                    {
                        if (mfrm.GlobalCredits[j].ID == ValBillValues[i].ID)
                        {
                            fnd = true;
                            break;
                        }
                    }
                    if (!fnd)
                    {
                        mfrm.SelCreditCount++;
                        mfrm.GlobalCredits[mfrm.SelCreditCount - 1].ID = ValBillValues[i].ID;
                        mfrm.GlobalCredits[mfrm.SelCreditCount - 1].Total = 0;
                    }
                }
            }
            #endregion
            #region Handle Recycler

            if (CurrVal.RecyclerSupported)
            {
                chkDispenseEnabled.Checked = CurrVal.RecyclerEnabled;
                chkButtonsEnabled.Checked = CurrVal.ButtonsEnabled;
                chkRecyclerConnected.Checked = CurrVal.RecyclerConnected;
                ShowRecyclerBill();
                if (CurrVal.RecyclerType == whBillRecyclerType.adpMD100CcTalk)
                {
                    nudNumberOfBills.Value = 1;
                   
                    switch (CurrVal.AFDOperatingMode)
                    {
                        case whAFDOperatingMode.Unknown: cbxOperatingMode.SelectedIndex = 0; break;
                        case whAFDOperatingMode.Game: cbxOperatingMode.SelectedIndex = 1; break;
                        case whAFDOperatingMode.Unload: cbxOperatingMode.SelectedIndex = 2; break;
                        case whAFDOperatingMode.Fill: cbxOperatingMode.SelectedIndex = 3; break;
                    }
                }
                else
                {
                    cbxOperatingMode.SelectedIndex = 0;
                }
                nudRecyclerNumber.Value = 1;
            }
            #endregion
            accvalid = CurrVal.LastError == whCcTalkErrors.Ok;
            ShowMasterInhibit();
            ShowCreditList();
            if (CurrVal.RecyclerConnected) ShowInventory();
            mfrm.ShowCredits();
            Showing = false;
            ShowRecyclerBill();
        }
        private void EnableButtons(bool status)
        {
            btnstate = status;
            btnQuit.Enabled = status;
            btnOpenClose.Enabled = status;
            btnRead.Enabled = status && CurrVal.IsOpen; // && !tmrPoll.Enabled;
            btnPoll.Enabled = status && CurrVal.IsOpen;
            btnMasterInhibit.Enabled = status && CurrVal.IsOpen; // && !tmrPoll.Enabled;
            btnInhibit.Enabled = status && CurrVal.IsOpen; // && !tmrPoll.Enabled;
            btnEscrow.Enabled = status && CurrVal.IsOpen && CurrVal.BillInEscrow;
            btnStack.Enabled = status && CurrVal.IsOpen && CurrVal.BillInEscrow;

            chkDispenseEnabled.Enabled = status && CurrVal.IsOpen && CurrVal.RecyclerSupported && CurrVal.RecyclerConnected && (CurrVal.RecyclerType == whBillRecyclerType.JCMVegaCcTalk);
            chkButtonsEnabled.Enabled = status && CurrVal.IsOpen && CurrVal.RecyclerSupported && CurrVal.RecyclerConnected && (CurrVal.RecyclerType == whBillRecyclerType.JCMVegaCcTalk);

            nudNumberOfBills.Enabled = status && CurrVal.IsOpen && CurrVal.RecyclerSupported && CurrVal.RecyclerConnected && (CurrVal.RecyclerType != whBillRecyclerType.adpMD100CcTalk);
            btnDispense.Enabled = status && CurrVal.IsOpen && CurrVal.RecyclerSupported && CurrVal.RecyclerConnected;
            btnEmergencyStop.Enabled = status && CurrVal.IsOpen && CurrVal.RecyclerSupported && CurrVal.RecyclerConnected && (CurrVal.RecyclerType != whBillRecyclerType.adpMD100CcTalk);
            btnClearCounts.Enabled = status && CurrVal.IsOpen && CurrVal.RecyclerSupported && CurrVal.RecyclerConnected && (CurrVal.RecyclerType != whBillRecyclerType.adpMD100CcTalk);
            btnRequestStore.Enabled = status && CurrVal.IsOpen && CurrVal.RecyclerSupported && CurrVal.RecyclerConnected && (CurrVal.RecyclerType != whBillRecyclerType.adpMD100CcTalk);

            nudMaxBillCount.Enabled = status && CurrVal.IsOpen && CurrVal.RecyclerConnected && (CurrVal.RecyclerType != whBillRecyclerType.JCMVegaCcTalk);
            nudRecyclerCount.Enabled = status && CurrVal.IsOpen && CurrVal.RecyclerConnected && (CurrVal.RecyclerType != whBillRecyclerType.adpMD100CcTalk) && (CurrVal.RecyclerType != whBillRecyclerType.JCMVegaCcTalk);
            nudRecyclerNumber.Enabled = status && CurrVal.IsOpen && CurrVal.RecyclerSupported; // && (CurrVal.RecyclerType != whBillRecyclerType.JCMVegaCcTalk);
            cbxRecyclerBill.Enabled = status && CurrVal.IsOpen && CurrVal.RecyclerConnected && (CurrVal.RecyclerType != whBillRecyclerType.JCMVegaCcTalk);

            cbxOperatingMode.Enabled = status && CurrVal.IsOpen && CurrVal.RecyclerSupported && (CurrVal.RecyclerType == whBillRecyclerType.adpMD100CcTalk);

            if (status) Cursor.Current = Cursors.Arrow;
            else Cursor.Current = Cursors.WaitCursor;
        }

        // Events
        private void ValidatorForm_Load(object sender, EventArgs e)
        {
            if (CurrVal.Address == whCcTalkComm.MdbBillValidatorAddress)
                Text = "Validator " + string.Format("{0:d}, MDB", ValNo);
            else
                Text = "Validator " + string.Format("{0:d}, Address {1:d}", ValNo, CurrVal.Address);
            CurrConfig.LoadWinPos(this, this.Text, false);
            nudPollingRate.Value = tmrPoll.Interval;
            EnableButtons(true);
            ShowValStatus();
            ClearDisplay();
        }
        private void ValidatorForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            e.Cancel = true;
            if (btnQuit.Enabled)
            {
                CurrConfig.SaveWinPos(this, this.Text);
                Visible = false; ;
            }
        }
        private void ValidatorForm_VisibleChanged(object sender, EventArgs e)
        {
            /*
            if (Visible)
            {
                Text = "Validator " + string.Format("{0:d}", SelNo);
                nudPollingRate.Value = tmrPoll.Interval;
                EnableButtons(true);
                ShowSelStatus();
                ClearDisplay();
            }
            else
            {
                StopPoll();
                if (CurrVal.IsOpen) CurrVal.CloseComm();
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
            ShowValStatus();
            ShowCommStatus();
            EnableButtons(true);
        }
        private void btnRead_Click(object sender, EventArgs e)
        {
            EnableButtons(false);
            ReadValidator();
            ShowCommStatus();
            EnableButtons(true);
        }
        private void btnMasterInhibit_Click(object sender, EventArgs e)
        {
            CurrVal.MasterInhibit = !CurrVal.MasterInhibit;
            ShowMasterInhibit();
            ShowCommStatus();
        }
        private void btnInhibit_Click(object sender, EventArgs e)
        {
            EnableButtons(false);
            ReadBillStates();
            CurrVal.EscrowEnabled = true;
            CurrVal.SetBillInhibit(ValBillStates);
            ShowCommStatus();
            EnableButtons(true);
        }
        private void btnStack_Click(object sender, EventArgs e)
        {
            bool ots;

            ots = tmrPoll.Enabled;
            tmrPoll.Enabled = false;
            if (sender == btnStack) CurrVal.RouteBill(whValBillRoute.Stack);
            if (sender == btnEscrow) CurrVal.RouteBill(whValBillRoute.Return);
            ShowCommStatus();

            tmrPoll.Enabled = ots;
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

            for (i = 0; i < 16; i++) BillCount[i] = 0;
            UpdateCreditList();
        }

        private void btnDispense_Click(object sender, EventArgs e)
        {
            EnableButtons(false);
            bool oldenable = tmrPoll.Enabled;
            tbFailedDispense.Text = "";
            if (tmrPoll.Enabled)
            {
                tmrPoll.Enabled = false;
                Thread.Sleep(2 * tmrPoll.Interval);
            }
            CurrVal.DispenseBills((int)nudNumberOfBills.Value);
            ShowCommStatus();
            tmrPoll.Enabled = oldenable;
            EnableButtons(true);
        }

        private void btnEmergencyStop_Click(object sender, EventArgs e)
        {
            EnableButtons(false);
            int count = 0;
            CurrVal.EmergencyStop(ref count);
            tbFailedDispense.Text = count.ToString();
            ShowCommStatus();
            EnableButtons(true);
        }
        private void btnClearCounts_Click(object sender, EventArgs e)
        {
            EnableButtons(false);
            CurrVal.ClearCounts();
            ShowCommStatus();
            EnableButtons(true);
        }
        private void btnRequestStore_Click(object sender, EventArgs e)
        {
            EnableButtons(false);
            CurrVal.RequestStore();
            ShowCommStatus();
            EnableButtons(true);
        }

        private void cbInhAll1_CheckedChanged(object sender, EventArgs e)
        {
            int i;

            for (i = 0; i < 16; i++)
                cbInhibits[i].Checked = ((CheckBox)sender).Checked;
        }
        private void chkEscrow_CheckedChanged(object sender, EventArgs e)
        {
            CurrConfig.ValidatorEscrow = chkEscrow.Checked;
            CurrVal.EscrowEnabled = chkEscrow.Checked;
        }
        private void chkDispenseEnabled_CheckedChanged(object sender, EventArgs e)
        {
            CurrVal.RecyclerEnabled = chkDispenseEnabled.Checked;
            ShowCommStatus();
        }
        private void chkButtonsEnabled_CheckedChanged(object sender, EventArgs e)
        {
            CurrVal.ButtonsEnabled = chkButtonsEnabled.Checked;
            ShowCommStatus();
        }

        private void nudRecyclerNumber_ValueChanged(object sender, EventArgs e)
        {
            CurrVal.RecyclerBox = (byte)nudRecyclerNumber.Value;
            ShowInventory();
            ShowRecyclerBill();
            EnableButtons(true);
        }
        private void cbxRecyclerBill_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!Showing)
            {
                CurrVal.RecyclerBill = cbxRecyclerBill.SelectedIndex - 1;
            }
        }
        private void cbxOperatingMode_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!Showing)
            {
                switch (cbxOperatingMode.SelectedIndex)
                {
                    case 0: break;
                    case 1: CurrVal.AFDOperatingMode = whAFDOperatingMode.Game; break;
                    case 2: CurrVal.AFDOperatingMode = whAFDOperatingMode.Unload; break;
                    case 3: CurrVal.AFDOperatingMode = whAFDOperatingMode.Fill; break;
                }
            }
        }
        private void nudMaxBillCount_ValueChanged(object sender, EventArgs e)
        {
            if (!Showing)
            {
                CurrVal.MaximumRecyclerBills = (int)nudMaxBillCount.Value;
            }
        }
        private void nudRecyclerCount_ValueChanged(object sender, EventArgs e)
        {
            if (!Showing)
            {
                CurrVal.RecyclerBillCount = (int)nudRecyclerCount.Value;
            }
        }


        private void nudPollingRate_ValueChanged(object sender, EventArgs e)
        {
            tmrPoll.Interval = (int)nudPollingRate.Value;
        }

        private void tmrPoll_Tick(object sender, EventArgs e)
        {
            int i, j, cidx, EvtCnt;
            whValPollResponse[] PollResps = new whValPollResponse[whValidatorComm.MaxPollEvents];

            tmrPoll.Enabled = false;
            pollcnt++;

            #region Poll Validator Status
            CurrVal.PollValidator(ref PollResps, out EvtCnt);
            // Show polling activity
            if ((pollcnt % 2) == 0)
            {
                if (CurrVal.LastError == whCcTalkErrors.Ok)
                    sbPollAct.BackColor = Color.Green;
                else sbPollAct.BackColor = Color.Red;
            }
            else
            {
                sbPollAct.BackColor = SystemColors.Control;
            }

            // Process poll response(s)
            // 
            if (EvtCnt > 0)
            {
                sbLastPoll.Text = "";
                for (i = 0; i < EvtCnt; i++)
                {
                    // Show last poll
                    if (PollResps[i].Status == whValPollEvent.Bill)
                    {
                        cidx = PollResps[i].BillIndex;
                         sbLastPoll.Text = string.Format("{0:f2}", ValBillValues[cidx].Value) + " " + ValBillValues[cidx].ID;
                        // Show counts
                        switch (PollResps[i].BillPosition)
                        {
                            case whValBillPosition.AFD_DispenserSS1:
                            case whValBillPosition.AFD_DispenserSS2:
                            case whValBillPosition.AFD_DispenserSS3:
                            case whValBillPosition.Stacked:
                                {
                                    BillCount[cidx]++;
                                    UpdateCreditList();
                                    for (j = 0; j < mfrm.SelCreditCount; j++)
                                    {
                                        if (mfrm.GlobalCredits[j].ID == ValBillValues[cidx].ID)
                                        {
                                            mfrm.GlobalCredits[j].Total += ValBillValues[cidx].Value;
                                            mfrm.ShowCredits();
                                        }
                                    }
                                    break;
                                }
                            case whValBillPosition.Escrow:
                                {
                                    if (!CurrConfig.ValidatorEscrow)
                                    {
                                        CurrVal.RouteBill(whValBillRoute.Stack);
                                    }
                                    break;
                                }
                        }
                    }
                    else
                    {
                        if (i > 0)
                            sbLastPoll.Text += ", " + PollResps[i].Status.ToString();
                        else
                            sbLastPoll.Text += PollResps[i].Status.ToString();
                        if ((PollResps[i].Status == whValPollEvent.AFD_Locked) || (PollResps[i].Status == whValPollEvent.AFD_Unlocked))
                        {
                            ShowMasterInhibit();
                        }
                    }
                }
            }
            if ((PollResps.Length > 0) || (CurrVal.LastError != whCcTalkErrors.Ok))
            {
                ShowCommStatus();
                if (CurrVal.LastError == whCcTalkErrors.Ok)
                    SetStatus(CashDeviceStates.Polling);
                else SetStatus(CashDeviceStates.Failure);
            }
            #endregion

            #region Poll and Show Recycler Status
            if (CurrVal.RecyclerConnected) ShowInventory();
            #endregion

            tmrPoll.Enabled = true;
            EnableButtons(btnstate);
        }


     }
}