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
    public partial class UnsupportedForm : CcTalkDevices.CashDeviceForm
    {
        public UnsupportedForm(whCcTalkComm lnkdev, USBSelConfig cconf)
        {
            InitializeComponent();
            CurrConfig = cconf;
            label01.Text = "Unsupported ccTalk Device: " + "\n\n" + lnkdev.CategoryString;
        }

        private USBSelConfig CurrConfig;

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void UnsupportedForm_Load(object sender, EventArgs e)
        {
            CurrConfig.LoadWinPos(this, this.Text, false);
        }

        private void UnsupportedForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            CurrConfig.SaveWinPos(this, this.Text);
        }
    }
}

