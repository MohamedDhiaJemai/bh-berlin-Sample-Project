/******************************************************************************/
/*                                                                            */
/*   Demo Project for ccTalk communication class                              */
/*                                                                            */
/*   wh Münzprüfer Berlin GmbH                                                */
/*   Teltower Damm 276                                                        */
/*   14167 Berlin                                                             */
/*                                                                            */
/*   Germany                                                                  */
/*                                                                            */
/*   2006 - 2010                                                              */
/*                                                                            */
/******************************************************************************/

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Threading;
using System.Runtime.Serialization.Formatters.Binary;
using System.IO;

using whCcTalkCommunication;
using ECBCurrencyInfos;

using SystemMenus;

namespace CcTalkDevices
{
    // Credits per ID
    public struct SelCredit
    {
        public string ID;
        public double Total;
    }

    public partial class FrmMain : Form
    {

        public FrmMain()
        {
            int i;

            InitializeComponent();
            CurrentDevs = new whCcTalkDeviceList();
            DeviceWindows = new CashDeviceForm[0];
            CurrConfig = new USBSelConfig();
            Currencies = new ECBCurrencyList();

            GlobalCredits = new SelCredit[Currencies.Count];
            SelCreditCount = 0;

            cbBaseCurrency.Items.Clear();
            for (i = 0; i < Currencies.Count; i++)
            {
                cbBaseCurrency.Items.Add(Currencies.GetCurrency(i).Code);
            }
            cbBaseCurrency.SelectedIndex = 0;
            tbTotal.Text = "";

            sysmen = new SystemMenu(this);
            miSep00 = new SystemMenuItem("-", sysmen);
            sysmen.Add(miSep00);
            miToTray = new SystemMenuItem("Minimize To Tray", sysmen);
            sysmen.Add(miToTray);
            miToTray.Click += new EventHandler(miToTray_Click);
            INotify.Visible = false;
        }

        // Window
        private SystemMenu sysmen;
        private SystemMenuItem miToTray, miSep00;
        private whPortTypes[] PortTypeList = new whPortTypes[0];

        // Credit and currencies
        public SelCredit[] GlobalCredits;
        public int SelCreditCount;
        public void ShowDevicesStates()
        {
            int i;
            for (i = 0; i < DeviceWindows.Length; i++)
            {
                if (DeviceWindows[i] != null)
                    lvDevices.Items[i].SubItems[8].Text = DeviceWindows[i].Status.ToString();
            }
            Update();
        }
        public void ShowCurrencies()
        {
            int i;

            ECBCurrency ccurr;
            lvCurrencies.Items.Clear();
            for (i = 0; i < Currencies.Count; i++)
            {
                ccurr = Currencies.GetCurrency(i);
                string[] newItems = new string[] 
                {
                    "",
                    ccurr.Code,
                    string.Format("{0:d3}", ccurr.NumericCode),
                    ccurr.Description,
                    ccurr.SelectorID,
                    string.Format("{0:f4}", ccurr.Rate),
                    string.Format("{0:d}", ccurr.Date),
                };
                ListViewItem lvi = new ListViewItem(newItems);
                lvCurrencies.Items.Add(lvi);
            }
            cbBaseCurrency.SelectedIndex = (cbBaseCurrency.Items.IndexOf(CurrConfig.BaseCurrency));
        }
        public void ClearCredits()
        {
            int i;

            for (i = 0; i < SelCreditCount; i++) GlobalCredits[i].Total = 0;
        }
        public void ShowCredits()
        {
            int i;
            ECBCurrency ccurr, bcurr;

            lvCredits.Items.Clear();
            TotalCredit = 0;
            bcurr = Currencies.GetCurrency(cbBaseCurrency.SelectedIndex);
            for (i = 0; i < SelCreditCount; i++)
            {
                ccurr = Currencies.RetrieveCurrency(GlobalCredits[i].ID);
                if (ccurr.Rate > 0.00001)
                {
                    string[] newItems = new string[] 
                    {
                        "",
                        string.Format("{0:f" + ccurr.Decimals.ToString() + "}", GlobalCredits[i].Total),
                        ccurr.Code,
                    };
                    ListViewItem lvi = new ListViewItem(newItems);
                    lvCredits.Items.Add(lvi);
                    TotalCredit += GlobalCredits[i].Total * bcurr.Rate / ccurr.Rate;
                }
            }
            if (SelCreditCount > 0)
                tbTotal.Text = string.Format("{0:f" + bcurr.Decimals.ToString() + "}", TotalCredit);
            else tbTotal.Text = "";
            if (TotalCredit > 0.0001)
            {
                INotify.Text = "Credit: " + tbTotal.Text + " " + cbBaseCurrency.Text;
            }
            else
            {
                INotify.Text = Text;
            }
        }

