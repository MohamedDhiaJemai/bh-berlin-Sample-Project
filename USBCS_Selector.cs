//#define RESET_BUTTON
//#define INITIAL_ENCRYPTION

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
    // Delegates
    public delegate bool whCoinNotification(whSelPollResponse resp);

    public partial class SelectorForm : CashDeviceForm
    {
        public SelectorForm(whCcTalkComm lnkdev, USBSelConfig cconf, FrmMain mainfrm, int no)
        {
            InitializeComponent();
            CurrSel = new whSelectorComm();
            CurrSel.Port = lnkdev.Port;
            CurrSel.Address = lnkdev.Address;
            CurrSel.ChecksumType = lnkdev.ChecksumType;
            CurrSel.EncryptionMode = lnkdev.EncryptionMode;
            CurrSel.InitPINCode(lnkdev.GetPINCode());
            CurrSel.CcTalkReceiveTimeout = lnkdev.CcTalkReceiveTimeout;
            CurrSel.MdbReceiveTimeout = lnkdev.MdbReceiveTimeout;
            CurrConfig = cconf;
            SelNo = no;
            mfrm = mainfrm;
            currstate = CashDeviceStates.Closed;
            Category = whCcTalkCategory.CoinSelector;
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
            tbPaths = new TextBox[16];
            tbPaths[00] = tbPath00;
            tbPaths[01] = tbPath01;
            tbPaths[02] = tbPath02;
            tbPaths[03] = tbPath03;
            tbPaths[04] = tbPath04;
            tbPaths[05] = tbPath05;
            tbPaths[06] = tbPath06;
            tbPaths[07] = tbPath07;
            tbPaths[08] = tbPath08;
            tbPaths[09] = tbPath09;
            tbPaths[10] = tbPath10;
            tbPaths[11] = tbPath11;
            tbPaths[12] = tbPath12;
            tbPaths[13] = tbPath13;
            tbPaths[14] = tbPath14;
            tbPaths[15] = tbPath15;
            cbOverrides = new CheckBox[8];
            cbOverrides[00] = cbOverride00;
            cbOverrides[01] = cbOverride01;
            cbOverrides[02] = cbOverride02;
            cbOverrides[03] = cbOverride03;
            cbOverrides[04] = cbOverride04;
            cbOverrides[05] = cbOverride05;
            cbOverrides[06] = cbOverride06;
            cbOverrides[07] = cbOverride07;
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
        ~SelectorForm()
        {
            if (CurrSel.IsOpen) CurrSel.CloseComm();
        }

        public event whCoinNotification HandleSelectorCoin;

        // Private variables
        private FrmMain mfrm;
        private whSelectorComm CurrSel;
        private USBSelConfig CurrConfig;
        private int SelNo;
        private long pollcnt = 0;
        private bool accvalid = false;
        private bool pollactive = false;
        private TextBox[] tbValues, tbCurrencies, tbPaths;
        private CheckBox[] cbOverrides, cbInhibits;
        private bool[] SorterOverrides = new bool[8];
        // Selector Coins
        private whCoinValue[] SelCoinValues = new whCoinValue[16];
        private whSelCoinStatus[] SelCoinStates = new whSelCoinStatus[16];
        private int[] CoinCount = new int[16];

        // Private Methods
        private bool ReadKeyData(TextBox tbInput, ref byte[] KeyData)
        {
            bool res = true;

            string[] bytestrs = tbInput.Text.Split(' ');
            KeyData = new byte[8];

            res = bytestrs.Length >= 8;
            if (res)
            {
                for (int i = 0; i < 8; i++)
                {
                    try
                    {
                        KeyData[i] = Convert.ToByte("0x" + bytestrs[i], 16);
                    }
                    catch { res = false; }
                    if (!res) break;
                }
            }
            return res;
        }

        private void SetStatus(CashDeviceStates newst)
        {
            CashDeviceStates oldst;
            oldst = currstate;
            currstate = newst;
            if (currstate != oldst) mfrm.ShowDevicesStates();
        }
        private void ShowSelStatus()
        {
            if (CurrSel.IsOpen)
            {
                sbStatus.Text = "Open";
                btnOpenClose.Text = "Close Selector";
            }
            else
            {
                sbStatus.Text = "Closed";
                btnOpenClose.Text = "Open Selector";
            }
        }
        private void ShowCommStatus()
        {
            sbLastError.Text = CurrSel.LastError.ToString();
        }
        private void ShowCreditList()
        {
            int i;
            lvCredits.Items.Clear();
            for (i = 0; i < 16; i++)
            {
                if (SelCoinValues[i].Value > 0.0001)
                {
                    string[] newItems = new string[] 
                    {
                        "",
                        string.Format("{0:d}", i + 1),
                        SelCoinValues[i].ID,
                        string.Format("{0:f2}", SelCoinValues[i].Value),
                        string.Format("{0:d}", CoinCount[i]),
                        string.Format("{0:f2}", SelCoinValues[i].Value * CoinCount[i]),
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
        private void ShowMasterInhibit()
        {
            if (CurrSel.MasterInhibit)
                btnMasterInhibit.Text = "Reset Master Inhibit";
            else btnMasterInhibit.Text = "Set Master Inhibit";
        }
        private void UpdateCreditList()
        {
            int i;

            for (i = 0; i < 16; i++)
            {
                lvCredits.Items[i].SubItems[4].Text = string.Format("{0:d}", CoinCount[i]);
                lvCredits.Items[i].SubItems[5].Text = string.Format("{0:f2}", SelCoinValues[i].Value * CoinCount[i]);
            }
        }
        private void ReadCoinStates()
        {
            int i;
            for (i = 0; i < 16; i++)
            {
                SelCoinStates[i].Inhibit = cbInhibits[i].Checked;
                try
                {
                    SelCoinStates[i].SorterPath = Convert.ToByte(tbPaths[i].Text);
                }
                catch { };
            }
            for (i = 0; i < 8; i++)
            {
                SorterOverrides[i] = cbOverrides[i].Checked;
            }
        }
        private void OpenClose()
        {
            if (CurrSel.IsOpen)
            {
                StopPoll();
                CurrSel.CloseComm();
                ClearDisplay();
                ClearEncryptionDisplay();
                if (CurrSel.LastError == whCcTalkErrors.Ok)
                    SetStatus(CashDeviceStates.Closed);
                else SetStatus(CashDeviceStates.Failure);
            }
            else
            {
                CurrSel.OpenComm();
#if DES_SUPPORT
                if (CurrSel.EncryptionMode == whCcTalkEncryption.None)
                {
                    CurrSel.EncryptionSupport = new whCcEncryptionSupport(true);
                }

                //CurrSel.EncryptionSupport.OperatingMode = whOperatingMode.Trusted;
                ////CurrSel.EncryptionSupport.ProtocolLevel = whCcTalkEncryption.McBnv;
                //CurrSel.EncryptionSupport.ProtocolKeySize = 24;
                //CurrSel.EncryptionSupport.BnvKey = new byte[] { 5, 6, 6, 5, 8, 2 };
                //CurrSel.EncryptionSupport.CommandLevel = whCcTalkCryptography.DES;
                //CurrSel.EncryptionSupport.CommandKeySize = 64;
                //CurrSel.EncryptionSupport.BlockSize = 64;
                //CurrSel.EncryptionSupport.DESKey = new byte[] { 0xcf, 0xd9, 0x15, 0x0e, 0x25, 0x08, 0x57, 0x31 };
                //CurrSel.InitDESEncryption();
#else
#endif
                ShowEncryptionSupport();
                CurrSel.ResetDevice(100);
                if (CurrSel.LastError == whCcTalkErrors.Ok)
                    SetStatus(CashDeviceStates.Open);
                else SetStatus(CashDeviceStates.Failure);
            }
        }
        private void StopPoll()
        {
            tmrPoll.Enabled = false;
            pollactive = false;
            btnPoll.Text = "Start Poll";
            sbPollAct.BackColor = SystemColors.Control;
            pollcnt = 0;
            if (CurrSel.LastError == whCcTalkErrors.Ok)
                SetStatus(CashDeviceStates.Open);
            else SetStatus(CashDeviceStates.Failure);
        }
        private void StartPoll()
        {
            tmrPoll.Interval = (int)nudPollingRate.Value;
            tmrPoll.Enabled = true;
            pollactive = true;
            btnPoll.Text = "Stop Poll";
            pollcnt = 0;
        }
        private void ClearEncryptionDisplay()
        {
            tbOperatingMode.Text = "";
            tbProtocolLevel.Text = "";
            tbProtocolKeySize.Text = "";
            tbProtocolKey.Text = "";

            tbCommandLevel.Text = "";
            tbCommandKeySize.Text = "";
            tbCommandBlockSize.Text = "";
            tbCurrentKey.Text = "";

        }
        private void ClearDisplay()
        {
            int i;

            tbManufacturer.Text = "";
            tbProductCode.Text = "";
            tbVersion.Text = "";
            tbSerial.Text = "";
            tbCustomerID.Text = "";
            sbLastError.Text = "";
            sbLastPoll.Text = "";
            lvCredits.Items.Clear();
            for (i = 0; i < 16; i++)
            {
                tbValues[i].Text = "";
                tbCurrencies[i].Text = "";
                tbPaths[i].Text = "0";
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
            for (i = 0; i < 8; i++)
            {
                cbOverrides[i].Checked = false;
            }
            cbInhAll0.Checked = false;
            cbInhAll1.Checked = false;
            accvalid = false;
            Update();
        }
        private void ReadEncryptionSupport()
        {
            ClearEncryptionDisplay();
            // Get Encryption Support
            CurrSel.GetEncryptionSupport();
            ShowCommStatus();
        }
        private void ShowEncryptionSupport()
        {
            tbOperatingMode.Text = CurrSel.EncryptionSupport.OperatingMode.ToString();
            tbProtocolLevel.Text = CurrSel.EncryptionSupport.ProtocolLevel.ToString(); ;
            tbProtocolKeySize.Text = CurrSel.EncryptionSupport.ProtocolKeySize.ToString(); ;
            tbProtocolKey.Text = "";
            for (int i = 0; i < CurrSel.EncryptionSupport.BnvKey.Length; i++)
            {
                tbProtocolKey.Text += string.Format("{0:X1} ", CurrSel.EncryptionSupport.BnvKey[i]);
            }

            tbCommandLevel.Text = CurrSel.EncryptionSupport.CommandLevel.ToString(); ;
            tbCommandKeySize.Text = CurrSel.EncryptionSupport.CommandKeySize.ToString();
            tbCommandBlockSize.Text = CurrSel.EncryptionSupport.BlockSize.ToString(); ;
            tbCurrentKey.Text = "";
            for (int i = 0; i < CurrSel.EncryptionSupport.DESKey.Length; i++)
            {
                tbCurrentKey.Text += string.Format("{0:X02} ", CurrSel.EncryptionSupport.DESKey[i]);
            }

        }
        
        private void ReadSelector()
        {
            bool fnd;
            whSelPollResponse pollresp = new whSelPollResponse();

            ClearDisplay();
            // Read selector data
            tbManufacturer.Text = CurrSel.Manufacturer;
            tbProductCode.Text = CurrSel.ProductCode;
            tbVersion.Text = CurrSel.SoftwareRevision;
            tbSerial.Text = string.Format("{0:d8}", CurrSel.SerialNumber);
            tbCustomerID.Text = string.Format("{0:d8}", CurrSel.CustomerID);
            CurrSel.GetCoinValues(ref SelCoinValues);
            CurrSel.GetCoinStates(ref SelCoinStates);
            // Display coins
            for (int i = 0; i < 16; i++)
            {
                if (SelCoinValues[i].Value > 0.0001)
                {
                    string fmtstr = "{0:f" + SelCoinValues[i].Decimals + "}";
                    tbValues[i].Text = string.Format(fmtstr, SelCoinValues[i].Value);
                    tbCurrencies[i].Text = SelCoinValues[i].ID;
                }
                else
                {
                    tbValues[i].Text = "";
                    tbCurrencies[i].Text = "";
                }

                cbInhibits[i].Checked = SelCoinStates[i].Inhibit;
                tbPaths[i].Text = SelCoinStates[i].SorterPath.ToString();
            }
            CurrSel.GetSorterOverride(ref SorterOverrides);
            for (int i = 0; i < 8; i++)
            {
                cbOverrides[i].Checked = SorterOverrides[i];
            }
            tbPathDefault.Text = CurrSel.DefaulPath.ToString();
            ShowCommStatus();
            // Build credit list;
            for (int i = 0; i < 16; i++)
            {
                if (SelCoinValues[i].Value > 0.0001)
                {
                    // Add to global credit list
                    fnd = false;
                    for (int j = 0; j < mfrm.SelCreditCount; j++)
                    {
                        if (mfrm.GlobalCredits[j].ID == SelCoinValues[i].ID)
                        {
                            fnd = true;
                            break;
                        }
                    }
                    if (!fnd)
                    {
                        mfrm.SelCreditCount++;
                        mfrm.GlobalCredits[mfrm.SelCreditCount - 1].ID = SelCoinValues[i].ID;
                        mfrm.GlobalCredits[mfrm.SelCreditCount - 1].Total = 0;
                    }
                }
            }
            // Pre coin info supported?
            chkPreCoinInfoSupported.Enabled = chkPreCoinInfoSupported.Enabled && (CurrSel.PollPreCoinInfo(ref pollresp) == whCcTalkErrors.Ok);

            accvalid = CurrSel.LastError == whCcTalkErrors.Ok;
            ShowMasterInhibit();
            ShowCreditList();
            mfrm.ShowCredits();
        }
        private void EnableButtons(bool status)
        {
            btnQuit.Enabled = status;
            btnOpenClose.Enabled = status;
            btnRead.Enabled = status && CurrSel.IsOpen; // && !tmrPoll.Enabled;
            btnPoll.Enabled = status && CurrSel.IsOpen;
            btnMasterInhibit.Enabled = status && CurrSel.IsOpen; // && !tmrPoll.Enabled;
            btnInhibit.Enabled = status && CurrSel.IsOpen; // && !tmrPoll.Enabled;
            btnOverride.Enabled = status && CurrSel.IsOpen; // && !tmrPoll.Enabled;
            btnPaths.Enabled = status && CurrSel.IsOpen; // && !tmrPoll.Enabled;
            tmrPoll.Enabled = status && pollactive;

            btnCollect.Enabled = status && CurrSel.IsOpen;
            btnReturn.Enabled = status && CurrSel.IsOpen;

            btnGetEncryption.Enabled = status && CurrSel.IsOpen;
            btnApplyKey.Enabled = status && CurrSel.IsOpen;
            btnVerifyKey.Enabled = status && CurrSel.IsOpen;
            btnSwitchKey.Enabled = status && CurrSel.IsOpen;

            for (int i = 0; i < 16; i++)
                tbPaths[i].Enabled = status && CurrSel.IsOpen;
            for (int i = 0; i < 8; i++)
                cbOverrides[i].Enabled = status && CurrSel.IsOpen;

            tbCurrentKey.Enabled = status && CurrSel.IsOpen;
            tbNewKey.Enabled = status && CurrSel.IsOpen;
            tbPathDefault.Enabled = status && CurrSel.IsOpen;

            chkPreCoinInfoSupported.Enabled = status && CurrSel.IsOpen;

            if (status) Cursor.Current = Cursors.Arrow;
            else Cursor.Current = Cursors.WaitCursor;
        }

        // Events
        private void SelectorForm_Load(object sender, EventArgs e)
        {
#if RESET_BUTTON
            btnPaths.Text = "Reset";
#else
            btnPaths.Text = "Set Paths";
#endif
            Text = "Selector " + string.Format("{0:d}", SelNo) + ", Address " + CurrSel.Address.ToString();
            CurrConfig.LoadWinPos(this, this.Text, false);
            nudPollingRate.Value = tmrPoll.Interval;
            EnableButtons(true);
            ShowSelStatus();
            ClearDisplay();
#if DES_SUPPORT
            ClearEncryptionDisplay();
#else
            tcCoins.TabPages.Remove(tpgEncryption);
#endif
        }
        private void SelectorForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            e.Cancel = true;
            if (btnQuit.Enabled)
            {
                CurrConfig.SaveWinPos(this, this.Text);
                Visible = false; ;
            }
        }
        private void SelectorForm_VisibleChanged(object sender, EventArgs e)
        {
            /*
            if (Visible)
            {
                Text = "Selector " + string.Format("{0:d}", SelNo);
                nudPollingRate.Value = tmrPoll.Interval;
                EnableButtons(true);
                ShowSelStatus();
                ClearDisplay();
            }
            else
            {
                StopPoll();
                if (CurrSel.IsOpen) CurrSel.CloseComm();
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
            ReadSelector();
            ShowCommStatus();
            EnableButtons(true);
        }
        private void btnMasterInhibit_Click(object sender, EventArgs e)
        {
            CurrSel.MasterInhibit = !CurrSel.MasterInhibit;
            ShowMasterInhibit();
        }
        private void btnInhibit_Click(object sender, EventArgs e)
        {
            EnableButtons(false);
            ReadCoinStates();
            CurrSel.SetCoinInhibit(SelCoinStates);
            EnableButtons(true);
        }
        private void btnOverride_Click(object sender, EventArgs e)
        {
            EnableButtons(false);
            ReadCoinStates();
            CurrSel.SetSorterOverride(SorterOverrides);
            EnableButtons(true);
        }
        private void btnPaths_Click(object sender, EventArgs e)
        {
            EnableButtons(false);
#if RESET_BUTTON
            //CurrSel.ResetDevice(5); ;
            CurrSel.SendBreak();
#else
            ReadCoinStates();
            CurrSel.SetCoinSorterPaths(SelCoinStates);
            try
            {
                int defpath = Convert.ToByte(tbPathDefault.Text);
                CurrSel.DefaulPath = defpath;
            }
            catch { };

#endif
            EnableButtons(true);
        }
        private void btnPoll_Click(object sender, EventArgs e)
        {
            EnableButtons(false);
            if (pollactive) StopPoll(); else StartPoll();
            EnableButtons(true);
        }
        private void btnClearCredits_Click(object sender, EventArgs e)
        {
            int i;

            for (i = 0; i < 16; i++) CoinCount[i] = 0;
            UpdateCreditList();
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
            int i, j, cidx, EvtCnt = 0; ;
            whSelPollResponse[] PollResps = new whSelPollResponse[whSelectorComm.MaxPollEvents];
            whSelPollResponse PollResp = new whSelPollResponse();

            tmrPoll.Enabled = false;
            pollcnt++;

            if (chkPreCoinInfoSupported.Checked)
            {
                CurrSel.PollPreCoinInfo(ref PollResp);
                if (PollResp.CoinInserted)
                {
                    if (HandleSelectorCoin != null)
                    {
                        HandleSelectorCoin(PollResp);
                    }
                }
            }
            if (!chkPreCoinInfoSupported.Checked || !PollResp.CoinInserted)
            {
                CurrSel.PollSelector(ref PollResps, out EvtCnt);
            }
            // Show polling activity
            if ((pollcnt % 2) == 0)
            {
                if (CurrSel.LastError == whCcTalkErrors.Ok)
                {
                    sbPollAct.BackColor = Color.Green;
                }
                else
                {
                    sbPollAct.BackColor = Color.Red;
                }
            }
            else
            {
                sbPollAct.BackColor = SystemColors.Control;
            }

            // Process poll response(s)
            if (EvtCnt > 0)
            {
                for (i = 0; i < EvtCnt; i++)
                {
                    // Show last poll
                    if (PollResps[i].Status == whSelPollEvent.Coin)
                    {
                        cidx = PollResps[i].CoinIndex;
                        sbLastPoll.Text = string.Format("{0:f2} {1}, Path {2:d1}", SelCoinValues[cidx].Value, SelCoinValues[cidx].ID, PollResps[i].CoinPath);
                        // Show counts
                        CoinCount[cidx]++;
                        UpdateCreditList();
                        for (j = 0; j < mfrm.SelCreditCount; j++)
                        {
                            if (mfrm.GlobalCredits[j].ID == SelCoinValues[cidx].ID)
                            {
                                mfrm.GlobalCredits[j].Total += SelCoinValues[cidx].Value;
                                mfrm.ShowCredits();
                            }
                        }
                    }
                    else
                    {
                        sbLastPoll.Text = PollResps[i].Status.ToString();
                    }
                    if (!chkPreCoinInfoSupported.Checked && PollResps[i].CoinInserted)
                    {
                        // Notify other windows
                        if (HandleSelectorCoin != null)
                        {
                            HandleSelectorCoin(PollResps[i]);
                        }
                    }
                }
            }
            if ((PollResps.Length > 0) || (CurrSel.LastError != whCcTalkErrors.Ok))
            {
                ShowCommStatus();
                if (CurrSel.LastError == whCcTalkErrors.Ok)
                    SetStatus(CashDeviceStates.Polling);
                else SetStatus(CashDeviceStates.Failure);
            }
            tmrPoll.Enabled = true;
        }

        private void btnCollect_Click(object sender, EventArgs e)
        {
            EnableButtons(false);
            CurrSel.SetupEscrow(whEscrowState.Collect);
            EnableButtons(true);
        }
        private void btnReturn_Click(object sender, EventArgs e)
        {
            EnableButtons(false);
            CurrSel.SetupEscrow(whEscrowState.Return);
            EnableButtons(true);
        }

        // DES Verschlüsselung
        private void btnGetEncryption_Click(object sender, EventArgs e)
        {
            EnableButtons(false);
            ClearEncryptionDisplay();
            ReadEncryptionSupport();
            ShowEncryptionSupport();
            ShowCommStatus();
            //if (CurrSel.EncryptionSupport.OperatingMode == whOperatingMode.Trusted) CurrSel.ResetDevice(50);
            EnableButtons(true);
        }
        private void btnVerifyKey_Click(object sender, EventArgs e)
        {
            EnableButtons(false);
            ReadKeyData(tbCurrentKey, ref CurrSel.EncryptionSupport.DESKey);
            CurrSel.VerifyDESKey();
            ShowCommStatus();
            EnableButtons(true);
        }
        private void btnApplyKey_Click(object sender, EventArgs e)
        {
            EnableButtons(false);
            byte[] deskey = new byte[8];
            ReadKeyData(tbCurrentKey, ref deskey);
            CurrSel.InitDESEncryption(deskey);
            ShowCommStatus();
            EnableButtons(true);
        }
        private void btnSwitchKey_Click(object sender, EventArgs e)
        {
            EnableButtons(false);
            byte[] oldkey = new byte[8];
            byte[] newkey = new byte[8];
            ReadKeyData(tbCurrentKey, ref oldkey);
            ReadKeyData(tbNewKey, ref newkey);
            CurrSel.InitDESEncryption(oldkey);
            CurrSel.SwitchDESKey(newkey);
            ShowCommStatus();
            if (CurrSel.LastError == whCcTalkErrors.Ok) CurrSel.InitDESEncryption(newkey);
            EnableButtons(true);
        }

    }
}