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
    public partial class SerialBillDispenserForm : CcTalkDevices.CashDeviceForm
    {
        public SerialBillDispenserForm(whCcTalkComm lnkdev, USBSelConfig cconf, FrmMain mainfrm, int no)
        {
            InitializeComponent();
            CurrDispenser = new whSerialBillDispenserComm();
            CurrDispenser.Port = lnkdev.Port;
            CurrDispenser.Address = lnkdev.Address;
            CurrDispenser.ChecksumType = lnkdev.ChecksumType;
            CurrDispenser.EncryptionMode = lnkdev.EncryptionMode;
            CurrDispenser.InitPINCode(lnkdev.GetPINCode());
            CurrDispenser.CcTalkReceiveTimeout = lnkdev.CcTalkReceiveTimeout;
            CurrDispenser.MdbReceiveTimeout = lnkdev.MdbReceiveTimeout;
            CurrConfig = cconf;
            SclNo = no;
            mfrm = mainfrm;
            Category = whCcTalkCategory.CoinScale;
        }
        ~SerialBillDispenserForm()
        {
            if (CurrDispenser.IsOpen) CurrDispenser.CloseComm();
        }

        // Private variables
        private FrmMain mfrm;
        private whSerialBillDispenserComm CurrDispenser;
        private USBSelConfig CurrConfig;
        private int SclNo;
        private long pollcnt = 0;
        private bool pollactive = false;
        private bool accvalid = false;
        private bool bttnsstate = false;

        private TextBox[] tbxLens = new TextBox[3];
        private TextBox[] tbxTcks = new TextBox[3];

        private TextBox[] tbxQuantities = new TextBox[3];

        private TextBox[] tbxPickeds = new TextBox[3];
        private TextBox[] tbxEjecteds = new TextBox[3];
        private TextBox[] tbxRejecteds = new TextBox[3];

        private TextBox[] tbxReadys = new TextBox[3];
        private TextBox[] tbxLastPickeds = new TextBox[3];
        private TextBox[] tbxLastEjecteds = new TextBox[3];
        private TextBox[] tbxLastRejecteds = new TextBox[3];

        // Private Methods
        private void SetStatus(CashDeviceStates newst)
        {
            CashDeviceStates oldst;
            oldst = currstate;
            currstate = newst;
            if (currstate != oldst) mfrm.ShowDevicesStates();
        }
        private void ShowPayStatus()
        {
            if (CurrDispenser.IsOpen)
            {
                sbStatus.Text = "Open";
                btnOpenClose.Text = "Close Dispenser";
            }
            else
            {
                sbStatus.Text = "Closed";
                btnOpenClose.Text = "Open Dispenser";
            }
        }
        private void ShowCommStatus()
        {
            sbLastError.Text = CurrDispenser.LastError.ToString();
        }
        private void OpenClose()
        {
            if (CurrDispenser.IsOpen)
            {
                StopPoll();
                CurrDispenser.CloseComm();
                ClearDisplay();
                if (CurrDispenser.LastError == whCcTalkErrors.Ok)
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
                CurrDispenser.OpenComm();
                //CurrDispenser.ResetDevice(100);
                if (CurrDispenser.LastError == whCcTalkErrors.Ok)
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
            pollactive = false;
            btnPoll.Text = "Start Poll";
            sbPollAct.BackColor = SystemColors.Control;
            sbLastPoll.Text = "";
            if (CurrDispenser.LastError == whCcTalkErrors.Ok)
                SetStatus(CashDeviceStates.Open);
            else SetStatus(CashDeviceStates.Failure);
            ClearStatusDisplay();
        }
        private void StartPoll()
        {
            tmrPoll.Enabled = true;
            pollactive = true;
            btnPoll.Text = "Stop Poll";
            SetStatus(CashDeviceStates.Polling);
        }
        private void ClearDispenseDisplay()
        {
            tbxDispenseError.Text = "";
            for (int i = 0; i < 3; i++)
            {
                tbxPickeds[i].Text = "";
                tbxEjecteds[i].Text = "";
                tbxRejecteds[i].Text = "";
            }
        }
        private void ClearStatusDisplay()
        {
            tbxStatusFlags.Text = "";
            for (int i = 0; i < 3; i++)
            {
                tbxReadys[i].Text = "";
                tbxLastPickeds[i].Text = "";
                tbxLastEjecteds[i].Text = "";
                tbxLastRejecteds[i].Text = "";
            }
            tbxThickness.Text = "";
            tbxLength.Text = "";
        }
        private void ClearDisplay()
        {
            tbManufacturer.Text = "";
            tbProductCode.Text = "";
            tbVersion.Text = "";
            tbSerial.Text = "";
            sbLastError.Text = "";
            sbLastPoll.Text = "";
            tbxPurgeError.Text = "";
            accvalid = false;

            tbxEjected.Text = "";
            tbxRejected.Text = "";

            ClearStatusDisplay();
            ClearDispenseDisplay();
            Update();
        }
        private void ReadDispenser()
        {
            whCoinValue[] sccoins = new whCoinValue[16];

            ClearDisplay();
            // Read selector data
            tbManufacturer.Text = CurrDispenser.Manufacturer;
            tbProductCode.Text = CurrDispenser.ProductCode;
            tbVersion.Text = CurrDispenser.SoftwareRevision;
            tbSerial.Text = string.Format("{0:d8}", CurrDispenser.SerialNumber);

            ShowCommStatus();
            accvalid = CurrDispenser.LastError == whCcTalkErrors.Ok;
        }
        private void EnableButtons(bool status)
        {
            btnQuit.Enabled = status;
            btnOpenClose.Enabled = status;
            btnRead.Enabled = status && CurrDispenser.IsOpen && !tmrPoll.Enabled;
            btnPoll.Enabled = status; // && CurrDispenser.IsOpen;

            btnCurrencySetting.Enabled = status && CurrDispenser.IsOpen && !tmrPoll.Enabled;
            btnDispense.Enabled = status && CurrDispenser.IsOpen && !tmrPoll.Enabled;
            btnTestDispense.Enabled = status && CurrDispenser.IsOpen && !tmrPoll.Enabled;
            btnPurgeClear.Enabled = status && CurrDispenser.IsOpen && !tmrPoll.Enabled;
            btnPurge.Enabled = status && CurrDispenser.IsOpen && !tmrPoll.Enabled;

            if (status) Cursor.Current = Cursors.Arrow;
            else Cursor.Current = Cursors.WaitCursor;
            bttnsstate = status;
        }

        private void SerialBillDispenserForm_Load(object sender, EventArgs e)
        {
            Text = "Dispenser " + string.Format("{0:d}", SclNo) + ", Address " + CurrDispenser.Address.ToString();
            CurrConfig.LoadWinPos(this, this.Text, false);
            EnableButtons(true);
            ShowPayStatus();
            #region Get controls into arrays
            tbxLens[0] = tbxLen00;
            tbxLens[1] = tbxLen01;
            tbxLens[2] = tbxLen02;

            tbxTcks[0] = tbxThick00;
            tbxTcks[1] = tbxThick01;
            tbxTcks[2] = tbxThick02;

            tbxQuantities[0] = tbxQuantity00;
            tbxQuantities[1] = tbxQuantity01;
            tbxQuantities[2] = tbxQuantity02;

            tbxPickeds[0] = tbxPicked00;
            tbxPickeds[1] = tbxPicked01;
            tbxPickeds[2] = tbxPicked02;

            tbxEjecteds[0] = tbxEjected00;
            tbxEjecteds[1] = tbxEjected01;
            tbxEjecteds[2] = tbxEjected02;

            tbxRejecteds[0] = tbxRejected00;
            tbxRejecteds[1] = tbxRejected01;
            tbxRejecteds[2] = tbxRejected02;

            tbxReadys[0] = tbxReady00;
            tbxReadys[1] = tbxReady01;
            tbxReadys[2] = tbxReady02;

            tbxLastPickeds[0] = tbxLastPicked00;
            tbxLastPickeds[1] = tbxLastPicked01;
            tbxLastPickeds[2] = tbxLastPicked02;

            tbxLastEjecteds[0] = tbxLastEjected00;
            tbxLastEjecteds[1] = tbxLastEjected01;
            tbxLastEjecteds[2] = tbxLastEjected02;

            tbxLastRejecteds[0] = tbxLastRejected00;
            tbxLastRejecteds[1] = tbxLastRejected01;
            tbxLastRejecteds[2] = tbxLastRejected02;

            #endregion
            for (int i = 0; i < 3; i++)
            {
                tbxTcks[i].Text = string.Format("{0:f3}", 0.08);
                tbxLens[i].Text = string.Format("{0:d2}", 75);
            }

            ClearDisplay();
        }
        private void SerialBillDispenserForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            e.Cancel = true;
            if (btnQuit.Enabled)
            {
                CurrConfig.SaveWinPos(this, this.Text);
                Visible = false; ;
            }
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
            ReadDispenser();
            ShowCommStatus();
            EnableButtons(true);
        }

        private void btnCurrencySetting_Click(object sender, EventArgs e)
        {
            double[] Lengths = new double[3];
            double[] Thicknesses = new double[3];
            whCDMDispenseErrors ErrorCode;

            EnableButtons(false);
            try
            {
                for (int i = 0; i < 3; i++)
                {
                    Lengths[i] = double.Parse(tbxLens[i].Text);
                    Thicknesses[i] = double.Parse(tbxTcks[i].Text);
                }
                whCcTalkErrors res = CurrDispenser.SetupCurrency(Lengths, Thicknesses, out ErrorCode);
                sbLastError.Text = res.ToString();
            }
            catch { sbLastError.Text = whCcTalkErrors.InvalidParameter.ToString(); }

            EnableButtons(true);

        }
        private void btnDispense_Click(object sender, EventArgs e)
        {
            int[] Quantities = new int[3];
            whCDMCassettesStatus CassettesStatus = new whCDMCassettesStatus(true);

            EnableButtons(false);
            tbxDispenseError.Text = "";
            for (int i = 0; i < 3; i++)
            {
                tbxPickeds[i].Text = "";
                tbxEjecteds[i].Text = "";
                tbxRejecteds[i].Text = "";
            }
            try
            {
                for (int i = 0; i < 3; i++) Quantities[i] = (byte)(int.Parse(tbxQuantities[i].Text));
                int action = int.Parse(((Button)sender).Tag.ToString());
                switch (action)
                {
                    case 0:
                        CurrDispenser.Dispense(Quantities, out CassettesStatus);
                        break;
                    case 1:
                        CurrDispenser.TestDispense(Quantities, out CassettesStatus);
                        break;
                }
                if (CurrDispenser.LastError == whCcTalkErrors.Ok)
                {
                    tbxDispenseError.Text = CassettesStatus.ErrorCode.ToString();
                    for (int i = 0; i < 3; i++)
                    {
                        tbxPickeds[i].Text = CassettesStatus.Picked[i].ToString();
                        tbxEjecteds[i].Text = CassettesStatus.Ejected[i].ToString();
                        tbxRejecteds[i].Text = CassettesStatus.Rejected[i].ToString();
                    }
                }
            }
            catch { sbLastError.Text = whCcTalkErrors.InvalidParameter.ToString(); }

            EnableButtons(true);
        }
        private void btnPurgeClear_Click(object sender, EventArgs e)
        {
            int Quantity, Ejected = 0, Rejected = 0;
            whCDMDispenseErrors ErrorCode = whCDMDispenseErrors.Unknown;

            EnableButtons(false);
            tbxEjected.Text = "";
            tbxRejected.Text = "";
            tbxPurgeError.Text = "";
            sbLastError.Text = "";

            try
            {
                Quantity = int.Parse(tbxQuantity00.Text);
                int action = int.Parse(((Button)sender).Tag.ToString());
                switch (action)
                {
                    case 0:
                        CurrDispenser.PurgeClear(out Ejected, out Rejected, out ErrorCode);
                        break;
                    case 1:
                        CurrDispenser.Purge(out Ejected, out Rejected, out ErrorCode);
                        break;
                }
                sbLastError.Text = CurrDispenser.LastError.ToString();
                if (CurrDispenser.LastError == whCcTalkErrors.Ok)
                {
                    tbxEjected.Text = Ejected.ToString();
                    tbxRejected.Text = Rejected.ToString();
                    tbxPurgeError.Text = ErrorCode.ToString();
                }
            }
            catch { sbLastError.Text = whCcTalkErrors.InvalidParameter.ToString(); }

            EnableButtons(true);
        }

        private void btnPoll_Click(object sender, EventArgs e)
        {
            EnableButtons(false);
            if (pollactive) StopPoll(); else StartPoll();
            EnableButtons(true);
        }

        private void tmrPoll_Tick(object sender, EventArgs e)
        {
            tmrPoll.Enabled = false;
            pollcnt++;

            whCDMStatusData status = new whCDMStatusData(true);

            CurrDispenser.GetStatus(out status);

            // Show polling activity
            if ((pollcnt % 2) == 0)
            {
                if (CurrDispenser.LastError == whCcTalkErrors.Ok)
                    sbPollAct.BackColor = Color.Green;
                else sbPollAct.BackColor = Color.Red;
            }
            else
            {
                sbPollAct.BackColor = SystemColors.Control;
            }

            if (CurrDispenser.LastError == whCcTalkErrors.Ok)
            {
                tbxStatusFlags.Text = status.Flags.ToString();
                for (int i = 0; i < 3; i++)
                {
                    tbxReadys[i].Text = (status.LastCassettesStatus.Ready[i] ? "Yes" : "No");
                    tbxLastPickeds[i].Text = status.LastCassettesStatus.Picked[i].ToString();
                    tbxLastEjecteds[i].Text = status.LastCassettesStatus.Ejected[i].ToString();
                    tbxLastRejecteds[i].Text = status.LastCassettesStatus.Rejected[i].ToString();
                }

                tbxThickness.Text = string.Format("{0:f3} mm", status.AverageThickness);
                tbxLength.Text = string.Format("{0:d2} mm", (int)status.AverageLength);
                sbLastPoll.Text = "";
            }
            else
            {
                ClearStatusDisplay();
                sbLastPoll.Text = CurrDispenser.LastError.ToString();
            }

            tmrPoll.Enabled = true;
        }
     }
}