        private bool Showing = false;

        private void EnableButtons(bool status)
        {
            btnOpen.Enabled = false;
            btnClearCredits.Enabled = status;
            btnQuit.Enabled = status;
            btnSearch.Enabled = status && (CurrConfig.SearchOptions != whSearchOptions.SearchNothing);
            btnSaveDevices.Enabled = status && (CurrentDevs.Count > 0);
            btnLoadDevices.Enabled = status && !DevicesActive();
            btnUpdateRates.Enabled = status; // && Currencies.CheckConnection();
            chkAutoLoad.Enabled = status;

            nudMdbReceiveTimeout.Enabled = status;
            nudCcTalkReceiveTimeout.Enabled = status;

            chkInDepthSearch.Enabled = status && ((CurrConfig.SearchOptions & whSearchOptions.SearchCcTalk) == whSearchOptions.SearchCcTalk);
            chkSearchMDB.Enabled = status;
            chkSearchCDM.Enabled = status;
            chkSearchCcTalk.Enabled = status;
            chkSearchEBDS.Enabled = status;
            chkSearchID003.Enabled = status;

            cbxPortType.Enabled = status;
            tbxPinCode.Enabled = status;
            if (status) Cursor.Current = Cursors.Arrow;
            else Cursor.Current = Cursors.WaitCursor;
        }

        // Handling the tray icon
        private void RestoreWindow()
        {
            int i;
            Show();
            for (i = 0; i < DeviceWindows.Length; i++)
            {
                if (DeviceWindows != null)
                    if (DeviceWindows[i].WasVisible) DeviceWindows[i].Show();
            }
            INotify.Visible = false;
        }
        private void miToTray_Click(object sender, EventArgs e)
        {
            int i;
            Hide();
            for (i = 0; i < DeviceWindows.Length; i++)
            {
                if (DeviceWindows != null)
                {
                    DeviceWindows[i].WasVisible = DeviceWindows[i].Visible;
                    DeviceWindows[i].Hide();
                }
            }
            INotify.Visible = true;
        }
        private void tsmiRestore_Click(object sender, EventArgs e)
        {
            RestoreWindow();
        }
        private void tsmiClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private bool DevicesActive()
        {
            bool DevsActive;
            int i;
            DevsActive = false;
            for (i = 0; i < DeviceWindows.Length; i++)
            {
                if (DeviceWindows != null)
                {
                    if ((CurrentDevs.CcTalkDevices[i] != null) &&
                        ((DeviceWindows[i].Status == CashDeviceStates.Open) || (DeviceWindows[i].Status == CashDeviceStates.Polling)))
                    {
                        DevsActive = true;
                        break;
                    }
                }
            }
            return DevsActive;
        }
        private void CloseDevices()
        {
            int i;
            for (i = 0; i < DeviceWindows.Length; i++) if (CurrentDevs.CcTalkDevices[i] != null)
                {
                    if (DeviceWindows != null)
                    {
                        DeviceWindows[i].Close();
                        CurrentDevs.CcTalkDevices[i].CloseComm();
                    }
                }
        }

