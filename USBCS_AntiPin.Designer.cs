namespace CcTalkDevices
{
    partial class AntiPinForm
    {
        /// <summary>
        /// Erforderliche Designervariable.
        /// </summary>
    private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Verwendete Ressourcen bereinigen.
        /// </summary>
        /// <param name="disposing">True, wenn verwaltete Ressourcen gelöscht werden sollen; andernfalls False.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Vom Windows Form-Designer generierter Code

        /// <summary>
        /// Erforderliche Methode für die Designerunterstützung.
        /// Der Inhalt der Methode darf nicht mit dem Code-Editor geändert werden.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AntiPinForm));
            this.btnRead = new System.Windows.Forms.Button();
            this.btnOpenClose = new System.Windows.Forms.Button();
            this.btnQuit = new System.Windows.Forms.Button();
            this.ssPay = new System.Windows.Forms.StatusStrip();
            this.sbPollAct = new System.Windows.Forms.ToolStripStatusLabel();
            this.sbStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.sbLastError = new System.Windows.Forms.ToolStripStatusLabel();
            this.sbLabel01 = new System.Windows.Forms.ToolStripStatusLabel();
            this.sbLastPoll = new System.Windows.Forms.ToolStripStatusLabel();
            this.tbSerial = new System.Windows.Forms.TextBox();
            this.label05 = new System.Windows.Forms.Label();
            this.tbProductCode = new System.Windows.Forms.TextBox();
            this.label04 = new System.Windows.Forms.Label();
            this.tbVersion = new System.Windows.Forms.TextBox();
            this.label03 = new System.Windows.Forms.Label();
            this.tbManufacturer = new System.Windows.Forms.TextBox();
            this.label01 = new System.Windows.Forms.Label();
            this.tmrPoll = new System.Windows.Forms.Timer(this.components);
            this.btnPoll = new System.Windows.Forms.Button();
            this.tbStatus = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.tbError = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.label3 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnModeStandard = new System.Windows.Forms.Button();
            this.btnModeAutomatic = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnOpen = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.ssPay.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnRead
            // 
            this.btnRead.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnRead.Location = new System.Drawing.Point(133, 347);
            this.btnRead.Name = "btnRead";
            this.btnRead.Size = new System.Drawing.Size(132, 29);
            this.btnRead.TabIndex = 20;
            this.btnRead.Text = "Read AntiPin";
            this.btnRead.Click += new System.EventHandler(this.btnRead_Click);
            // 
            // btnOpenClose
            // 
            this.btnOpenClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnOpenClose.Location = new System.Drawing.Point(1, 347);
            this.btnOpenClose.Name = "btnOpenClose";
            this.btnOpenClose.Size = new System.Drawing.Size(132, 29);
            this.btnOpenClose.TabIndex = 19;
            this.btnOpenClose.Text = "Open AntiPin";
            this.btnOpenClose.Click += new System.EventHandler(this.btnOpenClose_Click);
            // 
            // btnQuit
            // 
            this.btnQuit.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnQuit.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnQuit.Location = new System.Drawing.Point(397, 347);
            this.btnQuit.Name = "btnQuit";
            this.btnQuit.Size = new System.Drawing.Size(132, 29);
            this.btnQuit.TabIndex = 17;
            this.btnQuit.Text = "Hide";
            this.btnQuit.Click += new System.EventHandler(this.btnQuit_Click);
            // 
            // ssPay
            // 
            this.ssPay.AutoSize = false;
            this.ssPay.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.sbPollAct,
            this.sbStatus,
            this.sbLastError,
            this.sbLabel01,
            this.sbLastPoll});
            this.ssPay.Location = new System.Drawing.Point(0, 377);
            this.ssPay.Name = "ssPay";
            this.ssPay.Size = new System.Drawing.Size(529, 30);
            this.ssPay.SizingGrip = false;
            this.ssPay.TabIndex = 18;
            // 
            // sbPollAct
            // 
            this.sbPollAct.AutoSize = false;
            this.sbPollAct.BorderSides = ((System.Windows.Forms.ToolStripStatusLabelBorderSides)((((System.Windows.Forms.ToolStripStatusLabelBorderSides.Left | System.Windows.Forms.ToolStripStatusLabelBorderSides.Top) 
            | System.Windows.Forms.ToolStripStatusLabelBorderSides.Right) 
            | System.Windows.Forms.ToolStripStatusLabelBorderSides.Bottom)));
            this.sbPollAct.BorderStyle = System.Windows.Forms.Border3DStyle.Bump;
            this.sbPollAct.Margin = new System.Windows.Forms.Padding(2, 4, 2, 3);
            this.sbPollAct.Name = "sbPollAct";
            this.sbPollAct.Size = new System.Drawing.Size(25, 23);
            // 
            // sbStatus
            // 
            this.sbStatus.AutoSize = false;
            this.sbStatus.BorderSides = ((System.Windows.Forms.ToolStripStatusLabelBorderSides)((((System.Windows.Forms.ToolStripStatusLabelBorderSides.Left | System.Windows.Forms.ToolStripStatusLabelBorderSides.Top) 
            | System.Windows.Forms.ToolStripStatusLabelBorderSides.Right) 
            | System.Windows.Forms.ToolStripStatusLabelBorderSides.Bottom)));
            this.sbStatus.BorderStyle = System.Windows.Forms.Border3DStyle.Etched;
            this.sbStatus.Name = "sbStatus";
            this.sbStatus.Size = new System.Drawing.Size(70, 25);
            // 
            // sbLastError
            // 
            this.sbLastError.AutoSize = false;
            this.sbLastError.BorderSides = ((System.Windows.Forms.ToolStripStatusLabelBorderSides)((((System.Windows.Forms.ToolStripStatusLabelBorderSides.Left | System.Windows.Forms.ToolStripStatusLabelBorderSides.Top) 
            | System.Windows.Forms.ToolStripStatusLabelBorderSides.Right) 
            | System.Windows.Forms.ToolStripStatusLabelBorderSides.Bottom)));
            this.sbLastError.BorderStyle = System.Windows.Forms.Border3DStyle.Etched;
            this.sbLastError.Name = "sbLastError";
            this.sbLastError.Size = new System.Drawing.Size(160, 25);
            // 
            // sbLabel01
            // 
            this.sbLabel01.AutoSize = false;
            this.sbLabel01.Name = "sbLabel01";
            this.sbLabel01.Size = new System.Drawing.Size(75, 25);
            this.sbLabel01.Text = "Last Poll: ";
            this.sbLabel01.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.sbLabel01.Visible = false;
            // 
            // sbLastPoll
            // 
            this.sbLastPoll.AutoSize = false;
            this.sbLastPoll.BorderSides = ((System.Windows.Forms.ToolStripStatusLabelBorderSides)((((System.Windows.Forms.ToolStripStatusLabelBorderSides.Left | System.Windows.Forms.ToolStripStatusLabelBorderSides.Top) 
            | System.Windows.Forms.ToolStripStatusLabelBorderSides.Right) 
            | System.Windows.Forms.ToolStripStatusLabelBorderSides.Bottom)));
            this.sbLastPoll.BorderStyle = System.Windows.Forms.Border3DStyle.Etched;
            this.sbLastPoll.Name = "sbLastPoll";
            this.sbLastPoll.Size = new System.Drawing.Size(255, 25);
            this.sbLastPoll.Spring = true;
            this.sbLastPoll.Visible = false;
            // 
            // tbSerial
            // 
            this.tbSerial.Location = new System.Drawing.Point(367, 18);
            this.tbSerial.Name = "tbSerial";
            this.tbSerial.ReadOnly = true;
            this.tbSerial.Size = new System.Drawing.Size(129, 20);
            this.tbSerial.TabIndex = 29;
            this.tbSerial.TabStop = false;
            // 
            // label05
            // 
            this.label05.Location = new System.Drawing.Point(262, 18);
            this.label05.Name = "label05";
            this.label05.Size = new System.Drawing.Size(100, 22);
            this.label05.TabIndex = 28;
            this.label05.Text = "Serial No.";
            // 
            // tbProductCode
            // 
            this.tbProductCode.Location = new System.Drawing.Point(367, 46);
            this.tbProductCode.Name = "tbProductCode";
            this.tbProductCode.ReadOnly = true;
            this.tbProductCode.Size = new System.Drawing.Size(129, 20);
            this.tbProductCode.TabIndex = 27;
            this.tbProductCode.TabStop = false;
            // 
            // label04
            // 
            this.label04.Location = new System.Drawing.Point(262, 46);
            this.label04.Name = "label04";
            this.label04.Size = new System.Drawing.Size(100, 22);
            this.label04.TabIndex = 26;
            this.label04.Text = "Product Code";
            // 
            // tbVersion
            // 
            this.tbVersion.Location = new System.Drawing.Point(116, 46);
            this.tbVersion.Name = "tbVersion";
            this.tbVersion.ReadOnly = true;
            this.tbVersion.Size = new System.Drawing.Size(129, 20);
            this.tbVersion.TabIndex = 25;
            this.tbVersion.TabStop = false;
            // 
            // label03
            // 
            this.label03.Location = new System.Drawing.Point(23, 46);
            this.label03.Name = "label03";
            this.label03.Size = new System.Drawing.Size(100, 22);
            this.label03.TabIndex = 24;
            this.label03.Text = "Version";
            // 
            // tbManufacturer
            // 
            this.tbManufacturer.Location = new System.Drawing.Point(116, 18);
            this.tbManufacturer.Name = "tbManufacturer";
            this.tbManufacturer.ReadOnly = true;
            this.tbManufacturer.Size = new System.Drawing.Size(129, 20);
            this.tbManufacturer.TabIndex = 23;
            this.tbManufacturer.TabStop = false;
            // 
            // label01
            // 
            this.label01.Location = new System.Drawing.Point(23, 18);
            this.label01.Name = "label01";
            this.label01.Size = new System.Drawing.Size(100, 22);
            this.label01.TabIndex = 22;
            this.label01.Text = "Manufacturer";
            // 
            // tmrPoll
            // 
            this.tmrPoll.Interval = 200;
            this.tmrPoll.Tick += new System.EventHandler(this.tmrPoll_Tick);
            // 
            // btnPoll
            // 
            this.btnPoll.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnPoll.Location = new System.Drawing.Point(265, 347);
            this.btnPoll.Name = "btnPoll";
            this.btnPoll.Size = new System.Drawing.Size(132, 29);
            this.btnPoll.TabIndex = 21;
            this.btnPoll.Text = "Start Polling";
            this.btnPoll.Click += new System.EventHandler(this.btnPoll_Click);
            // 
            // tbStatus
            // 
            this.tbStatus.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.tbStatus.Location = new System.Drawing.Point(116, 261);
            this.tbStatus.Name = "tbStatus";
            this.tbStatus.ReadOnly = true;
            this.tbStatus.Size = new System.Drawing.Size(246, 20);
            this.tbStatus.TabIndex = 31;
            this.tbStatus.TabStop = false;
            // 
            // label1
            // 
            this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.label1.Location = new System.Drawing.Point(23, 261);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(87, 22);
            this.label1.TabIndex = 30;
            this.label1.Text = "Status Flags";
            // 
            // tbError
            // 
            this.tbError.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.tbError.Location = new System.Drawing.Point(116, 289);
            this.tbError.Name = "tbError";
            this.tbError.ReadOnly = true;
            this.tbError.Size = new System.Drawing.Size(246, 20);
            this.tbError.TabIndex = 33;
            this.tbError.TabStop = false;
            // 
            // label2
            // 
            this.label2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.label2.Location = new System.Drawing.Point(23, 292);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(87, 22);
            this.label2.TabIndex = 32;
            this.label2.Text = "Error Code";
            // 
            // label6
            // 
            this.label6.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(23, 230);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(38, 13);
            this.label6.TabIndex = 224;
            this.label6.Text = "Polling";
            // 
            // groupBox2
            // 
            this.groupBox2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.groupBox2.Location = new System.Drawing.Point(12, 238);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(505, 2);
            this.groupBox2.TabIndex = 223;
            this.groupBox2.TabStop = false;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(23, 86);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(34, 13);
            this.label3.TabIndex = 226;
            this.label3.Text = "Mode";
            // 
            // groupBox1
            // 
            this.groupBox1.Location = new System.Drawing.Point(12, 94);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(505, 2);
            this.groupBox1.TabIndex = 225;
            this.groupBox1.TabStop = false;
            // 
            // btnModeStandard
            // 
            this.btnModeStandard.Location = new System.Drawing.Point(116, 113);
            this.btnModeStandard.Name = "btnModeStandard";
            this.btnModeStandard.Size = new System.Drawing.Size(132, 29);
            this.btnModeStandard.TabIndex = 227;
            this.btnModeStandard.Text = "Standard";
            this.btnModeStandard.Click += new System.EventHandler(this.btnModeStandard_Click);
            // 
            // btnModeAutomatic
            // 
            this.btnModeAutomatic.Location = new System.Drawing.Point(254, 113);
            this.btnModeAutomatic.Name = "btnModeAutomatic";
            this.btnModeAutomatic.Size = new System.Drawing.Size(132, 29);
            this.btnModeAutomatic.TabIndex = 228;
            this.btnModeAutomatic.Text = "Automatic";
            this.btnModeAutomatic.Click += new System.EventHandler(this.btnModeAutomatic_Click);
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(254, 180);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(132, 29);
            this.btnClose.TabIndex = 232;
            this.btnClose.Text = "Close";
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnOpen
            // 
            this.btnOpen.Location = new System.Drawing.Point(116, 180);
            this.btnOpen.Name = "btnOpen";
            this.btnOpen.Size = new System.Drawing.Size(132, 29);
            this.btnOpen.TabIndex = 231;
            this.btnOpen.Text = "Open";
            this.btnOpen.Click += new System.EventHandler(this.btnOpen_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(23, 153);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(41, 13);
            this.label4.TabIndex = 230;
            this.label4.Text = "Shutter";
            // 
            // groupBox3
            // 
            this.groupBox3.Location = new System.Drawing.Point(12, 161);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(505, 2);
            this.groupBox3.TabIndex = 229;
            this.groupBox3.TabStop = false;
            // 
            // AntiPinForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(529, 407);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnOpen);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.btnModeAutomatic);
            this.Controls.Add(this.btnModeStandard);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.tbError);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.tbStatus);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.tbSerial);
            this.Controls.Add(this.label05);
            this.Controls.Add(this.tbProductCode);
            this.Controls.Add(this.label04);
            this.Controls.Add(this.tbVersion);
            this.Controls.Add(this.label03);
            this.Controls.Add(this.tbManufacturer);
            this.Controls.Add(this.label01);
            this.Controls.Add(this.btnPoll);
            this.Controls.Add(this.btnRead);
            this.Controls.Add(this.btnOpenClose);
            this.Controls.Add(this.btnQuit);
            this.Controls.Add(this.ssPay);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "AntiPinForm";
            this.Text = "Coin AntiPin";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.AntiPinForm_FormClosing);
            this.Load += new System.EventHandler(this.AntiPinForm_Load);
            this.ssPay.ResumeLayout(false);
            this.ssPay.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnRead;
        private System.Windows.Forms.Button btnOpenClose;
        private System.Windows.Forms.Button btnQuit;
        private System.Windows.Forms.StatusStrip ssPay;
        private System.Windows.Forms.ToolStripStatusLabel sbPollAct;
        private System.Windows.Forms.ToolStripStatusLabel sbStatus;
        private System.Windows.Forms.ToolStripStatusLabel sbLastError;
        private System.Windows.Forms.ToolStripStatusLabel sbLabel01;
        private System.Windows.Forms.ToolStripStatusLabel sbLastPoll;
        private System.Windows.Forms.TextBox tbSerial;
        private System.Windows.Forms.Label label05;
        private System.Windows.Forms.TextBox tbProductCode;
        private System.Windows.Forms.Label label04;
        private System.Windows.Forms.TextBox tbVersion;
        private System.Windows.Forms.Label label03;
        private System.Windows.Forms.TextBox tbManufacturer;
        private System.Windows.Forms.Label label01;
        private System.Windows.Forms.Timer tmrPoll;
        private System.Windows.Forms.Button btnPoll;
        private System.Windows.Forms.TextBox tbStatus;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox tbError;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btnModeStandard;
        private System.Windows.Forms.Button btnModeAutomatic;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnOpen;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.GroupBox groupBox3;
    }
}
