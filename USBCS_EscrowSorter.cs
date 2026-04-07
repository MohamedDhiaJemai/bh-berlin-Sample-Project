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
    public partial class EscrowSorterForm : CashDeviceForm
    {
        public EscrowSorterForm(whCcTalkComm lnkdev, USBSelConfig cconf, FrmMain mainfrm, int no)
        {
            InitializeComponent();
            CurrSorter = new whEscrowSorter();
            CurrSorter.Port = lnkdev.Port;
            CurrSorter.Address = lnkdev.Address;
            CurrSorter.ChecksumType = lnkdev.ChecksumType;
            CurrSorter.EncryptionMode = lnkdev.EncryptionMode;
            CurrSorter.InitPINCode(lnkdev.GetPINCode());
            CurrSorter.CcTalkReceiveTimeout = lnkdev.CcTalkReceiveTimeout;
            CurrSorter.MdbReceiveTimeout = lnkdev.MdbReceiveTimeout;
            CurrConfig = cconf;
            SorterNo = no;
            mfrm = mainfrm;
            currstate = CashDeviceStates.Closed;
            Category = whCcTalkCategory.EscrowSorter;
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
            tbxCoinPaths[0] = tbxCoinsPath0;
            tbxCoinPaths[1] = tbxCoinsPath1;
            tbxCoinPaths[2] = tbxCoinsPath2;
            tbxCoinPaths[3] = tbxCoinsPath3;
            tbxCoinPaths[4] = tbxCoinsPath4;
            tbxCoinPaths[5] = tbxCoinsPath5;
            tbxCoinPaths[6] = tbxCoinsPath6;
            tbxCoinPaths[7] = tbxCoinsPath7;
            tbxCoinPaths[8] = tbxCoinsPath8;
            tbxCoinPaths[9] = tbxCoinsPath9;
            chkEnables[00] = chkEnable00;
            chkEnables[01] = chkEnable01;
            chkEnables[02] = chkEnable02;
            chkEnables[03] = chkEnable03;
            chkEnables[04] = chkEnable04;
            chkEnables[05] = chkEnable05;
            chkEnables[06] = chkEnable06;
            chkEnables[07] = chkEnable07;
            chkEnables[08] = chkEnable08;
            chkEnables[09] = chkEnable09;
            chkEnables[10] = chkEnable10;
            chkEnables[11] = chkEnable11;
            chkEnables[12] = chkEnable12;
            chkEnables[13] = chkEnable13;
            chkEnables[14] = chkEnable14;
            chkEnables[15] = chkEnable15;
            #endregion
        }
        ~EscrowSorterForm()
        {
            if (CurrSorter.IsOpen) CurrSorter.CloseComm();
        }

        // Private variables
        private FrmMain mfrm;
        private whEscrowSorter CurrSorter;
        private USBSelConfig CurrConfig;
        private int SorterNo;
        private long pollcnt = 0;
        private bool pollactive = false;
        private TextBox[] tbValues, tbCurrencies, tbPaths;
        private whCoinValue[] CoinValues = new whCoinValue[16];
        private bool[] CoinEnables = new bool[16];
        private TextBox[] tbxCoinPaths = new TextBox[10];
        private CheckBox[] chkEnables = new CheckBox[16];
        private byte[] CoinPaths = new byte[16];

        private bool Showing = false;

        // Handling the Mastermode

        private void SetStatus(CashDeviceStates newst)
        {
            CashDeviceStates oldst;
            oldst = currstate;
            currstate = newst;
            if (currstate != oldst) mfrm.ShowDevicesStates();
        }
        private void ShowSorterStatus()
        {
            if (CurrSorter.IsOpen)
            {
                sbStatus.Text = "Open";
                btnOpenClose.Text = "Close Sorter";
            }
            else
            {
                sbStatus.Text = "Closed";
                btnOpenClose.Text = "Open Sorter";
            }
            Update();
        }
        private void ShowCommStatus()
        {
            sbLastError.Text = CurrSorter.LastError.ToString();
        }

        private void EscrowSorterForm_Load(object sender, EventArgs e)
        {
            Text = "Escrow Sorter " + string.Format("{0:d}", SorterNo) + ", Address " + CurrSorter.Address.ToString();
            CurrConfig.LoadWinPos(this, this.Text, false);
            cbxInsertMode.SelectedIndex = 0;
            cbxAbortMode.SelectedIndex = 0;
            EnableButtons(true);
            ShowSorterStatus();
            ClearDisplay();
        }
        private void EscrowSorterForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            e.Cancel = true;
            if (btnQuit.Enabled)
            {
                CurrConfig.SaveWinPos(this, this.Text);
                Visible = false; ;
            }
        }

        private void OpenClose()
        {
            if (CurrSorter.IsOpen)
            {
                StopPoll();
                CurrSorter.CloseComm();
                ClearDisplay();
                cbxCoinAcceleratorSetting.SelectedIndex = -1;
                if (CurrSorter.LastError == whCcTalkErrors.Ok)
                    SetStatus(CashDeviceStates.Closed);
                else SetStatus(CashDeviceStates.Failure);
            }
            else
            {
                CurrSorter.OpenComm();
                cbxCoinAcceleratorSetting.SelectedIndex = 0;
                CurrSorter.ResetDevice(1000);
                if (CurrSorter.LastError == whCcTalkErrors.Ok)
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
            if (CurrSorter.LastError == whCcTalkErrors.Ok)
                SetStatus(CashDeviceStates.Open);
            else SetStatus(CashDeviceStates.Failure);
        }
        private void StartPoll()
        {
            tmrPoll.Enabled = true;
            pollactive = true;
            btnPoll.Text = "Stop Poll";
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
            for (int i = 0; i < 16; i++)
            {
                tbValues[i].Text = "";
                tbCurrencies[i].Text = "";
                tbPaths[i].Text = "";
                chkEnables[i].Checked = false;
            }
        }
        private void ReadSorter()
        {
            ClearDisplay();
            Showing = true;
            // Read selector data
            tbManufacturer.Text = CurrSorter.Manufacturer;
            tbProductCode.Text = CurrSorter.ProductCode;
            tbVersion.Text = CurrSorter.SoftwareRevision;
            tbSerial.Text = string.Format("{0:d8}", CurrSorter.SerialNumber);

            CurrSorter.GetCoinValues(ref CoinValues);
            CurrSorter.GetSorterPaths(ref CoinPaths);
            CurrSorter.GetCoinInhibit(ref CoinEnables);
            // Display coins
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
                tbPaths[i].Text = CoinPaths[i].ToString();
                chkEnables[i].Checked = CoinEnables[i];
            }
            try
            {
                cbxMasterMode.SelectedIndex = (int)CurrSorter.MasterMode;
            }
            catch { cbxMasterMode.SelectedIndex = -1; }
            try
            {
                cbxSortingMode.SelectedIndex = (int)CurrSorter.SortingMode;
            }
            catch { cbxSortingMode.SelectedIndex = -1; }
            tbxCashValue.Text = string.Format("{0:f02}", 0.0);
            Showing = false;
        }
        private void EnableButtons(bool status)
        {
            btnQuit.Enabled = status;
            btnOpenClose.Enabled = status;
            btnRead.Enabled = status && CurrSorter.IsOpen; // && !tmrPoll.Enabled;
            btnPoll.Enabled = status && CurrSorter.IsOpen;
            if (status) Cursor.Current = Cursors.Arrow;
            else Cursor.Current = Cursors.WaitCursor;
            tmrPoll.Enabled = status && pollactive;

            btnInsert.Enabled = status && CurrSorter.IsOpen;
            btnSort.Enabled = status && CurrSorter.IsOpen;
            btnEject.Enabled = status && CurrSorter.IsOpen;

            btnRestart.Enabled = status && CurrSorter.IsOpen;
            btnPaths.Enabled = status && CurrSorter.IsOpen;
            btnStop.Enabled = status && CurrSorter.IsOpen;
            btnContinue.Enabled = status && CurrSorter.IsOpen;
            btnCancel.Enabled = status && CurrSorter.IsOpen;

            cbxCoinAcceleratorSetting.Enabled = status && CurrSorter.IsOpen;
            cbxMasterMode.Enabled = status && CurrSorter.IsOpen;
            cbxSortingMode.Enabled = status && CurrSorter.IsOpen;
            btnActivateMasterMode.Enabled = status && CurrSorter.IsOpen;
            btnFireCatapult.Enabled = status && CurrSorter.IsOpen;

            btnStartCash.Enabled = status && CurrSorter.IsOpen;
            btnPauseCash.Enabled = status && CurrSorter.IsOpen;
            btnContinueCash.Enabled = status && CurrSorter.IsOpen;
            btnAbortCash.Enabled = status && CurrSorter.IsOpen;
            btnEndCash.Enabled = status && CurrSorter.IsOpen;
            btnEndCashHold.Enabled = status && CurrSorter.IsOpen;
            btnEndCashSort.Enabled = status && CurrSorter.IsOpen;
            tbxCashValue.Enabled = status && CurrSorter.IsOpen;

            btnShutterDisable.Enabled = status && CurrSorter.IsOpen;
            btnShutteEnable.Enabled = status && CurrSorter.IsOpen;
            btnShutterAutomatic.Enabled = status && CurrSorter.IsOpen;
            btnShutterAccept.Enabled = status && CurrSorter.IsOpen;

            btnStartMotorReject.Enabled = status && CurrSorter.IsOpen;
        }

        private void btnOpenClose_Click(object sender, EventArgs e)
        {
            EnableButtons(false);
            OpenClose();
            ShowSorterStatus();
            ShowCommStatus();
            EnableButtons(true);
        }
        private void btnRead_Click(object sender, EventArgs e)
        {
            EnableButtons(false);
            ReadSorter();
            ShowCommStatus();
            EnableButtons(true);
        }
        private void btnPoll_Click(object sender, EventArgs e)
        {
            EnableButtons(false);
            if (pollactive) StopPoll(); else StartPoll();
            EnableButtons(true);
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            EnableButtons(false);
            byte coinidx = (byte)(nudInsertCoin.Value -1);
            whEscrowSorterCoinControl coinctrl = (whEscrowSorterCoinControl)(cbxInsertMode.SelectedIndex + 2);
            CurrSorter.InsertCoin(coinidx, coinctrl);
            EnableButtons(true);
        }
        private void btnFlush_Click(object sender, EventArgs e)
        {
            EnableButtons(false);
            byte path = (byte)nudFlushPath.Value;
            CurrSorter.EjectCoins(path, chkEjectEmpty.Checked);
            EnableButtons(true);
        }
        private void btnEject_Click(object sender, EventArgs e)
        {
            EnableButtons(false);
            CurrSorter.SortCoins();
            EnableButtons(true);
        }

        private void btnRestart_Click(object sender, EventArgs e)
        {
            EnableButtons(false);
            CurrSorter.Restart();
            EnableButtons(true);
        }
        private void btnPaths_Click(object sender, EventArgs e)
        {
            EnableButtons(false);
            for (int i = 0; i < 16; i++)
            {
                CoinPaths[i] = Convert.ToByte(tbPaths[i].Text);
                CoinEnables[i] = chkEnables[i].Checked;
            }
            CurrSorter.SetSorterPaths(CoinPaths);
            Thread.Sleep(100);
            CurrSorter.SetCoinInhibit(CoinEnables);
            //ReadSorter();
            EnableButtons(true);
        }
        private void btnStop_Click(object sender, EventArgs e)
        {
            EnableButtons(false);
            CurrSorter.Stop();
            EnableButtons(true);
        }
        private void btnContinue_Click(object sender, EventArgs e)
        {
            EnableButtons(false);
            CurrSorter.Continue();
            EnableButtons(true);
        }
        private void btnCancel_Click(object sender, EventArgs e)
        {
            EnableButtons(false);
            CurrSorter.Cancel();
            EnableButtons(true);
        }

        private void btnQuit_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void tmrPoll_Tick(object sender, EventArgs e)
        {
            tmrPoll.Enabled = false;
            pollcnt++;

            whEscrowSorterStatusData statusdata = new whEscrowSorterStatusData();
            // Show polling activity
            if ((pollcnt % 2) == 0)
            {
                if (CurrSorter.LastError == whCcTalkErrors.Ok)
                    sbPollAct.BackColor = Color.Green;
                else sbPollAct.BackColor = Color.Red;
            }
            else
            {
                sbPollAct.BackColor = SystemColors.Control;
            }

            #region Master Status
            if (chkPollMasterStatus.Checked)
            {
                whEscrowSorterCashStatus cashstatus = new whEscrowSorterCashStatus(true);

                CurrSorter.GetCashStatus(ref cashstatus);
                tbMasterStatusResult.Text = CurrSorter.LastError.ToString();

                tbMasterStatus.Text = cashstatus.Status.ToString();
                tbMasterCashValue.Text = string.Format("{0:f02}", cashstatus.Value);
            }
            #endregion

            #region Master Coins
            if (chkPollMasterCoins.Checked)
            {
                whEscrowSorterMasterCoins coinsdata = new whEscrowSorterMasterCoins(true);

                CurrSorter.GetCashCoins(ref coinsdata);
                tbxCoinsResult.Text = CurrSorter.LastError.ToString();

                tbxCoinsCashValue.Text = string.Format("{0:f02}", coinsdata.Value);
                tbxCoinsRejected.Text = coinsdata.RepeatAcc.ToString();
                for (int i = 0; i < 10; i++)
                {
                    tbxCoinPaths[i].Text = coinsdata.Paths[i].ToString();
                }
                tbxCoinsUnidentified.Text = coinsdata.Unidentified.ToString();
                tbxCoinsDisabled.Text = coinsdata.Disabled.ToString();
                tbxCoinsCoinJam.Text = coinsdata.CoinJam.ToString();
                tbxCoinsFollowUp.Text = coinsdata.FollowUp.ToString();
                tbxCoinsCoinOnString.Text = coinsdata.CoinOnString.ToString();
                tbxCoinsNotReady.Text = coinsdata.NotReady.ToString();
                tbxCoinsMotorReject.Text = coinsdata.MotorReject.ToString();
                tbxCoinsUndueAcc.Text = coinsdata.UndueAcc.ToString();
                tbxCoinsRepeatAcc.Text = coinsdata.RepeatAcc.ToString();
                tbxCoinsUnknown.Text = coinsdata.Unknown.ToString();
            }
            #endregion

            #region Normal Poll
            CurrSorter.PollSorter(ref statusdata);
            sbLastPoll.Text = statusdata.Status.ToString();
            tbAntiPinStatus.Text = "";
            tbCoinAcceleratorStatus.Text = "";
            if (CurrSorter.LastError == whCcTalkErrors.Ok)
            {
                tbAntiPinStatus.Text = statusdata.AntiPinStatus.ToString();
                tbCoinAcceleratorStatus.Text = statusdata.CoinAcceleratorStatus.ToString();
            }
            #endregion

            tmrPoll.Enabled = true;
        }

        private void cbxCoinAcceleratorSetting_SelectedIndexChanged(object sender, EventArgs e)
        {
            EnableButtons(false);
            switch (cbxCoinAcceleratorSetting.SelectedIndex)
            {
                case -1:
                    break;
                case 0:
                    CurrSorter.SetupCoinAccelerator(whCoinAcceleratorSetting.Disabled);
                    break;
                case 1:
                    CurrSorter.SetupCoinAccelerator(whCoinAcceleratorSetting.Auto);
                    break;
                case 2:
                    CurrSorter.SetupCoinAccelerator(whCoinAcceleratorSetting.Enable);
                    break;
            }
            EnableButtons(true);
        }

        private void btnFireCatapult_Click(object sender, EventArgs e)
        {
            EnableButtons(false);
            CurrSorter.SetupCoinAccelerator(whCoinAcceleratorSetting.Eject);
            EnableButtons(true);
        }

        private void btnStartMotorReject_Click(object sender, EventArgs e)
        {
            EnableButtons(false);
            CurrSorter.StartMotorReject();
            EnableButtons(true);
        }

        private void chkPollMasterStatus_CheckedChanged(object sender, EventArgs e)
        {
            tbMasterStatusResult.Text = "";
            tbMasterStatus.Text = "";
            tbMasterCashValue.Text = "";
        }

        // Master Mode
        private void btnActivateMasterMode_Click(object sender, EventArgs e)
        {
            EnableButtons(false);
            whEscrowSorterMasterMode mode = (whEscrowSorterMasterMode)cbxMasterMode.SelectedIndex;
            whEscrowSortingMode sortingmode = (whEscrowSortingMode)cbxSortingMode.SelectedIndex;
            whEscrowSorterAdvancedControlFlags controlflags = whEscrowSorterAdvancedControlFlags.None;
            if (chkChamberMonitoring.Checked)
            {
                controlflags = controlflags | whEscrowSorterAdvancedControlFlags.ChamberMonitoring;
            }
            if (chkChamberMonitoringReady.Checked)
            {
                controlflags = controlflags | whEscrowSorterAdvancedControlFlags.ChamberMonitoringReady;
            }
            if (mode != whEscrowSorterMasterMode.Slave)
            {
                chkPollMasterStatus.Checked = true;
                chkPollMasterCoins.Checked = true;
            }
            CurrSorter.SetMasterMode(mode, whEscrowSorterMasterErrorFlags.None, sortingmode, controlflags);
            sbLastPoll.Text = CurrSorter.LastError.ToString();
            EnableButtons(true);
        }

        private void btnStartCash_Click(object sender, EventArgs e)
        {
            EnableButtons(false);
            double cashvalue = 0.0;

            try
            {
                cashvalue = double.Parse(tbxCashValue.Text);
            }
            catch { cashvalue = 0.0; }
            CurrSorter.StartCash(cashvalue);
            tbxCashResult.Text = CurrSorter.LastError.ToString();

            EnableButtons(true);
        }
        private void btnPauseCash_Click(object sender, EventArgs e)
        {
            EnableButtons(false);
            CurrSorter.PauseCash();
            tbxCashResult.Text = CurrSorter.LastError.ToString();
            EnableButtons(true);
        }
        private void btnContinueCash_Click(object sender, EventArgs e)
        {
            EnableButtons(false);
            CurrSorter.ContinueCash();
            tbxCashResult.Text = CurrSorter.LastError.ToString();
            EnableButtons(true);
        }
        private void btnEndCash_Click(object sender, EventArgs e)
        {
            EnableButtons(false);
            CurrSorter.EndCash();
            tbxCashResult.Text = CurrSorter.LastError.ToString();
            EnableButtons(true);
        }
        private void btnEndCashHold_Click(object sender, EventArgs e)
        {
            EnableButtons(false);
            CurrSorter.EndCash(whEscrowSorterEndCashMode.Hold);
            tbxCashResult.Text = CurrSorter.LastError.ToString();
            EnableButtons(true);
        }
        private void btnEndCashSort_Click(object sender, EventArgs e)
        {
            EnableButtons(false);
            CurrSorter.EndCash(whEscrowSorterEndCashMode.Sort);
            tbxCashResult.Text = CurrSorter.LastError.ToString();
            EnableButtons(true);
        }

        private void btnAbortCash_Click(object sender, EventArgs e)
        {
            whEsrcowSorterAbortMode amode = (whEsrcowSorterAbortMode)cbxAbortMode.SelectedIndex; ;

            EnableButtons(false);
            CurrSorter.AbortCash(amode);
            tbxCashResult.Text = CurrSorter.LastError.ToString();
            EnableButtons(true);
        }

        private void btnShutterDisable_Click(object sender, EventArgs e)
        {
            EnableButtons(false);
            CurrSorter.AntiPinControl(whTWSAntiPinCommand.Disable);
            EnableButtons(true);
        }

        private void btnShutteEnable_Click(object sender, EventArgs e)
        {
            EnableButtons(false);
            CurrSorter.AntiPinControl(whTWSAntiPinCommand.Enable);
            EnableButtons(true);
        }

        private void btnShutterAutomatic_Click(object sender, EventArgs e)
        {
            EnableButtons(false);
            CurrSorter.AntiPinControl(whTWSAntiPinCommand.Automatic);
            EnableButtons(true);
        }

        private void cbxSortingMode_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnShutterAccept_Click(object sender, EventArgs e)
        {
            EnableButtons(false);
            CurrSorter.AntiPinControl(whTWSAntiPinCommand.Accept);
            EnableButtons(true);
        }

        private void chkAntiPinHold_CheckedChanged(object sender, EventArgs e)
        {
            if (chkAntiPinHold.Checked)
            {
                CurrSorter.AntiPinFeatures = CurrSorter.AntiPinFeatures | whAntiPinFeatures.Hold;
            }
            else
            {
                CurrSorter.AntiPinFeatures = CurrSorter.AntiPinFeatures | whAntiPinFeatures.Hold;
            }
        }

      }
}