        private void FrmMain_Load(object sender, EventArgs e)
        {
            CurrConfig.Load();
            CurrConfig.LoadWinPos(this, "Main", true);
            CurrConfig.LoadListViewCols(lvDevices, "DeviceList");
            CurrConfig.LoadListViewCols(lvCredits, "CreditList");
            CurrConfig.LoadListViewCols(lvCurrencies, "CurrencyList");
            Showing = true;
            chkInDepthSearch.Checked = CurrConfig.InDepthSearch;
            chkSearchCcTalk.Checked = (CurrConfig.SearchOptions & whSearchOptions.SearchCcTalk) == whSearchOptions.SearchCcTalk;
            chkSearchMDB.Checked = (CurrConfig.SearchOptions & whSearchOptions.SearchMDB) == whSearchOptions.SearchMDB;
            chkSearchCDM.Checked = (CurrConfig.SearchOptions & whSearchOptions.SearchCDM) == whSearchOptions.SearchCDM;
            chkSearchEBDS.Checked = (CurrConfig.SearchOptions & whSearchOptions.SearchEBDS) == whSearchOptions.SearchEBDS;
            chkSearchID003.Checked = (CurrConfig.SearchOptions & whSearchOptions.SearchID003) == whSearchOptions.SearchID003;

            chkAutoLoad.Checked = CurrConfig.AutoLoadList;
            tbxPinCode.Text = CurrConfig.PINCode;
            try
            {
                nudCcTalkReceiveTimeout.Value = CurrConfig.CcTalkReceiveTimeout;
                nudMdbReceiveTimeout.Value = CurrConfig.MdbReceiveTimeout;
            }
            catch { };
            ShowCurrencies();
            label03.Text = "Version " + Application.ProductVersion;
#if DEBUG
            label03.Text += " (Debug)";
#endif
            cbxPortType.Items.Clear();
            int prtno = 0;
            do
            {
                try
                {
                    whPortTypes prttp = (whPortTypes)prtno;
                    string prtnm = prttp.ToString();
                    if (prtnm == prtno.ToString()) break;
                    cbxPortType.Items.Add(prtnm);
                    if (prtnm == CurrConfig.PortType) cbxPortType.SelectedIndex = prtno;
                    prtno++;
                }
                catch { break; }
            } while (true);
            if (CurrConfig.AutoLoadList)
            {
                LoadDevices();
                ShowDevices();
            }
            Showing = false;
            EnableButtons(true);
        }
        private void FrmMain_FormClosing(object sender, FormClosingEventArgs e)
        {
            e.Cancel = !btnQuit.Enabled;
            if (!e.Cancel)
            {
                if (DevicesActive())
                {
#if !DEBUG
                    e.Cancel = MessageBox.Show(
                                this,
                                "There are open devices. Close application anyway?\t",
                                Text,
                                MessageBoxButtons.OKCancel,
                                MessageBoxIcon.Exclamation,
                                MessageBoxDefaultButton.Button2) == DialogResult.Cancel;
#endif
                }
                if (!e.Cancel)
                {
                    CurrConfig.SaveListViewCols(lvDevices, "DeviceList");
                    CurrConfig.SaveListViewCols(lvCredits, "CreditList");
                    CurrConfig.SaveListViewCols(lvCurrencies, "CurrencyList");
                    CurrConfig.SaveWinPos(this, "Main");
                    CurrConfig.Save();
                }
            }
        }
        private void BtnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
        private void FrmMain_Resize(object sender, EventArgs e)
        {
            int i;

            for (i = 0; i < DeviceWindows.Length; i++)
                if (DeviceWindows[i] != null)
                    DeviceWindows[i].WindowState = this.WindowState;
        }

        // List of active USB coin CcTalkDevices and related windows
        private whCcTalkDeviceList CurrentDevs;
        private CashDeviceForm[] DeviceWindows;
        // Currencies
        private ECBCurrencyList Currencies;
        private double TotalCredit;
        // Configuration
        private USBSelConfig CurrConfig;

