
namespace CcTalkDevices
{
    partial class CoinAcceleratorForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CoinAcceleratorForm));
            this.tbSerial = new System.Windows.Forms.TextBox();
            this.label05 = new System.Windows.Forms.Label();
            this.tbProductCode = new System.Windows.Forms.TextBox();
            this.label04 = new System.Windows.Forms.Label();
            this.tbVersion = new System.Windows.Forms.TextBox();
            this.label03 = new System.Windows.Forms.Label();
            this.tbManufacturer = new System.Windows.Forms.TextBox();
            this.label01 = new System.Windows.Forms.Label();
            this.ssSel = new System.Windows.Forms.StatusStrip();
            this.sbPollAct = new System.Windows.Forms.ToolStripStatusLabel();
            this.sbStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.sbLastError = new System.Windows.Forms.ToolStripStatusLabel();
            this.sbLabel01 = new System.Windows.Forms.ToolStripStatusLabel();
            this.sbLastPoll = new System.Windows.Forms.ToolStripStatusLabel();
            this.btnPoll = new System.Windows.Forms.Button();
            this.btnRead = new System.Windows.Forms.Button();
            this.btnOpenClose = new System.Windows.Forms.Button();
            this.btnQuit = new System.Windows.Forms.Button();
            this.tmrPoll = new System.Windows.Forms.Timer(this.components);
            this.btnEnableAccel = new System.Windows.Forms.Button();
            this.btnDisableAccel = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.tbFlapStatus = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.tbCommonStatus = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.tbFlags = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.btnSetMode = new System.Windows.Forms.Button();
            this.nudAccelMode = new System.Windows.Forms.NumericUpDown();
            this.btnEjectCoinPermanent = new System.Windows.Forms.Button();
            this.btnCloseFlap = new System.Windows.Forms.Button();
            this.btnOpenFlap = new System.Windows.Forms.Button();
            this.tbSetModeResult = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.btnEjectCoinOnce = new System.Windows.Forms.Button();
            this.btnCycleFlap = new System.Windows.Forms.Button();
            this.label6 = new System.Windows.Forms.Label();
            this.chkSetModePermanent = new System.Windows.Forms.CheckBox();
            this.ssSel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudAccelMode)).BeginInit();
            this.SuspendLayout();
            // 
            // tbSerial
            // 
            this.tbSerial.Location = new System.Drawing.Point(368, 24);
            this.tbSerial.Name = "tbSerial";
            this.tbSerial.ReadOnly = true;
            this.tbSerial.Size = new System.Drawing.Size(132, 20);
            this.tbSerial.TabIndex = 32;
            this.tbSerial.TabStop = false;
            // 
            // label05
            // 
            this.label05.Location = new System.Drawing.Point(278, 27);
            this.label05.Name = "label05";
            this.label05.Size = new System.Drawing.Size(84, 22);
            this.label05.TabIndex = 31;
            this.label05.Text = "Serial No.";
            // 
            // tbProductCode
            // 
            this.tbProductCode.Location = new System.Drawing.Point(368, 52);
            this.tbProductCode.Name = "tbProductCode";
            this.tbProductCode.ReadOnly = true;
            this.tbProductCode.Size = new System.Drawing.Size(132, 20);
            this.tbProductCode.TabIndex = 30;
            this.tbProductCode.TabStop = false;
            // 
            // label04
            // 
            this.label04.Location = new System.Drawing.Point(278, 55);
            this.label04.Name = "label04";
            this.label04.Size = new System.Drawing.Size(84, 22);
            this.label04.TabIndex = 29;
            this.label04.Text = "Product Code";
            // 
            // tbVersion
            // 
            this.tbVersion.Location = new System.Drawing.Point(117, 52);
            this.tbVersion.Name = "tbVersion";
            this.tbVersion.ReadOnly = true;
            this.tbVersion.Size = new System.Drawing.Size(132, 20);
            this.tbVersion.TabIndex = 28;
            this.tbVersion.TabStop = false;
            // 
            // label03
            // 
            this.label03.Location = new System.Drawing.Point(27, 55);
            this.label03.Name = "label03";
            this.label03.Size = new System.Drawing.Size(84, 22);
            this.label03.TabIndex = 27;
            this.label03.Text = "Version";
            // 
            // tbManufacturer
            // 
            this.tbManufacturer.Location = new System.Drawing.Point(117, 24);
            this.tbManufacturer.Name = "tbManufacturer";
            this.tbManufacturer.ReadOnly = true;
            this.tbManufacturer.Size = new System.Drawing.Size(132, 20);
            this.tbManufacturer.TabIndex = 26;
            this.tbManufacturer.TabStop = false;
            // 
            // label01
            // 
            this.label01.Location = new System.Drawing.Point(27, 24);
            this.label01.Name = "label01";
            this.label01.Size = new System.Drawing.Size(84, 22);
            this.label01.TabIndex = 25;
            this.label01.Text = "Manufacturer";
            // 
            // ssSel
            // 
            this.ssSel.AutoSize = false;
            this.ssSel.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.sbPollAct,
            this.sbStatus,
            this.sbLastError,
            this.sbLabel01,
            this.sbLastPoll});
            this.ssSel.Location = new System.Drawing.Point(0, 516);
            this.ssSel.Name = "ssSel";
            this.ssSel.Size = new System.Drawing.Size(528, 30);
            this.ssSel.SizingGrip = false;
            this.ssSel.TabIndex = 33;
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
            this.sbLastError.Size = new System.Drawing.Size(120, 25);
            // 
            // sbLabel01
            // 
            this.sbLabel01.AutoSize = false;
            this.sbLabel01.Name = "sbLabel01";
            this.sbLabel01.Size = new System.Drawing.Size(75, 25);
            this.sbLabel01.Text = "Last Poll: ";
            this.sbLabel01.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // sbLastPoll
            // 
            this.sbLastPoll.AutoSize = false;
            this.sbLastPoll.BorderSides = ((System.Windows.Forms.ToolStripStatusLabelBorderSides)((((System.Windows.Forms.ToolStripStatusLabelBorderSides.Left | System.Windows.Forms.ToolStripStatusLabelBorderSides.Top) 
            | System.Windows.Forms.ToolStripStatusLabelBorderSides.Right) 
            | System.Windows.Forms.ToolStripStatusLabelBorderSides.Bottom)));
            this.sbLastPoll.BorderStyle = System.Windows.Forms.Border3DStyle.Etched;
            this.sbLastPoll.Name = "sbLastPoll";
            this.sbLastPoll.Size = new System.Drawing.Size(200, 25);
            // 
            // btnPoll
            // 
            this.btnPoll.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnPoll.Location = new System.Drawing.Point(264, 484);
            this.btnPoll.Name = "btnPoll";
            this.btnPoll.Size = new System.Drawing.Size(132, 29);
            this.btnPoll.TabIndex = 37;
            this.btnPoll.Text = "Start Polling";
            this.btnPoll.Click += new System.EventHandler(this.btnPoll_Click);
            // 
            // btnRead
            // 
            this.btnRead.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnRead.Location = new System.Drawing.Point(132, 484);
            this.btnRead.Name = "btnRead";
            this.btnRead.Size = new System.Drawing.Size(132, 29);
            this.btnRead.TabIndex = 36;
            this.btnRead.Text = "Read Accelerator";
            this.btnRead.Click += new System.EventHandler(this.btnRead_Click);
            // 
            // btnOpenClose
            // 
            this.btnOpenClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnOpenClose.Location = new System.Drawing.Point(0, 484);
            this.btnOpenClose.Name = "btnOpenClose";
            this.btnOpenClose.Size = new System.Drawing.Size(132, 29);
            this.btnOpenClose.TabIndex = 35;
            this.btnOpenClose.Text = "Open Accelerator";
            this.btnOpenClose.Click += new System.EventHandler(this.btnOpenClose_Click);
            // 
            // btnQuit
            // 
            this.btnQuit.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnQuit.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnQuit.Location = new System.Drawing.Point(396, 484);
            this.btnQuit.Name = "btnQuit";
            this.btnQuit.Size = new System.Drawing.Size(132, 29);
            this.btnQuit.TabIndex = 34;
            this.btnQuit.Text = "Hide";
            this.btnQuit.Click += new System.EventHandler(this.btnQuit_Click);
            // 
            // tmrPoll
            // 
            this.tmrPoll.Interval = 200;
            this.tmrPoll.Tick += new System.EventHandler(this.tmrPoll_Tick);
            // 
            // btnEnableAccel
            // 
            this.btnEnableAccel.Location = new System.Drawing.Point(31, 206);
            this.btnEnableAccel.Name = "btnEnableAccel";
            this.btnEnableAccel.Size = new System.Drawing.Size(132, 29);
            this.btnEnableAccel.TabIndex = 207;
            this.btnEnableAccel.Text = "Enable";
            this.btnEnableAccel.Click += new System.EventHandler(this.btnEnableAccel_Click);
            // 
            // btnDisableAccel
            // 
            this.btnDisableAccel.Location = new System.Drawing.Point(170, 206);
            this.btnDisableAccel.Name = "btnDisableAccel";
            this.btnDisableAccel.Size = new System.Drawing.Size(132, 29);
            this.btnDisableAccel.TabIndex = 208;
            this.btnDisableAccel.Text = "Disable";
            this.btnDisableAccel.Click += new System.EventHandler(this.btnDisableAccel_Click);
            // 
            // label5
            // 
            this.label5.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(27, 353);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(69, 13);
            this.label5.TabIndex = 238;
            this.label5.Text = "Polled Status";
            // 
            // groupBox1
            // 
            this.groupBox1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.groupBox1.Location = new System.Drawing.Point(12, 360);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(505, 2);
            this.groupBox1.TabIndex = 237;
            this.groupBox1.TabStop = false;
            // 
            // tbFlapStatus
            // 
            this.tbFlapStatus.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.tbFlapStatus.Location = new System.Drawing.Point(169, 411);
            this.tbFlapStatus.Name = "tbFlapStatus";
            this.tbFlapStatus.ReadOnly = true;
            this.tbFlapStatus.Size = new System.Drawing.Size(148, 20);
            this.tbFlapStatus.TabIndex = 236;
            this.tbFlapStatus.TabStop = false;
            // 
            // label4
            // 
            this.label4.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.label4.Location = new System.Drawing.Point(26, 414);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(136, 28);
            this.label4.TabIndex = 235;
            this.label4.Text = "Flap Status";
            // 
            // tbCommonStatus
            // 
            this.tbCommonStatus.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.tbCommonStatus.Location = new System.Drawing.Point(169, 383);
            this.tbCommonStatus.Name = "tbCommonStatus";
            this.tbCommonStatus.ReadOnly = true;
            this.tbCommonStatus.Size = new System.Drawing.Size(148, 20);
            this.tbCommonStatus.TabIndex = 234;
            this.tbCommonStatus.TabStop = false;
            // 
            // label3
            // 
            this.label3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.label3.Location = new System.Drawing.Point(27, 386);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(136, 28);
            this.label3.TabIndex = 233;
            this.label3.Text = "Common Status";
            // 
            // tbFlags
            // 
            this.tbFlags.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.tbFlags.Location = new System.Drawing.Point(169, 437);
            this.tbFlags.Name = "tbFlags";
            this.tbFlags.ReadOnly = true;
            this.tbFlags.Size = new System.Drawing.Size(331, 20);
            this.tbFlags.TabIndex = 230;
            this.tbFlags.TabStop = false;
            // 
            // label1
            // 
            this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.label1.Location = new System.Drawing.Point(27, 440);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(136, 28);
            this.label1.TabIndex = 229;
            this.label1.Text = "Flags";
            // 
            // btnSetMode
            // 
            this.btnSetMode.Location = new System.Drawing.Point(31, 104);
            this.btnSetMode.Name = "btnSetMode";
            this.btnSetMode.Size = new System.Drawing.Size(132, 29);
            this.btnSetMode.TabIndex = 239;
            this.btnSetMode.Text = "Set Mode";
            this.btnSetMode.Click += new System.EventHandler(this.btnSetMode_Click);
            // 
            // nudAccelMode
            // 
            this.nudAccelMode.Location = new System.Drawing.Point(232, 108);
            this.nudAccelMode.Maximum = new decimal(new int[] {
            6,
            0,
            0,
            0});
            this.nudAccelMode.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudAccelMode.Name = "nudAccelMode";
            this.nudAccelMode.Size = new System.Drawing.Size(47, 20);
            this.nudAccelMode.TabIndex = 240;
            this.nudAccelMode.Value = new decimal(new int[] {
            2,
            0,
            0,
            0});
            // 
            // btnEjectCoinPermanent
            // 
            this.btnEjectCoinPermanent.Location = new System.Drawing.Point(31, 253);
            this.btnEjectCoinPermanent.Name = "btnEjectCoinPermanent";
            this.btnEjectCoinPermanent.Size = new System.Drawing.Size(132, 29);
            this.btnEjectCoinPermanent.TabIndex = 241;
            this.btnEjectCoinPermanent.Text = "Eject Coin Permanent";
            this.btnEjectCoinPermanent.Click += new System.EventHandler(this.btnEjectCoin_Click);
            // 
            // btnCloseFlap
            // 
            this.btnCloseFlap.Location = new System.Drawing.Point(171, 300);
            this.btnCloseFlap.Name = "btnCloseFlap";
            this.btnCloseFlap.Size = new System.Drawing.Size(132, 29);
            this.btnCloseFlap.TabIndex = 243;
            this.btnCloseFlap.Text = "Close Flap";
            this.btnCloseFlap.Click += new System.EventHandler(this.btnCloseFlap_Click);
            // 
            // btnOpenFlap
            // 
            this.btnOpenFlap.Location = new System.Drawing.Point(32, 300);
            this.btnOpenFlap.Name = "btnOpenFlap";
            this.btnOpenFlap.Size = new System.Drawing.Size(132, 29);
            this.btnOpenFlap.TabIndex = 242;
            this.btnOpenFlap.Text = "OpenF lap";
            this.btnOpenFlap.Click += new System.EventHandler(this.btnOpenFlap_Click);
            // 
            // tbSetModeResult
            // 
            this.tbSetModeResult.Location = new System.Drawing.Point(117, 148);
            this.tbSetModeResult.Name = "tbSetModeResult";
            this.tbSetModeResult.ReadOnly = true;
            this.tbSetModeResult.Size = new System.Drawing.Size(132, 20);
            this.tbSetModeResult.TabIndex = 245;
            this.tbSetModeResult.TabStop = false;
            // 
            // label2
            // 
            this.label2.Location = new System.Drawing.Point(27, 151);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(84, 22);
            this.label2.TabIndex = 244;
            this.label2.Text = "Result";
            // 
            // btnEjectCoinOnce
            // 
            this.btnEjectCoinOnce.Location = new System.Drawing.Point(171, 253);
            this.btnEjectCoinOnce.Name = "btnEjectCoinOnce";
            this.btnEjectCoinOnce.Size = new System.Drawing.Size(132, 29);
            this.btnEjectCoinOnce.TabIndex = 246;
            this.btnEjectCoinOnce.Text = "Eject Coin Once";
            this.btnEjectCoinOnce.Click += new System.EventHandler(this.btnEjectCoinOnce_Click);
            // 
            // btnCycleFlap
            // 
            this.btnCycleFlap.Location = new System.Drawing.Point(309, 300);
            this.btnCycleFlap.Name = "btnCycleFlap";
            this.btnCycleFlap.Size = new System.Drawing.Size(132, 29);
            this.btnCycleFlap.TabIndex = 247;
            this.btnCycleFlap.Text = "Cycle Flap";
            this.btnCycleFlap.Click += new System.EventHandler(this.btnCycleFlap_Click);
            // 
            // label6
            // 
            this.label6.Location = new System.Drawing.Point(180, 110);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(46, 22);
            this.label6.TabIndex = 248;
            this.label6.Text = "Mode:";
            // 
            // chkSetModePermanent
            // 
            this.chkSetModePermanent.AutoSize = true;
            this.chkSetModePermanent.Location = new System.Drawing.Point(309, 109);
            this.chkSetModePermanent.Name = "chkSetModePermanent";
            this.chkSetModePermanent.Size = new System.Drawing.Size(122, 17);
            this.chkSetModePermanent.TabIndex = 249;
            this.chkSetModePermanent.Text = "Setting is permanent";
            this.chkSetModePermanent.UseVisualStyleBackColor = true;
            // 
            // CoinAcceleratorForm
            // 
            this.ClientSize = new System.Drawing.Size(528, 546);
            this.Controls.Add(this.chkSetModePermanent);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.btnCycleFlap);
            this.Controls.Add(this.btnEjectCoinOnce);
            this.Controls.Add(this.tbSetModeResult);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.btnCloseFlap);
            this.Controls.Add(this.btnOpenFlap);
            this.Controls.Add(this.btnEjectCoinPermanent);
            this.Controls.Add(this.nudAccelMode);
            this.Controls.Add(this.btnSetMode);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.tbFlapStatus);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.tbCommonStatus);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.tbFlags);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnDisableAccel);
            this.Controls.Add(this.btnEnableAccel);
            this.Controls.Add(this.btnPoll);
            this.Controls.Add(this.btnRead);
            this.Controls.Add(this.btnOpenClose);
            this.Controls.Add(this.btnQuit);
            this.Controls.Add(this.ssSel);
            this.Controls.Add(this.tbSerial);
            this.Controls.Add(this.label05);
            this.Controls.Add(this.tbProductCode);
            this.Controls.Add(this.label04);
            this.Controls.Add(this.tbVersion);
            this.Controls.Add(this.label03);
            this.Controls.Add(this.tbManufacturer);
            this.Controls.Add(this.label01);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "CoinAcceleratorForm";
            this.Text = "Coin Accelerator";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.AcceleratorForm_FormClosing);
            this.Load += new System.EventHandler(this.AcceleratorForm_Load);
            this.VisibleChanged += new System.EventHandler(this.AcceleratorForm_VisibleChanged);
            this.ssSel.ResumeLayout(false);
            this.ssSel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudAccelMode)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox tbSerial;
        private System.Windows.Forms.Label label05;
        private System.Windows.Forms.TextBox tbProductCode;
        private System.Windows.Forms.Label label04;
        private System.Windows.Forms.TextBox tbVersion;
        private System.Windows.Forms.Label label03;
        private System.Windows.Forms.TextBox tbManufacturer;
        private System.Windows.Forms.Label label01;
        private System.Windows.Forms.StatusStrip ssSel;
        private System.Windows.Forms.ToolStripStatusLabel sbPollAct;
        private System.Windows.Forms.ToolStripStatusLabel sbStatus;
        private System.Windows.Forms.ToolStripStatusLabel sbLastError;
        private System.Windows.Forms.ToolStripStatusLabel sbLabel01;
        private System.Windows.Forms.ToolStripStatusLabel sbLastPoll;
        private System.Windows.Forms.Button btnPoll;
        private System.Windows.Forms.Button btnRead;
        private System.Windows.Forms.Button btnOpenClose;
        private System.Windows.Forms.Button btnQuit;
        private System.Windows.Forms.Timer tmrPoll;
        private System.Windows.Forms.Button btnEnableAccel;
        private System.Windows.Forms.Button btnDisableAccel;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox tbFlapStatus;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox tbCommonStatus;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox tbFlags;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnSetMode;
        private System.Windows.Forms.NumericUpDown nudAccelMode;
        private System.Windows.Forms.Button btnEjectCoinPermanent;
        private System.Windows.Forms.Button btnCloseFlap;
        private System.Windows.Forms.Button btnOpenFlap;
        private System.Windows.Forms.TextBox tbSetModeResult;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnEjectCoinOnce;
        private System.Windows.Forms.Button btnCycleFlap;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.CheckBox chkSetModePermanent;
    }
}
