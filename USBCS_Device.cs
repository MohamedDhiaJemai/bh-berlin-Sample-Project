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
    public enum CashDeviceStates
    {
        Closed,
        Open,
        Polling,
        Failure,
    }

    public partial class CashDeviceForm : Form
    {
        public CashDeviceForm()
        {
            InitializeComponent();
            Category = whCcTalkCategory.Unknown;
        }
        public CashDeviceStates Status
        {
            get { return currstate; }
        }
        public bool WasVisible
        {
            get { return vbi; }
            set { vbi = value; }
        }

        public whCcTalkCategory Category;

        internal bool vbi;
        internal CashDeviceStates currstate;

        private void CashDeviceForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            e.Cancel = true;
            Visible = false; ;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}