        // Show current devices
        private void ShowDevices()
        {
            switch (CurrentDevs.Count)
            {
                case 0:
                    {
                        label02.Text = "No devices found.";
                        break;
                    }
                case 1:
                    {
                        label02.Text = "One device found.";
                        break;
                    }
                default:
                    {
                        label02.Text = CurrentDevs.Count.ToString() + " devices found.";
                        break;
                    }
            }

            // Create windows for devices
            if (CurrentDevs.Count > 0)
            {
                DeviceWindows = new CashDeviceForm[CurrentDevs.Count];
                int cscnt = 0;
                int bvcnt = 0;
                int pocnt = 0;
                int prcnt = 0;
                int cgcnt = 0;
                int sccnt = 0;
                int fdcnt = 0;
                int clcnt = 0;
                for (int i = 0; i < CurrentDevs.Count; i++) DeviceWindows[i] = null;
                for (int i = 0; i < CurrentDevs.Count; i++)
                {
                    if (CurrentDevs.CcTalkDevices[i].OpenComm() == whCcTalkErrors.Ok)
                    {
                        //CurrentDevs.CcTalkDevices[i].SendBreak();
                        switch (CurrentDevs.CcTalkDevices[i].Category)
                        {
                            case whCcTalkCategory.CoinScale:
                                DeviceWindows[i] = new ScaleForm(CurrentDevs.CcTalkDevices[i], CurrConfig, this, sccnt++ + 1);
                                break;
                            case whCcTalkCategory.CoinSelector:
                                DeviceWindows[i] = new SelectorForm(CurrentDevs.CcTalkDevices[i], CurrConfig, this, cscnt++ + 1);
                                break;
                            case whCcTalkCategory.BillValidator:
                                DeviceWindows[i] = new ValidatorForm(CurrentDevs.CcTalkDevices[i], CurrConfig, this, bvcnt++ + 1);
                                break;
                            case whCcTalkCategory.PayOut:
                                DeviceWindows[i] = new PayoutForm(CurrentDevs.CcTalkDevices[i], CurrConfig, this, pocnt++ + 1);
                                break;
                            case whCcTalkCategory.Peripheral:
                                DeviceWindows[i] = new PeripheralForm(CurrentDevs.CcTalkDevices[i], CurrConfig, this, prcnt++ + 1);
                                break;
                            case whCcTalkCategory.ChangeGiver:
                                DeviceWindows[i] = new ChangeGiverForm(CurrentDevs.CcTalkDevices[i], CurrConfig, this, cgcnt++ + 1);
                                break;
                            case whCcTalkCategory.CoinFeeder:
                                DeviceWindows[i] = new FeederForm(CurrentDevs.CcTalkDevices[i], CurrConfig, this, fdcnt++ + 1);
                                break;
                            case whCcTalkCategory.Cashless:
                                DeviceWindows[i] = new CashlessForm(CurrentDevs.CcTalkDevices[i], CurrConfig, this, clcnt++ + 1);
                                break;
                            case whCcTalkCategory.EscrowSorter:
                                DeviceWindows[i] = new EscrowSorterForm(CurrentDevs.CcTalkDevices[i], CurrConfig, this, clcnt++ + 1);
                                break;
                            case whCcTalkCategory.SerialBillDispenser:
                                DeviceWindows[i] = new SerialBillDispenserForm(CurrentDevs.CcTalkDevices[i], CurrConfig, this, clcnt++ + 1);
                                break;
                            case whCcTalkCategory.CoinAccelerator:
                                DeviceWindows[i] = new CoinAcceleratorForm(CurrentDevs.CcTalkDevices[i], CurrConfig, this, clcnt++ + 1);
                                break;
                            case whCcTalkCategory.AntiPinSystem:
                                DeviceWindows[i] = new AntiPinForm(CurrentDevs.CcTalkDevices[i], CurrConfig, this, clcnt++ + 1);
                                break;
                            default:
                                DeviceWindows[i] = new UnsupportedForm(CurrentDevs.CcTalkDevices[i], CurrConfig);
                                break;
                        }
                        string encmode = CurrentDevs.CcTalkDevices[i].EncryptionMode.ToString();
                        switch (CurrentDevs.CcTalkDevices[i].EncryptionMode)
                        {
                            case whCcTalkEncryption.None:
                                encmode = "None";
                                break;
                            case whCcTalkEncryption.McBnv:
                                encmode = "BNV";
                                break;
                            //case whCcTalkEncryption.AcmiAes:
                            //    encmode = "ACMI AES";
                            //        break;
                        }
                        string[] newItems = new string[] 
                        {
                            "",
                            string.Format("{0:d2}", CurrentDevs.CcTalkDevices[i].Port),
                            string.Format("{0:d3}", CurrentDevs.CcTalkDevices[i].Address),
                            encmode,
                            CurrentDevs.CcTalkDevices[i].CategoryString,
                            CurrentDevs.CcTalkDevices[i].Manufacturer,
                            string.Format("{0:d8}", CurrentDevs.CcTalkDevices[i].SerialNumber),
                            CurrentDevs.CcTalkDevices[i].SoftwareRevision,
                            DeviceWindows[i].Status.ToString(),
                        };
                        ListViewItem lvi = new ListViewItem(newItems);
                        lvDevices.Items.Add(lvi);
                        CurrentDevs.CcTalkDevices[i].CloseComm();
                    }
                    else
                    {
                        string errstr;
                        switch (CurrentDevs.CcTalkDevices[i].LastError)
                        {
                            case whCcTalkErrors.UnSupported:
                                errstr = "Unsupported device";
                                break;
                            case whCcTalkErrors.NoDevice:
                            case whCcTalkErrors.RcvTimout:
                                errstr = "Missing device";
                                break;
                            default:
                                errstr = "Error opening device";
                                break;
                        }
                        string[] newItems = new string[] 
                        {
                            "",
                            string.Format("{0:d2}", CurrentDevs.CcTalkDevices[i].Port),
                            string.Format("{0:d3}", CurrentDevs.CcTalkDevices[i].Address),
                            "",
                            errstr,
                            "",
                            "",
                            "",
                            "",
                        };
                        ListViewItem lvi = new ListViewItem(newItems);
                        lvDevices.Items.Add(lvi);
                        CurrentDevs.CcTalkDevices[i] = null;
                    }
                }
                for (int i = 0; i < CurrentDevs.Count; i++)
                {
                    if ((CurrentDevs.CcTalkDevices[i] != null) && (DeviceWindows[i].Category == whCcTalkCategory.CoinSelector))
                    {
                        for (int j = 0; j < CurrentDevs.Count; j++)
                        {
                            if ((DeviceWindows[j] != null) && (DeviceWindows[j].Category == whCcTalkCategory.CoinFeeder))
                            {
                                ((SelectorForm)DeviceWindows[i]).HandleSelectorCoin += ((FeederForm)DeviceWindows[j]).NextSelectorCoin;
                                ((FeederForm)DeviceWindows[j]).CanSynchronise = true;
                                break;
                            }
                        }
                        break;
                    }
                }
            }
        }

