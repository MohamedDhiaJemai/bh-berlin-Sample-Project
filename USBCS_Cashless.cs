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
    public partial class CashlessForm : CcTalkDevices.CashDeviceForm
    {
        public CashlessForm(whCcTalkComm lnkdev, USBSelConfig cconf, FrmMain mainfrm, int no)
        {
            InitializeComponent();
            CurrCashless = new whCashlessComm();
            CurrCashless.Port = lnkdev.Port;
            CurrCashless.Address = lnkdev.Address;
            CurrCashless.ChecksumType = lnkdev.ChecksumType;
            CurrCashless.EncryptionMode = lnkdev.EncryptionMode;
            CurrCashless.InitPINCode(lnkdev.GetPINCode());
            CurrCashless.CcTalkReceiveTimeout = lnkdev.CcTalkReceiveTimeout;
            CurrCashless.MdbReceiveTimeout = lnkdev.MdbReceiveTimeout;
            CurrConfig = cconf;
            PerNo = no;
            mfrm = mainfrm;
            Category = whCcTalkCategory.Peripheral;
        }
        ~CashlessForm()
        {
            if (CurrCashless.IsOpen) CurrCashless.CloseComm();
        }

        // Private variables
        private FrmMain mfrm;
        private whCashlessComm CurrCashless;
        private USBSelConfig CurrConfig;
        private int PerNo;
        private long pollcnt = 0;
        private bool bttnsstate = false;
        private string fstr = "{0:f0}";
        private double vendamount = 0.0;

        private bool timeractive = false;
        private bool timerenabled = false;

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
        private void ShowFileStatus()
        {
            tbFileID.Text = string.Format("{0:X02}", CurrCashless.ReceivedFile.Info.FileID);
            tbMaxBlocks.Text = string.Format("{0:d01}", CurrCashless.ReceivedFile.Info.MaxBlocks);
            tbFileLength.Text = string.Format("{0:d01}", CurrCashless.ReceivedFile.Length);
            tbComplete.Text = (CurrCashless.ReceivedFile.Complete ? "Yes" : "No");
            if (CurrCashless.ReceivedFile.Complete)
            {
                tbFileText.Text = "";
                for (int i = 0; i < (CurrCashless.ReceivedFile.Length / 8 + 1); i++)
                {
                    string[] newItems = new string[10];
                    newItems[0] = "";
                    for (int j = 0; j < 8; j++)
                    {
                        int idx = i * 8 + j;
                        if (idx < CurrCashless.ReceivedFile.Length)
                        {
                            newItems[j + 1] = string.Format("{0:X02}", CurrCashless.ReceivedFile.Data[idx]);
                            tbFileText.Text += (char)CurrCashless.ReceivedFile.Data[idx];
                        }
                        else
                        {
                            newItems[j + 1] = "";
                        }
                    }
                    ListViewItem lvi = new ListViewItem(newItems);
                    lvwFileData.Items.Add(lvi);
                }
            }
        }
        private void ClearFileStatus()
        {
            tbFileID.Text = "";
            tbMaxBlocks.Text = "";
            tbFileLength.Text = "";
            tbComplete.Text = "";
            tbFileText.Text = "";
            lvwFileData.Items.Clear();
        }
        private void ShowCommStatus()
        {
            sbLastError.Text = CurrCashless.LastError.ToString();
        }
        private void ShowCashlessStatus()
        {
            if (CurrCashless.IsOpen)
            {
                sbStatus.Text = "Open";
                btnOpenClose.Text = "Close Cashless";
            }
            else
            {
                sbStatus.Text = "Closed";
                btnOpenClose.Text = "Open Cashless";
            }
        }
        private void OpenClose()
        {
            if (CurrCashless.IsOpen)
            {
                StopPoll();
                CurrCashless.CloseComm();
                ClearDisplay();
                ClearPollDisplay();
                ClearFileStatus();
                if (CurrCashless.LastError == whCcTalkErrors.Ok)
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
                //CurrCashless.MdbCashlessDeviceAddress = 0x10;
                //CurrCashless.OpenComPort();
                CurrCashless.OpenComm();
                CurrCashless.ResetDevice(100);
                if (CurrCashless.LastError == whCcTalkErrors.Ok)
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
            timerenabled = false;
            btnPoll.Text = "Start Poll";
            sbPollAct.BackColor = SystemColors.Control;
            pollcnt = 0;
            if (CurrCashless.LastError == whCcTalkErrors.Ok)
                SetStatus(CashDeviceStates.Open);
            else SetStatus(CashDeviceStates.Failure);
            ClearPollDisplay();
        }
        private void StartPoll()
        {
            tmrPoll.Enabled = true;
            timerenabled = true;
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
            tbOptions.Text = "";
            tbCurrency.Text = "";
            tbDecimals.Text = "";
            tbDisplay.Text = "";
            sbLastPoll.Text = "";
            sbError.Text = "";
            tbAvailFund.Text = "";
            tbMediaID.Text = "";
            tbVendAmount.Text = "";

            tbItemPrice.Text = "";
            tbItemNumber.Text = "";
            tbItemCurrency.Text = "";
            tbRevalueLimit.Text = "";

            Update();
        }
        private void ReadCashless()
        {
            ClearDisplay();
            // Read selector data
            tbManufacturer.Text = CurrCashless.Manufacturer;
            tbProductCode.Text = CurrCashless.ProductCode;
            tbVersion.Text = CurrCashless.SoftwareRevision;
            tbSerial.Text = string.Format("{0:d8}", CurrCashless.SerialNumber);
            tbOptions.Text = CurrCashless.Options.ToString();

            tbFeatures.Text = CurrCashless.Features.ToString();
            string strfeatures = " / ";
            for (int i = 0; i < CurrCashless.CashlessIdentify.FeatureBytes.Length; i++)
            {
                strfeatures += string.Format("{0:x02} ", CurrCashless.CashlessIdentify.FeatureBytes[CurrCashless.CashlessIdentify.FeatureBytes.Length - i - 1]);
            }
            tbFeatures.Text += strfeatures;

            tbCurrency.Text = CurrCashless.Currency;
            tbDecimals.Text = CurrCashless.Decimals.ToString();

            tbItemPrice.Text = (0.0).ToString();
            tbItemNumber.Text = "1";
            tbItemCurrency.Text = CurrCashless.Currency;

            fstr = "{0:f" + CurrCashless.Decimals.ToString() + "}";
            // Add to global credit list
            bool fnd = false;
            for (int j = 0; j < mfrm.SelCreditCount; j++)
            {
                if (mfrm.GlobalCredits[j].ID == CurrCashless.Currency)
                {
                    fnd = true;
                    break;
                }
            }
            if (!fnd)
            {
                mfrm.SelCreditCount++;
                mfrm.GlobalCredits[mfrm.SelCreditCount - 1].ID = CurrCashless.Currency;
                mfrm.GlobalCredits[mfrm.SelCreditCount - 1].Total = 0;
            }
            ShowCommStatus();
        }
        private void EnableButtons(bool status)
        {
            btnQuit.Enabled = status;
            btnOpenClose.Enabled = status;
            btnRead.Enabled = status && CurrCashless.IsOpen && !tmrPoll.Enabled;
            btnPoll.Enabled = status && CurrCashless.IsOpen;
            btnEnableReader.Enabled = status && CurrCashless.IsOpen;
            btnDisableReader.Enabled = status && CurrCashless.IsOpen;
            btnCancelReader.Enabled = status && CurrCashless.IsOpen;
            btnSetup.Enabled = status && CurrCashless.IsOpen; // && tmrPoll.Enabled;
            btnVendRequest.Enabled = status && CurrCashless.IsOpen && tmrPoll.Enabled;
            btnVendCancel.Enabled = status && CurrCashless.IsOpen && tmrPoll.Enabled;
            btnVendFailure.Enabled = status && CurrCashless.IsOpen && tmrPoll.Enabled;
            btnVendSuccess.Enabled = status && CurrCashless.IsOpen && tmrPoll.Enabled;
            btnSessionComplete.Enabled = status && CurrCashless.IsOpen && tmrPoll.Enabled;

            tbItemPrice.Enabled = status && CurrCashless.IsOpen;
            tbItemNumber.Enabled = status && CurrCashless.IsOpen;
            tbItemCurrency.Enabled = status && CurrCashless.IsOpen;
            btnCashSale.Enabled = status && CurrCashless.IsOpen;

            btnEnableFTL.Enabled = status && CurrCashless.IsOpen && ((CurrCashless.Features & whCashlessFeatures.FTLSupport) == whCashlessFeatures.FTLSupport);
            btnEnableAlwaysIdle.Enabled = status && CurrCashless.IsOpen && ((CurrCashless.Features & whCashlessFeatures.AlwaysIdle) == whCashlessFeatures.AlwaysIdle);
            btnAskBeginSession.Enabled = status && CurrCashless.IsOpen && ((CurrCashless.Features & whCashlessFeatures.AskBeginSession) == whCashlessFeatures.AskBeginSession);
            btnSetDateTime.Enabled = status && CurrCashless.IsOpen;
            if (status) Cursor.Current = Cursors.Arrow;
            else Cursor.Current = Cursors.WaitCursor;
            bttnsstate = status;
            if (timerenabled)
            {
                if (status)
                {
                    tmrPoll.Enabled = true;
                }
                else
                {
                    while (timeractive) Application.DoEvents();
                    tmrPoll.Enabled = false;
                }
            }
        }

        private void CashlessForm_Load(object sender, EventArgs e)
        {
            Text = "Cashless Payment Device " + string.Format("{0:d}", PerNo) + ", Address " + CurrCashless.Address.ToString();
            CurrConfig.LoadWinPos(this, this.Text, false);
            ShowCashlessStatus();
            EnableButtons(true);
            ClearDisplay();
        }
        private void CashlessForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            e.Cancel = true;
            if (btnQuit.Enabled)
            {
                CurrConfig.SaveWinPos(this, this.Text);
                Visible = false; ;
            }
        }
        private void CashlessForm_VisibleChanged(object sender, EventArgs e)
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
            ShowCashlessStatus();
            ShowCommStatus();
            EnableButtons(true);
        }
        private void btnRead_Click(object sender, EventArgs e)
        {
            EnableButtons(false);
            ReadCashless();
            ShowCommStatus();
            EnableButtons(true);
        }
        private void btnPoll_Click(object sender, EventArgs e)
        {
            EnableButtons(false);
            if (timerenabled) StopPoll(); else StartPoll();
            EnableButtons(true);
        }

        private void btnEnableReader_Click(object sender, EventArgs e)
        {
            EnableButtons(false);
            CurrCashless.SetState(whCashlessState.Enable);
            EnableButtons(true);
        }
        private void btnDisable_Click(object sender, EventArgs e)
        {
            EnableButtons(false);
            CurrCashless.SetState(whCashlessState.Disable);
            EnableButtons(true);
        }
        private void btnCancelReader_Click(object sender, EventArgs e)
        {
            EnableButtons(false);
            CurrCashless.SetState(whCashlessState.Cancel);
            EnableButtons(true);
        }
        private void btnSetDateTime_Click(object sender, EventArgs e)
        {
            EnableButtons(false);
            CurrCashless.SetDateTime(DateTime.Now);
            EnableButtons(true);
        }

        private void btnSetup_Click(object sender, EventArgs e)
        {
            EnableButtons(false);
            try
            {
                double maxprice = double.Parse(tbMaxPrice.Text);
                double minprice = double.Parse(tbMinPrice.Text);
                CurrCashless.SetupCashless(minprice, maxprice);
            }
            catch { }
            EnableButtons(true);
        }

        private void btnVendRequest_Click(object sender, EventArgs e)
        {
            EnableButtons(false);
            try
            {
                double price = double.Parse(tbPrice.Text);
                CurrCashless.VendRequest(price, -1);
                tbVendAmount.Text = "";
            }
            catch { }
            EnableButtons(true);

        }

        private void btnVendFailure_Click(object sender, EventArgs e)
        {
            EnableButtons(false);
            CurrCashless.SetVendState(whVendState.Failure);
            vendamount = 0.0;
            tbVendAmount.Text = "";
            EnableButtons(true);
        }
        private void btnVendSuccess_Click(object sender, EventArgs e)
        {
            EnableButtons(false);
            CurrCashless.SetVendState(whVendState.Success);
            if (CurrCashless.LastError == whCcTalkErrors.Ok)
            {
                for (int j = 0; j < mfrm.SelCreditCount; j++)
                {
                    if (mfrm.GlobalCredits[j].ID == CurrCashless.Currency)
                    {
                        mfrm.GlobalCredits[j].Total += vendamount;
                        mfrm.ShowCredits();
                    }
                }
            }
            vendamount = 0.0;
            tbVendAmount.Text = "";
            EnableButtons(true);
        }
        private void btnVendCancel_Click(object sender, EventArgs e)
        {
            EnableButtons(false);
            CurrCashless.SetVendState(whVendState.Cancel);
            vendamount = 0.0;
            tbVendAmount.Text = "";
            EnableButtons(true);
        }
        private void btnSessionComplete_Click(object sender, EventArgs e)
        {
            EnableButtons(false);
            CurrCashless.SetVendState(whVendState.Complete);
            EnableButtons(true);
        }

        private void btnEnableFTL_Click(object sender, EventArgs e)
        {
            EnableButtons(false);
            CurrCashless.EnableFeatures(whCashlessFeatures.FTLSupport);
            EnableButtons(true);
        }
        private void btnEnableAlwaysIdle_Click(object sender, EventArgs e)
        {
            EnableButtons(false);
            CurrCashless.EnableFeatures(whCashlessFeatures.AlwaysIdle);
            EnableButtons(true);
        }
        private void btnAskBeginSession_Click(object sender, EventArgs e)
        {
            EnableButtons(false);
            CurrCashless.EnableFeatures(whCashlessFeatures.AskBeginSession);
            EnableButtons(true);
        }

        private void btnCashSale_Click(object sender, EventArgs e)
        {
            EnableButtons(false);
            tbCashSaleResult.Text = "";
            try
            {
                double itemprice = double.Parse(tbItemPrice.Text);
                int itemnumber = int.Parse(tbItemNumber.Text);
                string itemcurrency = tbItemCurrency.Text;

                CurrCashless.LogCashSale(itemprice, itemnumber, itemcurrency);
                tbCashSaleResult.Text = CurrCashless.LastError.ToString();
            }
            catch { tbCashSaleResult.Text = "Parameter Error"; };
            EnableButtons(true);
        }

        private void btnRevalueLimit_Click(object sender, EventArgs e)
        {
            EnableButtons(false);
            CurrCashless.GetRevalueLimit();
            EnableButtons(true);
        }
        private void btnRevalueRequest_Click(object sender, EventArgs e)
        {
            EnableButtons(false);
            try
            {
                double revamnt = double.Parse(tbRevalueAmount.Text);
                CurrCashless.RevalueRequest(revamnt);
            }
            catch { }
            EnableButtons(true);
        }

        private void tmrPoll_Tick(object sender, EventArgs e)
        {
            timeractive = true;
            tmrPoll.Enabled = false;
            pollcnt++;

            whCashlessPollResponse pollresp = new whCashlessPollResponse();

            // Poll device
            CurrCashless.PollCashless(ref pollresp);
            if (CurrCashless.LastError == whCcTalkErrors.Ok)
            {
                if (pollresp.Status != whCashlessPollEvent.Null)
                {
                    sbLastPoll.Text = pollresp.Status.ToString();
                    sbError.Text = pollresp.Error.ToString();
                    switch (pollresp.Status)
                    {
                        case whCashlessPollEvent.Display:
                            tbDisplay.Lines = pollresp.Display.Data;
                            tmrDisplay.Interval = pollresp.Display.Duration;
                            tmrDisplay.Enabled = true;
                            break;
                        case whCashlessPollEvent.RevalueLimit:
                            tbRevalueLimit.Text = string.Format(fstr, pollresp.Amount);
                            break;
                        case whCashlessPollEvent.BeginSession:
                            tbAvailFund.Text = string.Format(fstr, pollresp.Amount);
                            tbMediaID.Text = string.Format("{0:d10}", pollresp.MediaID);
                            tbVendAmount.Text = "";
                            break;
                        case whCashlessPollEvent.Cancelled:
                        case whCashlessPollEvent.CancelRequest:
                            tbAvailFund.Text = "";
                            tbMediaID.Text = "";
                            tbVendAmount.Text = "";
                            break;
                        case whCashlessPollEvent.EndSession:
                            tbAvailFund.Text = "";
                            tbMediaID.Text = "";
                            break;
                        case whCashlessPollEvent.VendApproved:
                            tbVendAmount.Text = string.Format(fstr, pollresp.Amount);
                            vendamount = pollresp.Amount;
                            break;
                        case whCashlessPollEvent.TimeDateRequest:
                            CurrCashless.SetDateTime(DateTime.Now);
                            break;
                        case whCashlessPollEvent.RequestToReceive:
                            break;
                        case whCashlessPollEvent.RequestToSend:
                            lvwFileData.Items.Clear();
                            tbFileText.Text = "";
                            ShowFileStatus();
                            break;
                        case whCashlessPollEvent.SendBlock:
                            ShowFileStatus();
                            break;
                    }
                }
                sbDevStatus.Text = CurrCashless.Status.ToString();
            }
            else
            {
                sbLastPoll.Text = "";
            }

            // Show polling activity
            if ((pollcnt % 2) == 0)
            {
                if (CurrCashless.LastError == whCcTalkErrors.Ok)
                    sbPollAct.BackColor = Color.Green;
                else sbPollAct.BackColor = Color.Red;
            }
            else
            {
                sbPollAct.BackColor = SystemColors.Control;
            }
            ShowCommStatus();
            tmrPoll.Enabled = true;
            timeractive = false;
            EnableButtons(bttnsstate);
        }

        private void tmrDisplay_Tick(object sender, EventArgs e)
        {
            tbDisplay.Lines = new string[] { "", "" };
            tmrDisplay.Enabled = false;
        }

    }
}

