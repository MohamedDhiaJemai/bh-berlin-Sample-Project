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
    public partial class PeripheralForm : CcTalkDevices.CashDeviceForm
    {
        public PeripheralForm(whCcTalkComm lnkdev, USBSelConfig cconf, FrmMain mainfrm, int no)
        {
            InitializeComponent();
            CurrPeri = new whPeripheralComm();
            CurrPeri.Port = lnkdev.Port;
            CurrPeri.Address = lnkdev.Address;
            CurrPeri.ChecksumType = lnkdev.ChecksumType;
            CurrPeri.EncryptionMode = lnkdev.EncryptionMode;
            CurrPeri.InitPINCode(lnkdev.GetPINCode());
            CurrPeri.CcTalkReceiveTimeout = lnkdev.CcTalkReceiveTimeout;
            CurrPeri.MdbReceiveTimeout = lnkdev.MdbReceiveTimeout;
            CurrConfig = cconf;
            PerNo = no;
            mfrm = mainfrm;
            Category = whCcTalkCategory.Peripheral;
        }
        ~PeripheralForm()
        {
            if (CurrPeri.IsOpen) CurrPeri.CloseComm();
        }

        // Private variables
        private FrmMain mfrm;
        private whPeripheralComm CurrPeri;
        private USBSelConfig CurrConfig;
        private whDongleFeatures Features;
        private whDongleIOPortUsage IOPortUsage;
        private int PerNo;
        private long pollcnt = 0;
        private bool accvalid = false;
        private bool bttnsstate = false;
        private bool showing = false;

        private TextBox[] tbSwitches = new TextBox[8];
        private ComboBox[] cbxLedStates = new ComboBox[8];
        private NumericUpDown[] nudFlashPeriods = new NumericUpDown[8];
        private CheckBox[] chkSetSyncFlashs = new CheckBox[8];

        private ComboBox[] cbxIoModes = new ComboBox[8];
        private CheckBox[] chkSetIos = new CheckBox[8];
        private NumericUpDown[] nudLbDebounces = new NumericUpDown[8];
        private TextBox[] tbxGetIos = new TextBox[8];
        private TextBox[] tbxLbCovereds = new TextBox[8];

        whPeripheralStatus perstat = new whPeripheralStatus(true);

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
            tbAntiPinStatus.Text = "";
            tbAntiPinSetup.Text = "";
            tbEscrowFlaps.Text = "";
            tbEscrowSwitch.Text = "";
            tbMotorRejectSwitch.Text = "";
        }
        private void ShowPayStatus()
        {
            if (CurrPeri.IsOpen)
            {
                sbStatus.Text = "Open";
                btnOpenClose.Text = "Close Dongle";
            }
            else
            {
                sbStatus.Text = "Closed";
                btnOpenClose.Text = "Open Dongle";
            }
        }
        private void ShowCommStatus()
        {
            sbLastError.Text = CurrPeri.LastError.ToString();
        }
        private void OpenClose()
        {
            tclVariants.SelectedTab = tpgCommon;
            if (CurrPeri.IsOpen)
            {
                StopPoll();
                ClearDisplay();
                ClearPollDisplay();
                cbxAntiPinSetting.SelectedIndex = -1;
                CurrPeri.CloseComm();
                if (CurrPeri.LastError == whCcTalkErrors.Ok)
                {
                    SetStatus(CashDeviceStates.Closed);
                }
                else
                {
                    SetStatus(CashDeviceStates.Failure);
                    cbxAntiPinSetting.SelectedIndex = -1;
                }
            }
            else
            {
                CurrPeri.OpenComm();
                CurrPeri.ResetDevice(100);
                if (CurrPeri.LastError == whCcTalkErrors.Ok)
                {
                    cbxAntiPinSetting.SelectedIndex = 0;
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
            if (CurrPeri.LastError == whCcTalkErrors.Ok)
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
            tbFeatures.Text = "";
            sbLastError.Text = "";
            sbLastPoll.Text = "";
            tbIoPortUsage.Text = "";
            tbDispenserType.Text = "";
            accvalid = false;
            for (int i = 0; i < 8; i++)
            {
                tbSwitches[i].Text = "";
                tbSwitches[i].BackColor = SystemColors.Control;
                tbSwitches[i].ForeColor = SystemColors.WindowText;
                cbxLedStates[i].SelectedIndex = -1;
                tbxGetIos[i].Text = "";
                tbxGetIos[i].BackColor = SystemColors.Control;
                tbxGetIos[i].ForeColor = SystemColors.WindowText;
                cbxIoModes[i].SelectedIndex = 0;
            }
            // Update();
        }
        private void ReadPeripheral()
        {
            showing = true;
            ClearDisplay();
            // Read selector data
            tbManufacturer.Text = CurrPeri.Manufacturer;
            tbProductCode.Text = CurrPeri.ProductCode;
            tbVersion.Text = CurrPeri.SoftwareRevision;
            tbSerial.Text = string.Format("{0:d8}", CurrPeri.SerialNumber);
            Features = CurrPeri.Features;
            IOPortUsage = CurrPeri.IOPortUsage;
            tbFeatures.Text = Features.ToString();
            tbDispenserType.Text = CurrPeri.DispenserType.ToString();
            tbIoPortUsage.Text = IOPortUsage.ToString();
            ShowCommStatus();
            accvalid = CurrPeri.LastError == whCcTalkErrors.Ok;
            if ((Features & whDongleFeatures.LEDs) == whDongleFeatures.LEDs)
            {
                for (int i = 0; i < 8; i++)
                {
                    cbxLedStates[i].SelectedIndex = 0;
                    CurrPeri.SetLEDState(i, whLEDStatus.Off, 0);
                }
            }
            cbxRelayState.SelectedIndex = 0;
            showing = false;
        }
        private void EnableButtons(bool status)
        {
            btnQuit.Enabled = status;
            btnOpenClose.Enabled = status;
            btnRead.Enabled = status && CurrPeri.IsOpen && !tmrPoll.Enabled;
            btnPoll.Enabled = status && CurrPeri.IsOpen;
            btnSetSyncFlash.Enabled = status && CurrPeri.IsOpen;
            btnMotorReject.Enabled = status && CurrPeri.IsOpen;
            btnCollectCoins.Enabled = status && CurrPeri.IsOpen && (tmrPoll.Enabled && (perstat.EscrowFlaps == whEscrowState.Closed));
            btnReturnCoins.Enabled = status && CurrPeri.IsOpen && (tmrPoll.Enabled && (perstat.EscrowFlaps == whEscrowState.Closed));
            cbxAntiPinSetting.Enabled = status;
            btnPayOut.Enabled = status && CurrPeri.IsOpen && CurrPeri.DispenserSupported;
            btnStopPayout.Enabled = status && CurrPeri.IsOpen && CurrPeri.DispenserSupported;
            nudNumberOfCards.Enabled = status && CurrPeri.DispenserSupported;
            bool enableit = status && ((Features & whDongleFeatures.LEDs) == whDongleFeatures.LEDs) && CurrPeri.IsOpen;
            bool enableio = status && ((Features & whDongleFeatures.MultiIO) == whDongleFeatures.MultiIO) && CurrPeri.IsOpen;
            bool enablelb = status && ((Features & whDongleFeatures.LightBarriers) == whDongleFeatures.LightBarriers) && CurrPeri.IsOpen;
            for (int i = 0; i < 8; i++)
            {
                cbxLedStates[i].Enabled = enableit;
                nudFlashPeriods[i].Enabled = enableit;
                chkSetSyncFlashs[i].Enabled = enableit;
                cbxIoModes[i].Enabled = enableio;
                chkSetIos[i].Enabled = enableio;
                nudLbDebounces[i].Enabled = enableio && enablelb;
            }
            btnSetupIos.Enabled = enableio;
            btnClearlightBarriers.Enabled = enableio && enablelb;
            cbxRelayState.Enabled = enableit;
            nudFlashPeriod.Enabled = enableit;
            if (status) Cursor.Current = Cursors.Arrow;
            else Cursor.Current = Cursors.WaitCursor;
            bttnsstate = status;
        }

        private void nudPollingRate_ValueChanged(object sender, EventArgs e)
        {
            tmrPoll.Interval = (int)nudPollingRate.Value;
        }

        // Events
        private void PeripheralForm_Load(object sender, EventArgs e)
        {
            Text = "Dongle " + string.Format("{0:d}", PerNo) + ", Address " + CurrPeri.Address.ToString();
            CurrConfig.LoadWinPos(this, this.Text, false);
            #region Get controls into arrays
            // Schalter
            tbSwitches[0] = tbxSwitch0;
            tbSwitches[1] = tbxSwitch1;
            tbSwitches[2] = tbxSwitch2;
            tbSwitches[3] = tbxSwitch3;
            tbSwitches[4] = tbxSwitch4;
            tbSwitches[5] = tbxSwitch5;
            tbSwitches[6] = tbxSwitch6;
            tbSwitches[7] = tbxSwitch7;
            // LEDs
            cbxLedStates[0] = cbxLedState0;
            cbxLedStates[1] = cbxLedState1;
            cbxLedStates[2] = cbxLedState2;
            cbxLedStates[3] = cbxLedState3;
            cbxLedStates[4] = cbxLedState4;
            cbxLedStates[5] = cbxLedState5;
            cbxLedStates[6] = cbxLedState6;
            cbxLedStates[7] = cbxLedState7;
            // Flash Perioden
            nudFlashPeriods[0] = nudFlashOn0;
            nudFlashPeriods[1] = nudFlashOn1;
            nudFlashPeriods[2] = nudFlashOn2;
            nudFlashPeriods[3] = nudFlashOn3;
            nudFlashPeriods[4] = nudFlashOn4;
            nudFlashPeriods[5] = nudFlashOn5;
            nudFlashPeriods[6] = nudFlashOn6;
            nudFlashPeriods[7] = nudFlashOn7;
            // Syncnrones Flashen
            chkSetSyncFlashs[0] = chkSetSyncFlash0;
            chkSetSyncFlashs[1] = chkSetSyncFlash1;
            chkSetSyncFlashs[2] = chkSetSyncFlash2;
            chkSetSyncFlashs[3] = chkSetSyncFlash3;
            chkSetSyncFlashs[4] = chkSetSyncFlash4;
            chkSetSyncFlashs[5] = chkSetSyncFlash5;
            chkSetSyncFlashs[6] = chkSetSyncFlash6;
            chkSetSyncFlashs[7] = chkSetSyncFlash7;
            // IO Modi
            cbxIoModes[0] = cbxIoMode0;
            cbxIoModes[1] = cbxIoMode1;
            cbxIoModes[2] = cbxIoMode2;
            cbxIoModes[3] = cbxIoMode3;
            cbxIoModes[4] = cbxIoMode4;
            cbxIoModes[5] = cbxIoMode5;
            cbxIoModes[6] = cbxIoMode6;
            cbxIoModes[7] = cbxIoMode7;
            // Set IO
            chkSetIos[0] = chkSetIo0;
            chkSetIos[1] = chkSetIo1;
            chkSetIos[2] = chkSetIo2;
            chkSetIos[3] = chkSetIo3;
            chkSetIos[4] = chkSetIo4;
            chkSetIos[5] = chkSetIo5;
            chkSetIos[6] = chkSetIo6;
            chkSetIos[7] = chkSetIo7;
            // LB Debounce
            nudLbDebounces[0] = nudLbDebounce0;
            nudLbDebounces[1] = nudLbDebounce1;
            nudLbDebounces[2] = nudLbDebounce2;
            nudLbDebounces[3] = nudLbDebounce3;
            nudLbDebounces[4] = nudLbDebounce4;
            nudLbDebounces[5] = nudLbDebounce5;
            nudLbDebounces[6] = nudLbDebounce6;
            nudLbDebounces[7] = nudLbDebounce7;
            // Get IO
            tbxGetIos[0] = tbxGetIo0;
            tbxGetIos[1] = tbxGetIo1;
            tbxGetIos[2] = tbxGetIo2;
            tbxGetIos[3] = tbxGetIo3;
            tbxGetIos[4] = tbxGetIo4;
            tbxGetIos[5] = tbxGetIo5;
            tbxGetIos[6] = tbxGetIo6;
            tbxGetIos[7] = tbxGetIo7;
            // LS Bedeckung
            tbxLbCovereds[0] = tbxLbCovered0;
            tbxLbCovereds[1] = tbxLbCovered1;
            tbxLbCovereds[2] = tbxLbCovered2;
            tbxLbCovereds[3] = tbxLbCovered3;
            tbxLbCovereds[4] = tbxLbCovered4;
            tbxLbCovereds[5] = tbxLbCovered5;
            tbxLbCovereds[6] = tbxLbCovered6;
            tbxLbCovereds[7] = tbxLbCovered7;
            #endregion
            nudPollingRate.Value = tmrPoll.Interval;
            EnableButtons(true);
            ShowPayStatus();
            ClearDisplay();
            tclVariants.SelectedTab = tpgCommon;
        }
        private void PeripheralForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            e.Cancel = true;
            if (btnQuit.Enabled)
            {
                CurrConfig.SaveWinPos(this, this.Text);
                Visible = false; ;
            }
        }

        private void PeripheralForm_VisibleChanged(object sender, EventArgs e)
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
            ReadPeripheral();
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

            // Poll Status
            CurrPeri.GetPeripheralState(ref perstat);

            // Show Status
            tbAntiPinStatus.Text = perstat.AntiPinStatus.ToString();
            tbAntiPinSetup.Text = perstat.AntiPinSetup.ToString();
            tbEscrowFlaps.Text = perstat.EscrowFlaps.ToString();
            tbEscrowSwitch.Text = (perstat.EscrowSwitch ? "Closed" : "Open");
            tbMotorRejectSwitch.Text = (perstat.MotorRejectSwitch ? "Closed" : "Open");

            // Show polling activity
            if ((pollcnt % 2) == 0)
            {
                if (CurrPeri.LastError == whCcTalkErrors.Ok)
                    sbPollAct.BackColor = Color.Green;
                else sbPollAct.BackColor = Color.Red;
            }
            else
            {
                sbPollAct.BackColor = SystemColors.Control;
            }

            // Handle Anti Pin System
            if (cbxAntiPinSetting.SelectedIndex == 3)
            {
                if ((perstat.AntiPinStatus & whAntiPinStatus.Coin) != 0)
                    CurrPeri.SetupAntiPin(whAntiPinSetting.Open);
                else
                    CurrPeri.SetupAntiPin(whAntiPinSetting.Disabled);
            }

            if (CurrPeri.LastError != whCcTalkErrors.Ok)
            {
                ShowCommStatus();
                if (CurrPeri.LastError == whCcTalkErrors.Ok)
                    SetStatus(CashDeviceStates.Polling);
                else
                    SetStatus(CashDeviceStates.Failure);
            }

            // Extended Features:
            // Switches
            if ((Features & whDongleFeatures.Switches) == whDongleFeatures.Switches)
            {
                bool[] switches = new bool[0];
                if (CurrPeri.GetSwitches(ref switches) == whCcTalkErrors.Ok)
                {
                    for (int i = 0; i < 8; i++)
                    {
                        if (switches[i])
                        {
                            tbSwitches[i].Text = "On";
                            tbSwitches[i].BackColor = Color.Black;
                            tbSwitches[i].ForeColor = Color.White;
                        }
                        else
                        {
                            tbSwitches[i].Text = "Off";
                            tbSwitches[i].BackColor = SystemColors.Control;
                            tbSwitches[i].ForeColor = SystemColors.WindowText;
                        }
                    }
                }
                else
                {
                    for (int i = 0; i < 8; i++)
                    {
                        tbSwitches[i].Text = "";
                        tbSwitches[i].BackColor = SystemColors.Control;
                        tbSwitches[i].ForeColor = SystemColors.WindowText;
                    }
                }
            }
            if ((Features & whDongleFeatures.MultiIO) == whDongleFeatures.MultiIO)
            {
                byte inpttrn = 0x00;
                if (CurrPeri.GetIOPortStatus(ref inpttrn) == whCcTalkErrors.Ok)
                {
                    for (int i = 0; i < 8; i++)
                    {
                        if ((inpttrn & (0x01 << i)) != 0)
                        {
                            tbxGetIos[i].Text = "I";
                            tbxGetIos[i].BackColor = Color.Black;
                            tbxGetIos[i].ForeColor = Color.White;
                        }
                        else
                        {
                            tbxGetIos[i].Text = "0";
                            tbxGetIos[i].BackColor = SystemColors.Control;
                            tbxGetIos[i].ForeColor = SystemColors.WindowText;
                        }
                    }
                }
            }
            if ((Features & whDongleFeatures.LightBarriers) == whDongleFeatures.LightBarriers)
            {
                int[] transitcounters = new int[8];

                if (CurrPeri.GetLightBarriersStatus(ref transitcounters) == whCcTalkErrors.Ok)
                {
                    for (int i = 0; i < 8; i++)
                    {
                        tbxLbCovereds[i].Text = transitcounters[i].ToString();
                    }
                }
            }
            whDispenserStatus dspstatus = new whDispenserStatus(true);
            if (CurrPeri.DispenserSupported)
            {
                CurrPeri.GetDispenserState(ref dspstatus);
                tbPayoutStatus.Text = dspstatus.Flags.ToString();
                tbRemainingCards.Text = dspstatus.Remaining.ToString();
            }
            tmrPoll.Enabled = true;
            EnableButtons(bttnsstate);
        }

        // Settings and Actions
        private void btnMotorReject_Click(object sender, EventArgs e)
        {
            EnableButtons(false);
            CurrPeri.StartMotorReject();
            EnableButtons(true);
        }
        private void btnCollectCoins_Click(object sender, EventArgs e)
        {
            EnableButtons(false);
            CurrPeri.SetupEscrow(whEscrowState.Collect, (int)nudDuration.Value);
            perstat.EscrowFlaps = whEscrowState.Collect;
            EnableButtons(true);
        }
        private void btnReturnCoins_Click(object sender, EventArgs e)
        {
            EnableButtons(false);
            CurrPeri.SetupEscrow(whEscrowState.Return, (int)nudDuration.Value);
            perstat.EscrowFlaps = whEscrowState.Return;
            EnableButtons(true);
        }
        private void btnPayOut_Click(object sender, EventArgs e)
        {
            EnableButtons(false);
            CurrPeri.PayoutCards((int)nudNumberOfCards.Value);
            EnableButtons(true);
        }
        private void btnStopPayout_Click(object sender, EventArgs e)
        {
            EnableButtons(false);
            CurrPeri.StopPayout();
            EnableButtons(true);
        }

        private void cbxAnitPinSetting_SelectedIndexChanged(object sender, EventArgs e)
        {
            EnableButtons(false);
            switch (cbxAntiPinSetting.SelectedIndex)
            {
                case -1:
                    break;
                case 3:
                case 0:
                    CurrPeri.SetupAntiPin(whAntiPinSetting.Disabled);
                    break;
                case 1:
                    CurrPeri.SetupAntiPin(whAntiPinSetting.Auto);
                    break;
                case 2:
                    CurrPeri.SetupAntiPin(whAntiPinSetting.Open);
                    break;
            }
            EnableButtons(true);
        }

        private void cbxLedState0_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!showing)
            {
                int period = 0;

                EnableButtons(false);
                int lidx = Int16.Parse(((ComboBox)sender).Tag.ToString());
                whLEDStatus status = (whLEDStatus)cbxLedStates[lidx].SelectedIndex;
                if (lidx < nudFlashPeriods.Length) period = (int)nudFlashPeriods[lidx].Value;
                CurrPeri.SetLEDState(lidx, status, period);
                EnableButtons(true);
            }
        }

        private void nudFlashPeriod0_ValueChanged(object sender, EventArgs e)
        {
            if (!showing)
            {
                int lidx = Int16.Parse(((NumericUpDown)sender).Tag.ToString());
                whLEDStatus status = (whLEDStatus)cbxLedStates[lidx].SelectedIndex;
                if (status == whLEDStatus.Flashing)
                {
                    EnableButtons(false);
                    int period = 0;
                    if (lidx < nudFlashPeriods.Length) period = (int)nudFlashPeriods[lidx].Value;
                    CurrPeri.SetLEDState(lidx, status, period);
                    EnableButtons(true);
                }
            }
        }

        private void cbxRelayState_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!showing)
            {
                EnableButtons(false);
                whRelayStatus status = (whRelayStatus)cbxRelayState.SelectedIndex;
                CurrPeri.SetRelayState(0, status);
                EnableButtons(true);
            }
        }

        private void btnSetSyncFlash_Click(object sender, EventArgs e)
        {
            EnableButtons(false);
            int period = (int)nudFlashPeriod.Value;
            bool[] ledmsk = new bool[8];
            for (int i = 0; i < 8; i++) ledmsk[i] = chkSetSyncFlashs[i].Checked;
            CurrPeri.SetLEDState(ledmsk, period);
            EnableButtons(true);
        }

        private void btnSetupIos_Click(object sender, EventArgs e)
        {
            whDongleIOBitSetting[] iosetups = new whDongleIOBitSetting[8];
            int[] lbdedounces = new int[8];
            byte outpttrn = 0x00;

            EnableButtons(false);

            if ((Features & whDongleFeatures.MultiIO) == whDongleFeatures.MultiIO)
            {
                for (int i = 0; i < 8; i++)
                {
                    if (chkSetIos[i].Checked)
                    {
                        outpttrn = (byte)(outpttrn | (0x01 << i));
                    }
                    switch (cbxIoModes[i].SelectedIndex)
                    {
                        case 0: iosetups[i] = whDongleIOBitSetting.Input; break;
                        case 1: iosetups[i] = whDongleIOBitSetting.InputPullUp; break;
                        case 2: iosetups[i] = whDongleIOBitSetting.Output; break;
                        case 3: iosetups[i] = whDongleIOBitSetting.OutputOpen; break;
                        default: iosetups[i] = whDongleIOBitSetting.Input; break;
                    }
                    lbdedounces[i] = (int)nudLbDebounces[i].Value;
                }
            }
            if ((Features & whDongleFeatures.LightBarriers) == whDongleFeatures.LightBarriers)
            {
                CurrPeri.SetIOPortConfiguration(iosetups, lbdedounces);
            }
            else
            {
                CurrPeri.SetIOPortConfiguration(iosetups);
            }
            CurrPeri.SetIOPortStatus(outpttrn);
            EnableButtons(true);
        }

        private void btnClearlightBarriers_Click(object sender, EventArgs e)
        {
            EnableButtons(false);
            int[] transitcounters = new int[8];
            bool[] clearcounter = new bool[8];

            for (int i = 0; i < 8; i++) clearcounter[i] = true;
            CurrPeri.GetLightBarriersStatus(clearcounter, ref transitcounters);

            EnableButtons(true);
        }

    }
}