        private static string ListFileName = "ctalkDevices.devlst";
        // Load and save list of devices
        private void SaveDevices()
        {
            FileStream fs = new FileStream(Application.StartupPath + "\\" + ListFileName, FileMode.Create);
            BinaryFormatter formatter = new BinaryFormatter();
            for (int i = 0; i < CurrentDevs.Count; i++)
                if (CurrentDevs.CcTalkDevices[i] != null)
                {
                    whCcTalkListDevice lstdev = new whCcTalkListDevice(CurrentDevs.CcTalkDevices[i]);
                    formatter.Serialize(fs, lstdev);
                }
            fs.Close();
        }
        private void LoadDevices()
        {
            byte[] pin = new byte[6] { 1, 2, 3, 4, 5, 6 };
            if (tbxPinCode.Text.Length == 6)
            {
                try
                {
                    for (int i = 0; i < 6; i++) pin[i] = byte.Parse(tbxPinCode.Text.Substring(i, 1));
                }
                catch { pin = new byte[6] { 1, 2, 3, 4, 5, 6 }; }
            }
            lvDevices.Items.Clear();
            try
            {
                FileStream fs = new FileStream(Application.StartupPath + "\\" + ListFileName, FileMode.Open);
                BinaryFormatter formatter = new BinaryFormatter();
                CurrentDevs.Count = 0;
                try
                {
                    for (int i = 0; i < CurrentDevs.CcTalkDevices.Length; i++)
                    {
                        whCcTalkListDevice lstdev = (whCcTalkListDevice)formatter.Deserialize(fs);
                        CurrentDevs.CcTalkDevices[i] = new whCcTalkComm(lstdev);
                        CurrentDevs.CcTalkDevices[i].InitPINCode(pin);
                        CurrentDevs.CcTalkDevices[i].CcTalkReceiveTimeout = CurrConfig.CcTalkReceiveTimeout;
                        CurrentDevs.CcTalkDevices[i].MdbReceiveTimeout = CurrConfig.MdbReceiveTimeout;
                        CurrentDevs.Count++;
                    }
                }
                catch { };
                fs.Close();
            }
            catch { };
        }

