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
    public partial class CoinAcceleratorForm : CcTalkDevices.CashDeviceForm
    {
        public CoinAcceleratorForm(whCcTalkComm lnkdev, USBSelConfig cconf, FrmMain mainfrm, int no)
        {
            InitializeComponent();
            CurrAccel = new whCoinAcceleratorComm();
            CurrAccel.Port = lnkdev.Port;
            CurrAccel.Address = lnkdev.Address;
            CurrAccel.ChecksumType = lnkdev.ChecksumType;
            CurrAccel.EncryptionMode = lnkdev.EncryptionMode;
            CurrAccel.InitPINCode(lnkdev.GetPINCode());
            CurrAccel.CcTalkReceiveTimeout = lnkdev.CcTalkReceiveTimeout;
            CurrAccel.MdbReceiveTimeout = lnkdev.MdbReceiveTimeout;
            CurrConfig = cconf;
            mfrm = mainfrm;
            currstate = CashDeviceStates.Closed;
        }

        // Private variables
        private FrmMain mfrm;
        private whCoinAcceleratorComm CurrAccel;
        private USBSelConfig CurrConfig;

        private bool Showing = false;

        private long pollcnt = 0;
        private bool btnstate = false;

        // Private methods
        private void EnableButtons(bool status)
        {
            btnstate = status;

            btnQuit.Enabled = status;
            btnOpenClose.Enabled = status;
            btnRead.Enabled = status && CurrAccel.IsOpen; // && !tmrPoll.Enabled;
            btnPoll.Enabled = status && CurrAccel.IsOpen;

            btnSetMode.Enabled = status && CurrAccel.IsOpen;

            btnEnableAccel.Enabled = status && CurrAccel.IsOpen;
            btnDisableAccel.Enabled = status && CurrAccel.IsOpen;

            btnEjectCoinOnce.Enabled = status && CurrAccel.IsOpen;
            btnEjectCoinPermanent.Enabled = status && CurrAccel.IsOpen;

            btnOpenFlap.Enabled = status && CurrAccel.IsOpen;
            btnCloseFlap.Enabled = status && CurrAccel.IsOpen;
            btnCycleFlap.Enabled = status && CurrAccel.IsOpen;

            if (status) Cursor.Current = Cursors.Arrow;
            else Cursor.Current = Cursors.WaitCursor;
        }

        private void SetStatus(CashDeviceStates newst)
        {
            CashDeviceStates oldst;
            oldst = currstate;
            currstate = newst;
            if (currstate != oldst)
            {
                mfrm.ShowDevicesStates();
            }
        }

        private void ShowAccStatus()
        {
            if (CurrAccel.IsOpen)
            {
                sbStatus.Text = "Open";
                btnOpenClose.Text = "Close Accelerator";
            }
            else
            {
                sbStatus.Text = "Closed";
                btnOpenClose.Text = "Open Accelerator";
            }
        }
        private void ShowCommStatus()
        {
            sbLastError.Text = CurrAccel.LastError.ToString();
        }
        private void ShowPolledStatus(whCoinAcceleratorStatusInfo status, bool valid)
        {
            if (valid)
            {
                tbCommonStatus.Text = status.Status.ToString();
                tbFlapStatus.Text = status.FlapStatus.ToString(); ;
                tbFlags.Text = status.StatusFlags.ToString(); ;
            }
            else
            {
                tbCommonStatus.Text = "";
                tbFlapStatus.Text = "";
                tbFlags.Text = "";
            }
        }

        private void StopPoll()
        {
            tmrPoll.Enabled = false;
            btnPoll.Text = "Start Poll";
            sbPollAct.BackColor = SystemColors.Control;
            if (CurrAccel.LastError == whCcTalkErrors.Ok)
            {
                SetStatus(CashDeviceStates.Open);
            }
            else
            {
                SetStatus(CashDeviceStates.Failure);
            }
        }
        private void StartPoll()
        {
            tmrPoll.Enabled = true;
            btnPoll.Text = "Stop Poll";
        }

        private void OpenClose()
        {
            if (CurrAccel.IsOpen)
            {
                StopPoll();
                CurrAccel.CloseComm();
                if (CurrAccel.LastError == whCcTalkErrors.Ok)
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
                CurrAccel.OpenComm();
                CurrAccel.ResetDevice(50);
                if (CurrAccel.LastError == whCcTalkErrors.Ok)
                {
                    SetStatus(CashDeviceStates.Open);
                }
                else
                {
                    SetStatus(CashDeviceStates.Failure);
                }
            }
            ShowAccStatus();
            ShowCommStatus();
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

            Showing = false;
        }
        private void ReadAccelerator()
        {
            int i, j;
            bool fnd;
            string frmstr;

            ClearDisplay();
            Showing = true;
            #region Read accelerator data
            tbManufacturer.Text = CurrAccel.Manufacturer;
            tbProductCode.Text = CurrAccel.ProductCode;
            tbVersion.Text = CurrAccel.SoftwareRevision;
            tbSerial.Text = string.Format("{0:d8}", CurrAccel.SerialNumber);
            #endregion
            ShowCommStatus();
            Showing = false;
        }

        // Events
        private void AcceleratorForm_Load(object sender, EventArgs e)
        {
            CurrConfig.LoadWinPos(this, this.Text, false);
            EnableButtons(true);
        }

        private void AcceleratorForm_FormClosing(object sender, FormClosingEventArgs e)
        {

        }

        private void AcceleratorForm_VisibleChanged(object sender, EventArgs e)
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
            EnableButtons(true);
        }
        private void btnRead_Click(object sender, EventArgs e)
        {
            EnableButtons(false);
            ReadAccelerator();
            ShowCommStatus();
            EnableButtons(true);
        }

        private void btnPoll_Click(object sender, EventArgs e)
        {
            EnableButtons(false);
            if (tmrPoll.Enabled)
            {
                StopPoll();
            }
            else
            {
                StartPoll();
            }
            EnableButtons(true);
        }
        private void btnEnableAccel_Click(object sender, EventArgs e)
        {
            EnableButtons(false);
            CurrAccel.SetEnable(true);
            EnableButtons(true);
        }
        private void btnDisableAccel_Click(object sender, EventArgs e)
        {
            EnableButtons(false);
            CurrAccel.SetEnable(false);
            EnableButtons(true);
        }

        private void btnSetMode_Click(object sender, EventArgs e)
        {
            whCoinAcceleratorSetModeResponse smresp = whCoinAcceleratorSetModeResponse.Ok;

            EnableButtons(false);
            tbSetModeResult.Text = "";
            if (CurrAccel.SetMode((whCoinAcceleratorMode)nudAccelMode.Value, chkSetModePermanent.Checked, ref smresp) == whCcTalkErrors.Ok)
            {
                tbSetModeResult.Text = smresp.ToString();
            }
            EnableButtons(true);
        }

        private void btnEjectCoin_Click(object sender, EventArgs e)
        {
            EnableButtons(false);
            CurrAccel.EjectCoin(whCoinAcceleratorEjectMode.Permanent);
            EnableButtons(true);
        }
        private void btnEjectCoinOnce_Click(object sender, EventArgs e)
        {
            EnableButtons(false);
            CurrAccel.EjectCoin(whCoinAcceleratorEjectMode.Once);
            EnableButtons(true);
        }

        private void btnOpenFlap_Click(object sender, EventArgs e)
        {
            EnableButtons(false);
            CurrAccel.FlapControl(whCoinAcceleratorFlapControl.Open);
            EnableButtons(true);
        }
        private void btnCloseFlap_Click(object sender, EventArgs e)
        {
            EnableButtons(false);
            CurrAccel.FlapControl(whCoinAcceleratorFlapControl.Close);
            EnableButtons(true);
        }
        private void btnCycleFlap_Click(object sender, EventArgs e)
        {
            EnableButtons(false);
            CurrAccel.FlapControl(whCoinAcceleratorFlapControl.Cycle);
            EnableButtons(true);
        }

        private void tmrPoll_Tick(object sender, EventArgs e)
        {
            whCoinAcceleratorStatusInfo status = new whCoinAcceleratorStatusInfo();
            whCcTalkErrors res = whCcTalkErrors.Unknown;

            tmrPoll.Enabled = false;
            pollcnt++;

            // Show polling activity
            if ((pollcnt % 2) == 0)
            {
                if (CurrAccel.LastError == whCcTalkErrors.Ok)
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

            // Poll and display status
            res = CurrAccel.GetStatus(ref status);
            ShowPolledStatus(status, res == whCcTalkErrors.Ok);

            sbLastPoll.Text = res.ToString();

            tmrPoll.Enabled = true;
            EnableButtons(btnstate);

        }

    }
}