        private void BtnSearch_Click(object sender, EventArgs e)
        {
            tcSelectors.SelectedTab = tpDevices;
            EnableButtons(false);
            if (DevicesActive())
            {
                MessageBox.Show(
                            this,
                            "There are open devices. Please close devices before searching\t",
                            Text,
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Exclamation,
                            MessageBoxDefaultButton.Button1);
                EnableButtons(true);
                return;
            }
            CloseDevices();
            label02.Text = "";
            lvDevices.Items.Clear();
            for (int i = 0; i < DeviceWindows.Length; i++)
                if (DeviceWindows[i] != null)
                    DeviceWindows[i].Close();
            ShowCredits();
            Update();

            byte[] pin = new byte[6] { 1, 2, 3, 4, 5, 6 };
            if (tbxPinCode.Text.Length == 6)
            {
                try
                {
                    for (int i = 0; i < 6; i++) pin[i] = byte.Parse(tbxPinCode.Text.Substring(i, 1));
                }
                catch { pin = new byte[6] { 1, 2, 3, 4, 5, 6 }; }
            }
            DeviceWindows = new CashDeviceForm[0];

            CurrentDevs.InDepthSearch = chkInDepthSearch.Checked;
            CurrentDevs.Options = CurrConfig.SearchOptions;

            CurrentDevs.SearchPortType = (whPortTypes)cbxPortType.SelectedIndex;
            CurrentDevs.CcTalkReceiveTimeout = CurrConfig.CcTalkReceiveTimeout;
            CurrentDevs.MdbReceiveTimeout = CurrConfig.MdbReceiveTimeout;
            CurrentDevs.SearchDevices(pin);

            ShowDevices();

            EnableButtons(true);
        }
        private void btnSaveDevices_Click(object sender, EventArgs e)
        {
            EnableButtons(false);
            SaveDevices();
            EnableButtons(true);
        }
        private void btnLoadDevices_Click(object sender, EventArgs e)
        {
            EnableButtons(false);
            LoadDevices();
            ShowDevices();
            EnableButtons(true);
        }

        private void lvDevices_DoubleClick(object sender, EventArgs e)
        {
            int devidx;

            devidx = lvDevices.FocusedItem.Index;
            if ((CurrentDevs.CcTalkDevices[devidx] != null) && ((CurrentDevs.Count > 0) && (devidx < CurrentDevs.Count)))
            {
                if (DeviceWindows[devidx].Visible)
                {
                    DeviceWindows[devidx].BringToFront();
                }
                else
                {
                    DeviceWindows[devidx].Show();
                }
            }
        }
        private void lvDevices_Click(object sender, EventArgs e)
        {
            int devidx;

            devidx = lvDevices.FocusedItem.Index;
            btnOpen.Enabled = ((CurrentDevs.Count > 0) && (devidx < CurrentDevs.Count));
        }

        private void btnClearCredits_Click(object sender, EventArgs e)
        {
            EnableButtons(false);
            ClearCredits();
            ShowCredits();
            EnableButtons(true);
        }

        private void btnUpdateRates_Click(object sender, EventArgs e)
        {
            EnableButtons(false);
            Update();
            switch (Currencies.UpdateRates())
            {
                case ECBCurrencyErrors.Ok:
                    {
                        label01.Text = "Source: " + Currencies.Source;
                        break;
                    }
                case ECBCurrencyErrors.XMLFormat:
                    {
                        label01.Text = "Update failed: XML source corrupted.";
                        break;
                    }
                case ECBCurrencyErrors.XMLNotFound:
                    {
                        label01.Text = "Update failed: XML source not found.";
                        break;
                    }
            }
            ShowCurrencies();
            ShowCredits();
            EnableButtons(true);
        }

        private void cbBaseCurrency_SelectedIndexChanged(object sender, EventArgs e)
        {
            CurrConfig.BaseCurrency = cbBaseCurrency.Items[cbBaseCurrency.SelectedIndex].ToString();
            ShowCredits();
        }

        private void chkInDepthSearch_CheckedChanged(object sender, EventArgs e)
        {
            CurrConfig.InDepthSearch = chkInDepthSearch.Checked;
        }
        private void chkAutoLoad_CheckedChanged(object sender, EventArgs e)
        {
            CurrConfig.AutoLoadList = chkAutoLoad.Checked;
        }

        private void cbxPortType_SelectedIndexChanged(object sender, EventArgs e)
        {
            CurrConfig.PortType = cbxPortType.Items[cbxPortType.SelectedIndex].ToString();
        }
        private void nudCcTalkReceiveTimeout_ValueChanged(object sender, EventArgs e)
        {
            CurrConfig.CcTalkReceiveTimeout = (int)nudCcTalkReceiveTimeout.Value;
        }
        private void nudMdbReceiveTimeout_ValueChanged(object sender, EventArgs e)
        {
            CurrConfig.MdbReceiveTimeout = (int)nudMdbReceiveTimeout.Value;
        }

        private void tbxPinCode_TextChanged(object sender, EventArgs e)
        {
            if (tbxPinCode.Text.Length == 6)
                CurrConfig.PINCode = tbxPinCode.Text;
        }

        private void chkSearchMDB_CheckedChanged(object sender, EventArgs e)
        {
            if (!Showing)
            {
                if (chkSearchMDB.Checked)
                    CurrConfig.SearchOptions |= whSearchOptions.SearchMDB;
                else
                    CurrConfig.SearchOptions &= ~whSearchOptions.SearchMDB;
                EnableButtons(true);
            }
        }
        private void chkSearchCDM_CheckedChanged(object sender, EventArgs e)
        {
            if (!Showing)
            {
                if (chkSearchCDM.Checked)
                    CurrConfig.SearchOptions |= whSearchOptions.SearchCDM;
                else
                    CurrConfig.SearchOptions &= ~whSearchOptions.SearchCDM;
                EnableButtons(true);
            }
        }
        private void chkSearchCcTalk_CheckedChanged(object sender, EventArgs e)
        {
            if (!Showing)
            {
                if (chkSearchCcTalk.Checked)
                    CurrConfig.SearchOptions |= whSearchOptions.SearchCcTalk;
                else
                    CurrConfig.SearchOptions &= ~whSearchOptions.SearchCcTalk;
                EnableButtons(true);
            }
        }
        private void chkSearchEDBS_CheckedChanged(object sender, EventArgs e)
        {
            if (!Showing)
            {
                if (chkSearchEBDS.Checked)
                    CurrConfig.SearchOptions |= whSearchOptions.SearchEBDS;
                else
                    CurrConfig.SearchOptions &= ~whSearchOptions.SearchEBDS;
                EnableButtons(true);
            }
        }

        private void chkSearchID003_CheckedChanged(object sender, EventArgs e)
        {
            {
                if (chkSearchID003.Checked)
                    CurrConfig.SearchOptions |= whSearchOptions.SearchID003;
                else
                    CurrConfig.SearchOptions &= ~whSearchOptions.SearchID003;
                EnableButtons(true);
            }
        }

    }
}