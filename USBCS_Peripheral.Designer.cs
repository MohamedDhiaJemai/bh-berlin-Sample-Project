namespace CcTalkDevices
{
    partial class PeripheralForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PeripheralForm));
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
            this.label202 = new System.Windows.Forms.Label();
            this.nudPollingRate = new System.Windows.Forms.NumericUpDown();
            this.label201 = new System.Windows.Forms.Label();
            this.btnPoll = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.tbEscrowSwitch = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.tbEscrowFlaps = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.tbAntiPinStatus = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.tbAntiPinSetup = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.btnMotorReject = new System.Windows.Forms.Button();
            this.btnCollectCoins = new System.Windows.Forms.Button();
            this.btnReturnCoins = new System.Windows.Forms.Button();
            this.nudDuration = new System.Windows.Forms.NumericUpDown();
            this.label7 = new System.Windows.Forms.Label();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.cbxAntiPinSetting = new System.Windows.Forms.ComboBox();
            this.label11 = new System.Windows.Forms.Label();
            this.tbMotorRejectSwitch = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.tclVariants = new System.Windows.Forms.TabControl();
            this.tpgCommon = new System.Windows.Forms.TabPage();
            this.tpgExtended1 = new System.Windows.Forms.TabPage();
            this.btnSetSyncFlash = new System.Windows.Forms.Button();
            this.label50 = new System.Windows.Forms.Label();
            this.nudFlashPeriod = new System.Windows.Forms.NumericUpDown();
            this.label49 = new System.Windows.Forms.Label();
            this.chkSetSyncFlash7 = new System.Windows.Forms.CheckBox();
            this.chkSetSyncFlash6 = new System.Windows.Forms.CheckBox();
            this.chkSetSyncFlash5 = new System.Windows.Forms.CheckBox();
            this.chkSetSyncFlash4 = new System.Windows.Forms.CheckBox();
            this.chkSetSyncFlash3 = new System.Windows.Forms.CheckBox();
            this.chkSetSyncFlash2 = new System.Windows.Forms.CheckBox();
            this.chkSetSyncFlash1 = new System.Windows.Forms.CheckBox();
            this.chkSetSyncFlash0 = new System.Windows.Forms.CheckBox();
            this.label48 = new System.Windows.Forms.Label();
            this.cbxRelayState = new System.Windows.Forms.ComboBox();
            this.cbxLedState7 = new System.Windows.Forms.ComboBox();
            this.label39 = new System.Windows.Forms.Label();
            this.nudFlashOn7 = new System.Windows.Forms.NumericUpDown();
            this.label40 = new System.Windows.Forms.Label();
            this.cbxLedState6 = new System.Windows.Forms.ComboBox();
            this.label41 = new System.Windows.Forms.Label();
            this.nudFlashOn6 = new System.Windows.Forms.NumericUpDown();
            this.label42 = new System.Windows.Forms.Label();
            this.cbxLedState5 = new System.Windows.Forms.ComboBox();
            this.label43 = new System.Windows.Forms.Label();
            this.nudFlashOn5 = new System.Windows.Forms.NumericUpDown();
            this.label44 = new System.Windows.Forms.Label();
            this.cbxLedState4 = new System.Windows.Forms.ComboBox();
            this.label45 = new System.Windows.Forms.Label();
            this.nudFlashOn4 = new System.Windows.Forms.NumericUpDown();
            this.label46 = new System.Windows.Forms.Label();
            this.cbxLedState3 = new System.Windows.Forms.ComboBox();
            this.label37 = new System.Windows.Forms.Label();
            this.nudFlashOn3 = new System.Windows.Forms.NumericUpDown();
            this.label38 = new System.Windows.Forms.Label();
            this.cbxLedState2 = new System.Windows.Forms.ComboBox();
            this.label34 = new System.Windows.Forms.Label();
            this.nudFlashOn2 = new System.Windows.Forms.NumericUpDown();
            this.label35 = new System.Windows.Forms.Label();
            this.cbxLedState1 = new System.Windows.Forms.ComboBox();
            this.label32 = new System.Windows.Forms.Label();
            this.nudFlashOn1 = new System.Windows.Forms.NumericUpDown();
            this.label33 = new System.Windows.Forms.Label();
            this.cbxLedState0 = new System.Windows.Forms.ComboBox();
            this.label31 = new System.Windows.Forms.Label();
            this.label30 = new System.Windows.Forms.Label();
            this.label29 = new System.Windows.Forms.Label();
            this.nudFlashOn0 = new System.Windows.Forms.NumericUpDown();
            this.label28 = new System.Windows.Forms.Label();
            this.label24 = new System.Windows.Forms.Label();
            this.tbxSwitch7 = new System.Windows.Forms.TextBox();
            this.label25 = new System.Windows.Forms.Label();
            this.tbxSwitch6 = new System.Windows.Forms.TextBox();
            this.label26 = new System.Windows.Forms.Label();
            this.tbxSwitch5 = new System.Windows.Forms.TextBox();
            this.label27 = new System.Windows.Forms.Label();
            this.tbxSwitch4 = new System.Windows.Forms.TextBox();
            this.label23 = new System.Windows.Forms.Label();
            this.tbxSwitch3 = new System.Windows.Forms.TextBox();
            this.label22 = new System.Windows.Forms.Label();
            this.tbxSwitch2 = new System.Windows.Forms.TextBox();
            this.label21 = new System.Windows.Forms.Label();
            this.tbxSwitch1 = new System.Windows.Forms.TextBox();
            this.label20 = new System.Windows.Forms.Label();
            this.tbxSwitch0 = new System.Windows.Forms.TextBox();
            this.label36 = new System.Windows.Forms.Label();
            this.groupBox7 = new System.Windows.Forms.GroupBox();
            this.label19 = new System.Windows.Forms.Label();
            this.groupBox6 = new System.Windows.Forms.GroupBox();
            this.tpgExtended2 = new System.Windows.Forms.TabPage();
            this.btnClearlightBarriers = new System.Windows.Forms.Button();
            this.nudLbDebounce7 = new System.Windows.Forms.NumericUpDown();
            this.nudLbDebounce6 = new System.Windows.Forms.NumericUpDown();
            this.nudLbDebounce5 = new System.Windows.Forms.NumericUpDown();
            this.nudLbDebounce4 = new System.Windows.Forms.NumericUpDown();
            this.nudLbDebounce3 = new System.Windows.Forms.NumericUpDown();
            this.nudLbDebounce2 = new System.Windows.Forms.NumericUpDown();
            this.nudLbDebounce1 = new System.Windows.Forms.NumericUpDown();
            this.nudLbDebounce0 = new System.Windows.Forms.NumericUpDown();
            this.btnSetupIos = new System.Windows.Forms.Button();
            this.tbxLbCovered7 = new System.Windows.Forms.TextBox();
            this.tbxLbCovered6 = new System.Windows.Forms.TextBox();
            this.tbxLbCovered5 = new System.Windows.Forms.TextBox();
            this.tbxLbCovered4 = new System.Windows.Forms.TextBox();
            this.label64 = new System.Windows.Forms.Label();
            this.tbxLbCovered3 = new System.Windows.Forms.TextBox();
            this.tbxLbCovered2 = new System.Windows.Forms.TextBox();
            this.tbxLbCovered1 = new System.Windows.Forms.TextBox();
            this.tbxLbCovered0 = new System.Windows.Forms.TextBox();
            this.label63 = new System.Windows.Forms.Label();
            this.label62 = new System.Windows.Forms.Label();
            this.groupBox8 = new System.Windows.Forms.GroupBox();
            this.tbxGetIo7 = new System.Windows.Forms.TextBox();
            this.tbxGetIo6 = new System.Windows.Forms.TextBox();
            this.tbxGetIo5 = new System.Windows.Forms.TextBox();
            this.tbxGetIo4 = new System.Windows.Forms.TextBox();
            this.label61 = new System.Windows.Forms.Label();
            this.tbxGetIo3 = new System.Windows.Forms.TextBox();
            this.tbxGetIo2 = new System.Windows.Forms.TextBox();
            this.tbxGetIo1 = new System.Windows.Forms.TextBox();
            this.tbxGetIo0 = new System.Windows.Forms.TextBox();
            this.label51 = new System.Windows.Forms.Label();
            this.chkSetIo7 = new System.Windows.Forms.CheckBox();
            this.chkSetIo6 = new System.Windows.Forms.CheckBox();
            this.chkSetIo5 = new System.Windows.Forms.CheckBox();
            this.chkSetIo4 = new System.Windows.Forms.CheckBox();
            this.chkSetIo3 = new System.Windows.Forms.CheckBox();
            this.chkSetIo2 = new System.Windows.Forms.CheckBox();
            this.chkSetIo1 = new System.Windows.Forms.CheckBox();
            this.chkSetIo0 = new System.Windows.Forms.CheckBox();
            this.cbxIoMode7 = new System.Windows.Forms.ComboBox();
            this.label52 = new System.Windows.Forms.Label();
            this.cbxIoMode6 = new System.Windows.Forms.ComboBox();
            this.label53 = new System.Windows.Forms.Label();
            this.cbxIoMode5 = new System.Windows.Forms.ComboBox();
            this.label54 = new System.Windows.Forms.Label();
            this.cbxIoMode4 = new System.Windows.Forms.ComboBox();
            this.label55 = new System.Windows.Forms.Label();
            this.cbxIoMode3 = new System.Windows.Forms.ComboBox();
            this.label56 = new System.Windows.Forms.Label();
            this.cbxIoMode2 = new System.Windows.Forms.ComboBox();
            this.label57 = new System.Windows.Forms.Label();
            this.cbxIoMode1 = new System.Windows.Forms.ComboBox();
            this.label58 = new System.Windows.Forms.Label();
            this.cbxIoMode0 = new System.Windows.Forms.ComboBox();
            this.label59 = new System.Windows.Forms.Label();
            this.label60 = new System.Windows.Forms.Label();
            this.tpgDispenser = new System.Windows.Forms.TabPage();
            this.tbDispenserType = new System.Windows.Forms.TextBox();
            this.label17 = new System.Windows.Forms.Label();
            this.btnStopPayout = new System.Windows.Forms.Button();
            this.btnPayOut = new System.Windows.Forms.Button();
            this.nudNumberOfCards = new System.Windows.Forms.NumericUpDown();
            this.label13 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.tbRemainingCards = new System.Windows.Forms.TextBox();
            this.label15 = new System.Windows.Forms.Label();
            this.tbPayoutStatus = new System.Windows.Forms.TextBox();
            this.label16 = new System.Windows.Forms.Label();
            this.tbFeatures = new System.Windows.Forms.TextBox();
            this.label18 = new System.Windows.Forms.Label();
            this.tbIoPortUsage = new System.Windows.Forms.TextBox();
            this.label47 = new System.Windows.Forms.Label();
            this.ssPay.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudPollingRate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudDuration)).BeginInit();
            this.tclVariants.SuspendLayout();
            this.tpgCommon.SuspendLayout();
            this.tpgExtended1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudFlashPeriod)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudFlashOn7)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudFlashOn6)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudFlashOn5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudFlashOn4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudFlashOn3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudFlashOn2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudFlashOn1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudFlashOn0)).BeginInit();
            this.tpgExtended2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudLbDebounce7)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudLbDebounce6)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudLbDebounce5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudLbDebounce4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudLbDebounce3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudLbDebounce2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudLbDebounce1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudLbDebounce0)).BeginInit();
            this.tpgDispenser.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudNumberOfCards)).BeginInit();
            this.SuspendLayout();
            // 
            // btnRead
            // 
            this.btnRead.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnRead.Location = new System.Drawing.Point(133, 603);
            this.btnRead.Name = "btnRead";
            this.btnRead.Size = new System.Drawing.Size(132, 29);
            this.btnRead.TabIndex = 20;
            this.btnRead.Text = "Read Dongle";
            this.btnRead.Click += new System.EventHandler(this.btnRead_Click);
            // 
            // btnOpenClose
            // 
            this.btnOpenClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnOpenClose.Location = new System.Drawing.Point(1, 603);
            this.btnOpenClose.Name = "btnOpenClose";
            this.btnOpenClose.Size = new System.Drawing.Size(132, 29);
            this.btnOpenClose.TabIndex = 19;
            this.btnOpenClose.Text = "Open Dongle";
            this.btnOpenClose.Click += new System.EventHandler(this.btnOpenClose_Click);
            // 
            // btnQuit
            // 
            this.btnQuit.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnQuit.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnQuit.Location = new System.Drawing.Point(397, 603);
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
            this.ssPay.Location = new System.Drawing.Point(0, 633);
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
            this.label05.Location = new System.Drawing.Point(262, 21);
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
            this.label04.Location = new System.Drawing.Point(261, 49);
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
            this.label03.Location = new System.Drawing.Point(23, 49);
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
            this.label01.Location = new System.Drawing.Point(23, 21);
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
            // label202
            // 
            this.label202.Location = new System.Drawing.Point(242, 295);
            this.label202.Name = "label202";
            this.label202.Size = new System.Drawing.Size(31, 23);
            this.label202.TabIndex = 182;
            this.label202.Text = "ms";
            this.label202.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // nudPollingRate
            // 
            this.nudPollingRate.Increment = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this.nudPollingRate.Location = new System.Drawing.Point(173, 296);
            this.nudPollingRate.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.nudPollingRate.Minimum = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this.nudPollingRate.Name = "nudPollingRate";
            this.nudPollingRate.Size = new System.Drawing.Size(69, 20);
            this.nudPollingRate.TabIndex = 180;
            this.nudPollingRate.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.nudPollingRate.Value = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this.nudPollingRate.ValueChanged += new System.EventHandler(this.nudPollingRate_ValueChanged);
            // 
            // label201
            // 
            this.label201.Location = new System.Drawing.Point(31, 295);
            this.label201.Name = "label201";
            this.label201.Size = new System.Drawing.Size(135, 23);
            this.label201.TabIndex = 181;
            this.label201.Text = "Polling Rate:";
            this.label201.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnPoll
            // 
            this.btnPoll.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnPoll.Location = new System.Drawing.Point(265, 603);
            this.btnPoll.Name = "btnPoll";
            this.btnPoll.Size = new System.Drawing.Size(132, 29);
            this.btnPoll.TabIndex = 21;
            this.btnPoll.Text = "Start Polling";
            this.btnPoll.Click += new System.EventHandler(this.btnPoll_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(20, 264);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(69, 13);
            this.label5.TabIndex = 198;
            this.label5.Text = "Polled Status";
            // 
            // groupBox1
            // 
            this.groupBox1.Location = new System.Drawing.Point(9, 265);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(505, 8);
            this.groupBox1.TabIndex = 197;
            this.groupBox1.TabStop = false;
            // 
            // tbEscrowSwitch
            // 
            this.tbEscrowSwitch.Location = new System.Drawing.Point(432, 363);
            this.tbEscrowSwitch.Name = "tbEscrowSwitch";
            this.tbEscrowSwitch.ReadOnly = true;
            this.tbEscrowSwitch.Size = new System.Drawing.Size(61, 20);
            this.tbEscrowSwitch.TabIndex = 196;
            this.tbEscrowSwitch.TabStop = false;
            // 
            // label2
            // 
            this.label2.Location = new System.Drawing.Point(296, 366);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(136, 22);
            this.label2.TabIndex = 195;
            this.label2.Text = "Escrow Switch";
            // 
            // tbEscrowFlaps
            // 
            this.tbEscrowFlaps.Location = new System.Drawing.Point(173, 391);
            this.tbEscrowFlaps.Name = "tbEscrowFlaps";
            this.tbEscrowFlaps.ReadOnly = true;
            this.tbEscrowFlaps.Size = new System.Drawing.Size(100, 20);
            this.tbEscrowFlaps.TabIndex = 194;
            this.tbEscrowFlaps.TabStop = false;
            // 
            // label1
            // 
            this.label1.Location = new System.Drawing.Point(31, 394);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(136, 22);
            this.label1.TabIndex = 193;
            this.label1.Text = "Escrow Flaps";
            // 
            // tbAntiPinStatus
            // 
            this.tbAntiPinStatus.Location = new System.Drawing.Point(173, 335);
            this.tbAntiPinStatus.Name = "tbAntiPinStatus";
            this.tbAntiPinStatus.ReadOnly = true;
            this.tbAntiPinStatus.Size = new System.Drawing.Size(232, 20);
            this.tbAntiPinStatus.TabIndex = 200;
            this.tbAntiPinStatus.TabStop = false;
            // 
            // label4
            // 
            this.label4.Location = new System.Drawing.Point(31, 338);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(136, 22);
            this.label4.TabIndex = 199;
            this.label4.Text = "Anti Pin Status";
            // 
            // tbAntiPinSetup
            // 
            this.tbAntiPinSetup.Location = new System.Drawing.Point(173, 363);
            this.tbAntiPinSetup.Name = "tbAntiPinSetup";
            this.tbAntiPinSetup.ReadOnly = true;
            this.tbAntiPinSetup.Size = new System.Drawing.Size(100, 20);
            this.tbAntiPinSetup.TabIndex = 202;
            this.tbAntiPinSetup.TabStop = false;
            // 
            // label3
            // 
            this.label3.Location = new System.Drawing.Point(31, 366);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(136, 22);
            this.label3.TabIndex = 201;
            this.label3.Text = "Anti Pin Setup";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(20, 14);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(68, 13);
            this.label6.TabIndex = 204;
            this.label6.Text = "Motor Reject";
            // 
            // groupBox2
            // 
            this.groupBox2.Location = new System.Drawing.Point(9, 22);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(505, 2);
            this.groupBox2.TabIndex = 203;
            this.groupBox2.TabStop = false;
            // 
            // btnMotorReject
            // 
            this.btnMotorReject.Location = new System.Drawing.Point(34, 55);
            this.btnMotorReject.Name = "btnMotorReject";
            this.btnMotorReject.Size = new System.Drawing.Size(132, 29);
            this.btnMotorReject.TabIndex = 205;
            this.btnMotorReject.Text = "Start Cycle";
            this.btnMotorReject.Click += new System.EventHandler(this.btnMotorReject_Click);
            // 
            // btnCollectCoins
            // 
            this.btnCollectCoins.Location = new System.Drawing.Point(34, 140);
            this.btnCollectCoins.Name = "btnCollectCoins";
            this.btnCollectCoins.Size = new System.Drawing.Size(132, 29);
            this.btnCollectCoins.TabIndex = 206;
            this.btnCollectCoins.Text = "Collect Coins";
            this.btnCollectCoins.Click += new System.EventHandler(this.btnCollectCoins_Click);
            // 
            // btnReturnCoins
            // 
            this.btnReturnCoins.Location = new System.Drawing.Point(172, 140);
            this.btnReturnCoins.Name = "btnReturnCoins";
            this.btnReturnCoins.Size = new System.Drawing.Size(132, 29);
            this.btnReturnCoins.TabIndex = 207;
            this.btnReturnCoins.Text = "Return Coins";
            this.btnReturnCoins.Click += new System.EventHandler(this.btnReturnCoins_Click);
            // 
            // nudDuration
            // 
            this.nudDuration.Location = new System.Drawing.Point(392, 144);
            this.nudDuration.Maximum = new decimal(new int[] {
            60,
            0,
            0,
            0});
            this.nudDuration.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudDuration.Name = "nudDuration";
            this.nudDuration.Size = new System.Drawing.Size(62, 20);
            this.nudDuration.TabIndex = 208;
            this.nudDuration.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(20, 102);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(42, 13);
            this.label7.TabIndex = 210;
            this.label7.Text = "Escrow";
            // 
            // groupBox3
            // 
            this.groupBox3.Location = new System.Drawing.Point(9, 110);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(505, 2);
            this.groupBox3.TabIndex = 209;
            this.groupBox3.TabStop = false;
            // 
            // label8
            // 
            this.label8.Location = new System.Drawing.Point(327, 146);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(65, 22);
            this.label8.TabIndex = 211;
            this.label8.Text = "Duration:";
            // 
            // label9
            // 
            this.label9.Location = new System.Drawing.Point(460, 146);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(52, 22);
            this.label9.TabIndex = 212;
            this.label9.Text = "x 100 ms";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(20, 189);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(80, 13);
            this.label10.TabIndex = 212;
            this.label10.Text = "Anti Pin System";
            // 
            // groupBox4
            // 
            this.groupBox4.Location = new System.Drawing.Point(9, 197);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(505, 2);
            this.groupBox4.TabIndex = 211;
            this.groupBox4.TabStop = false;
            // 
            // cbxAntiPinSetting
            // 
            this.cbxAntiPinSetting.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxAntiPinSetting.FormattingEnabled = true;
            this.cbxAntiPinSetting.Items.AddRange(new object[] {
            "Disabled",
            "Open Automatically",
            "Always Open",
            "Handled by Application"});
            this.cbxAntiPinSetting.Location = new System.Drawing.Point(173, 212);
            this.cbxAntiPinSetting.Name = "cbxAntiPinSetting";
            this.cbxAntiPinSetting.Size = new System.Drawing.Size(232, 21);
            this.cbxAntiPinSetting.TabIndex = 213;
            this.cbxAntiPinSetting.SelectedIndexChanged += new System.EventHandler(this.cbxAnitPinSetting_SelectedIndexChanged);
            // 
            // label11
            // 
            this.label11.Location = new System.Drawing.Point(31, 215);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(136, 22);
            this.label11.TabIndex = 214;
            this.label11.Text = "Status Setting";
            // 
            // tbMotorRejectSwitch
            // 
            this.tbMotorRejectSwitch.AcceptsTab = true;
            this.tbMotorRejectSwitch.Location = new System.Drawing.Point(432, 391);
            this.tbMotorRejectSwitch.Name = "tbMotorRejectSwitch";
            this.tbMotorRejectSwitch.ReadOnly = true;
            this.tbMotorRejectSwitch.Size = new System.Drawing.Size(61, 20);
            this.tbMotorRejectSwitch.TabIndex = 216;
            this.tbMotorRejectSwitch.TabStop = false;
            // 
            // label12
            // 
            this.label12.Location = new System.Drawing.Point(296, 394);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(136, 22);
            this.label12.TabIndex = 215;
            this.label12.Text = "Motor Reject Switch";
            // 
            // tclVariants
            // 
            this.tclVariants.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tclVariants.Controls.Add(this.tpgCommon);
            this.tclVariants.Controls.Add(this.tpgExtended1);
            this.tclVariants.Controls.Add(this.tpgExtended2);
            this.tclVariants.Controls.Add(this.tpgDispenser);
            this.tclVariants.Location = new System.Drawing.Point(1, 142);
            this.tclVariants.Name = "tclVariants";
            this.tclVariants.SelectedIndex = 0;
            this.tclVariants.Size = new System.Drawing.Size(528, 459);
            this.tclVariants.SizeMode = System.Windows.Forms.TabSizeMode.Fixed;
            this.tclVariants.TabIndex = 217;
            // 
            // tpgCommon
            // 
            this.tpgCommon.Controls.Add(this.label5);
            this.tpgCommon.Controls.Add(this.label6);
            this.tpgCommon.Controls.Add(this.groupBox2);
            this.tpgCommon.Controls.Add(this.tbMotorRejectSwitch);
            this.tpgCommon.Controls.Add(this.label8);
            this.tpgCommon.Controls.Add(this.label12);
            this.tpgCommon.Controls.Add(this.label201);
            this.tpgCommon.Controls.Add(this.label11);
            this.tpgCommon.Controls.Add(this.nudPollingRate);
            this.tpgCommon.Controls.Add(this.cbxAntiPinSetting);
            this.tpgCommon.Controls.Add(this.label202);
            this.tpgCommon.Controls.Add(this.label10);
            this.tpgCommon.Controls.Add(this.label1);
            this.tpgCommon.Controls.Add(this.label9);
            this.tpgCommon.Controls.Add(this.tbEscrowFlaps);
            this.tpgCommon.Controls.Add(this.groupBox4);
            this.tpgCommon.Controls.Add(this.label2);
            this.tpgCommon.Controls.Add(this.label7);
            this.tpgCommon.Controls.Add(this.tbEscrowSwitch);
            this.tpgCommon.Controls.Add(this.groupBox3);
            this.tpgCommon.Controls.Add(this.groupBox1);
            this.tpgCommon.Controls.Add(this.nudDuration);
            this.tpgCommon.Controls.Add(this.btnReturnCoins);
            this.tpgCommon.Controls.Add(this.label4);
            this.tpgCommon.Controls.Add(this.btnCollectCoins);
            this.tpgCommon.Controls.Add(this.tbAntiPinStatus);
            this.tpgCommon.Controls.Add(this.btnMotorReject);
            this.tpgCommon.Controls.Add(this.label3);
            this.tpgCommon.Controls.Add(this.tbAntiPinSetup);
            this.tpgCommon.Location = new System.Drawing.Point(4, 22);
            this.tpgCommon.Name = "tpgCommon";
            this.tpgCommon.Padding = new System.Windows.Forms.Padding(3);
            this.tpgCommon.Size = new System.Drawing.Size(520, 433);
            this.tpgCommon.TabIndex = 0;
            this.tpgCommon.Text = "Common";
            this.tpgCommon.UseVisualStyleBackColor = true;
            // 
            // tpgExtended1
            // 
            this.tpgExtended1.Controls.Add(this.btnSetSyncFlash);
            this.tpgExtended1.Controls.Add(this.label50);
            this.tpgExtended1.Controls.Add(this.nudFlashPeriod);
            this.tpgExtended1.Controls.Add(this.label49);
            this.tpgExtended1.Controls.Add(this.chkSetSyncFlash7);
            this.tpgExtended1.Controls.Add(this.chkSetSyncFlash6);
            this.tpgExtended1.Controls.Add(this.chkSetSyncFlash5);
            this.tpgExtended1.Controls.Add(this.chkSetSyncFlash4);
            this.tpgExtended1.Controls.Add(this.chkSetSyncFlash3);
            this.tpgExtended1.Controls.Add(this.chkSetSyncFlash2);
            this.tpgExtended1.Controls.Add(this.chkSetSyncFlash1);
            this.tpgExtended1.Controls.Add(this.chkSetSyncFlash0);
            this.tpgExtended1.Controls.Add(this.label48);
            this.tpgExtended1.Controls.Add(this.cbxRelayState);
            this.tpgExtended1.Controls.Add(this.cbxLedState7);
            this.tpgExtended1.Controls.Add(this.label39);
            this.tpgExtended1.Controls.Add(this.nudFlashOn7);
            this.tpgExtended1.Controls.Add(this.label40);
            this.tpgExtended1.Controls.Add(this.cbxLedState6);
            this.tpgExtended1.Controls.Add(this.label41);
            this.tpgExtended1.Controls.Add(this.nudFlashOn6);
            this.tpgExtended1.Controls.Add(this.label42);
            this.tpgExtended1.Controls.Add(this.cbxLedState5);
            this.tpgExtended1.Controls.Add(this.label43);
            this.tpgExtended1.Controls.Add(this.nudFlashOn5);
            this.tpgExtended1.Controls.Add(this.label44);
            this.tpgExtended1.Controls.Add(this.cbxLedState4);
            this.tpgExtended1.Controls.Add(this.label45);
            this.tpgExtended1.Controls.Add(this.nudFlashOn4);
            this.tpgExtended1.Controls.Add(this.label46);
            this.tpgExtended1.Controls.Add(this.cbxLedState3);
            this.tpgExtended1.Controls.Add(this.label37);
            this.tpgExtended1.Controls.Add(this.nudFlashOn3);
            this.tpgExtended1.Controls.Add(this.label38);
            this.tpgExtended1.Controls.Add(this.cbxLedState2);
            this.tpgExtended1.Controls.Add(this.label34);
            this.tpgExtended1.Controls.Add(this.nudFlashOn2);
            this.tpgExtended1.Controls.Add(this.label35);
            this.tpgExtended1.Controls.Add(this.cbxLedState1);
            this.tpgExtended1.Controls.Add(this.label32);
            this.tpgExtended1.Controls.Add(this.nudFlashOn1);
            this.tpgExtended1.Controls.Add(this.label33);
            this.tpgExtended1.Controls.Add(this.cbxLedState0);
            this.tpgExtended1.Controls.Add(this.label31);
            this.tpgExtended1.Controls.Add(this.label30);
            this.tpgExtended1.Controls.Add(this.label29);
            this.tpgExtended1.Controls.Add(this.nudFlashOn0);
            this.tpgExtended1.Controls.Add(this.label28);
            this.tpgExtended1.Controls.Add(this.label24);
            this.tpgExtended1.Controls.Add(this.tbxSwitch7);
            this.tpgExtended1.Controls.Add(this.label25);
            this.tpgExtended1.Controls.Add(this.tbxSwitch6);
            this.tpgExtended1.Controls.Add(this.label26);
            this.tpgExtended1.Controls.Add(this.tbxSwitch5);
            this.tpgExtended1.Controls.Add(this.label27);
            this.tpgExtended1.Controls.Add(this.tbxSwitch4);
            this.tpgExtended1.Controls.Add(this.label23);
            this.tpgExtended1.Controls.Add(this.tbxSwitch3);
            this.tpgExtended1.Controls.Add(this.label22);
            this.tpgExtended1.Controls.Add(this.tbxSwitch2);
            this.tpgExtended1.Controls.Add(this.label21);
            this.tpgExtended1.Controls.Add(this.tbxSwitch1);
            this.tpgExtended1.Controls.Add(this.label20);
            this.tpgExtended1.Controls.Add(this.tbxSwitch0);
            this.tpgExtended1.Controls.Add(this.label36);
            this.tpgExtended1.Controls.Add(this.groupBox7);
            this.tpgExtended1.Controls.Add(this.label19);
            this.tpgExtended1.Controls.Add(this.groupBox6);
            this.tpgExtended1.Location = new System.Drawing.Point(4, 22);
            this.tpgExtended1.Name = "tpgExtended1";
            this.tpgExtended1.Padding = new System.Windows.Forms.Padding(3);
            this.tpgExtended1.Size = new System.Drawing.Size(520, 433);
            this.tpgExtended1.TabIndex = 1;
            this.tpgExtended1.Text = "Extended 1";
            this.tpgExtended1.UseVisualStyleBackColor = true;
            // 
            // btnSetSyncFlash
            // 
            this.btnSetSyncFlash.Location = new System.Drawing.Point(260, 309);
            this.btnSetSyncFlash.Name = "btnSetSyncFlash";
            this.btnSetSyncFlash.Size = new System.Drawing.Size(132, 29);
            this.btnSetSyncFlash.TabIndex = 318;
            this.btnSetSyncFlash.Text = "Set";
            this.btnSetSyncFlash.Click += new System.EventHandler(this.btnSetSyncFlash_Click);
            // 
            // label50
            // 
            this.label50.Location = new System.Drawing.Point(326, 265);
            this.label50.Name = "label50";
            this.label50.Size = new System.Drawing.Size(31, 23);
            this.label50.TabIndex = 317;
            this.label50.Text = "ms";
            this.label50.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // nudFlashPeriod
            // 
            this.nudFlashPeriod.Increment = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this.nudFlashPeriod.Location = new System.Drawing.Point(260, 268);
            this.nudFlashPeriod.Maximum = new decimal(new int[] {
            6250,
            0,
            0,
            0});
            this.nudFlashPeriod.Minimum = new decimal(new int[] {
            25,
            0,
            0,
            0});
            this.nudFlashPeriod.Name = "nudFlashPeriod";
            this.nudFlashPeriod.Size = new System.Drawing.Size(60, 20);
            this.nudFlashPeriod.TabIndex = 316;
            this.nudFlashPeriod.Tag = "3";
            this.nudFlashPeriod.Value = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            // 
            // label49
            // 
            this.label49.Location = new System.Drawing.Point(229, 145);
            this.label49.Name = "label49";
            this.label49.Size = new System.Drawing.Size(165, 23);
            this.label49.TabIndex = 315;
            this.label49.Text = "Synchronous Flash";
            this.label49.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // chkSetSyncFlash7
            // 
            this.chkSetSyncFlash7.AutoSize = true;
            this.chkSetSyncFlash7.Location = new System.Drawing.Point(232, 380);
            this.chkSetSyncFlash7.Name = "chkSetSyncFlash7";
            this.chkSetSyncFlash7.Size = new System.Drawing.Size(15, 14);
            this.chkSetSyncFlash7.TabIndex = 314;
            this.chkSetSyncFlash7.UseVisualStyleBackColor = true;
            // 
            // chkSetSyncFlash6
            // 
            this.chkSetSyncFlash6.AutoSize = true;
            this.chkSetSyncFlash6.Location = new System.Drawing.Point(232, 352);
            this.chkSetSyncFlash6.Name = "chkSetSyncFlash6";
            this.chkSetSyncFlash6.Size = new System.Drawing.Size(15, 14);
            this.chkSetSyncFlash6.TabIndex = 313;
            this.chkSetSyncFlash6.UseVisualStyleBackColor = true;
            // 
            // chkSetSyncFlash5
            // 
            this.chkSetSyncFlash5.AutoSize = true;
            this.chkSetSyncFlash5.Location = new System.Drawing.Point(232, 324);
            this.chkSetSyncFlash5.Name = "chkSetSyncFlash5";
            this.chkSetSyncFlash5.Size = new System.Drawing.Size(15, 14);
            this.chkSetSyncFlash5.TabIndex = 312;
            this.chkSetSyncFlash5.UseVisualStyleBackColor = true;
            // 
            // chkSetSyncFlash4
            // 
            this.chkSetSyncFlash4.AutoSize = true;
            this.chkSetSyncFlash4.Location = new System.Drawing.Point(232, 295);
            this.chkSetSyncFlash4.Name = "chkSetSyncFlash4";
            this.chkSetSyncFlash4.Size = new System.Drawing.Size(15, 14);
            this.chkSetSyncFlash4.TabIndex = 311;
            this.chkSetSyncFlash4.UseVisualStyleBackColor = true;
            // 
            // chkSetSyncFlash3
            // 
            this.chkSetSyncFlash3.AutoSize = true;
            this.chkSetSyncFlash3.Location = new System.Drawing.Point(232, 268);
            this.chkSetSyncFlash3.Name = "chkSetSyncFlash3";
            this.chkSetSyncFlash3.Size = new System.Drawing.Size(15, 14);
            this.chkSetSyncFlash3.TabIndex = 310;
            this.chkSetSyncFlash3.UseVisualStyleBackColor = true;
            // 
            // chkSetSyncFlash2
            // 
            this.chkSetSyncFlash2.AutoSize = true;
            this.chkSetSyncFlash2.Location = new System.Drawing.Point(232, 240);
            this.chkSetSyncFlash2.Name = "chkSetSyncFlash2";
            this.chkSetSyncFlash2.Size = new System.Drawing.Size(15, 14);
            this.chkSetSyncFlash2.TabIndex = 309;
            this.chkSetSyncFlash2.UseVisualStyleBackColor = true;
            // 
            // chkSetSyncFlash1
            // 
            this.chkSetSyncFlash1.AutoSize = true;
            this.chkSetSyncFlash1.Location = new System.Drawing.Point(232, 212);
            this.chkSetSyncFlash1.Name = "chkSetSyncFlash1";
            this.chkSetSyncFlash1.Size = new System.Drawing.Size(15, 14);
            this.chkSetSyncFlash1.TabIndex = 308;
            this.chkSetSyncFlash1.UseVisualStyleBackColor = true;
            // 
            // chkSetSyncFlash0
            // 
            this.chkSetSyncFlash0.AutoSize = true;
            this.chkSetSyncFlash0.Location = new System.Drawing.Point(232, 184);
            this.chkSetSyncFlash0.Name = "chkSetSyncFlash0";
            this.chkSetSyncFlash0.Size = new System.Drawing.Size(15, 14);
            this.chkSetSyncFlash0.TabIndex = 307;
            this.chkSetSyncFlash0.UseVisualStyleBackColor = true;
            // 
            // label48
            // 
            this.label48.Location = new System.Drawing.Point(418, 150);
            this.label48.Name = "label48";
            this.label48.Size = new System.Drawing.Size(89, 17);
            this.label48.TabIndex = 306;
            this.label48.Text = "Relay:";
            // 
            // cbxRelayState
            // 
            this.cbxRelayState.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxRelayState.FormattingEnabled = true;
            this.cbxRelayState.Items.AddRange(new object[] {
            "Off",
            "On"});
            this.cbxRelayState.Location = new System.Drawing.Point(421, 181);
            this.cbxRelayState.Name = "cbxRelayState";
            this.cbxRelayState.Size = new System.Drawing.Size(69, 21);
            this.cbxRelayState.TabIndex = 305;
            this.cbxRelayState.Tag = "8";
            this.cbxRelayState.SelectedIndexChanged += new System.EventHandler(this.cbxRelayState_SelectedIndexChanged);
            // 
            // cbxLedState7
            // 
            this.cbxLedState7.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxLedState7.FormattingEnabled = true;
            this.cbxLedState7.Items.AddRange(new object[] {
            "Off",
            "On",
            "Flash"});
            this.cbxLedState7.Location = new System.Drawing.Point(46, 376);
            this.cbxLedState7.Name = "cbxLedState7";
            this.cbxLedState7.Size = new System.Drawing.Size(69, 21);
            this.cbxLedState7.TabIndex = 301;
            this.cbxLedState7.Tag = "7";
            this.cbxLedState7.SelectedIndexChanged += new System.EventHandler(this.cbxLedState0_SelectedIndexChanged);
            // 
            // label39
            // 
            this.label39.Location = new System.Drawing.Point(189, 375);
            this.label39.Name = "label39";
            this.label39.Size = new System.Drawing.Size(31, 23);
            this.label39.TabIndex = 304;
            this.label39.Text = "ms";
            this.label39.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // nudFlashOn7
            // 
            this.nudFlashOn7.Increment = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this.nudFlashOn7.Location = new System.Drawing.Point(123, 378);
            this.nudFlashOn7.Maximum = new decimal(new int[] {
            6250,
            0,
            0,
            0});
            this.nudFlashOn7.Minimum = new decimal(new int[] {
            25,
            0,
            0,
            0});
            this.nudFlashOn7.Name = "nudFlashOn7";
            this.nudFlashOn7.Size = new System.Drawing.Size(60, 20);
            this.nudFlashOn7.TabIndex = 303;
            this.nudFlashOn7.Tag = "7";
            this.nudFlashOn7.Value = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.nudFlashOn7.ValueChanged += new System.EventHandler(this.nudFlashPeriod0_ValueChanged);
            // 
            // label40
            // 
            this.label40.Location = new System.Drawing.Point(6, 377);
            this.label40.Name = "label40";
            this.label40.Size = new System.Drawing.Size(38, 23);
            this.label40.TabIndex = 302;
            this.label40.Text = "8";
            this.label40.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cbxLedState6
            // 
            this.cbxLedState6.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxLedState6.FormattingEnabled = true;
            this.cbxLedState6.Items.AddRange(new object[] {
            "Off",
            "On",
            "Flash"});
            this.cbxLedState6.Location = new System.Drawing.Point(46, 348);
            this.cbxLedState6.Name = "cbxLedState6";
            this.cbxLedState6.Size = new System.Drawing.Size(69, 21);
            this.cbxLedState6.TabIndex = 297;
            this.cbxLedState6.Tag = "6";
            this.cbxLedState6.SelectedIndexChanged += new System.EventHandler(this.cbxLedState0_SelectedIndexChanged);
            // 
            // label41
            // 
            this.label41.Location = new System.Drawing.Point(189, 347);
            this.label41.Name = "label41";
            this.label41.Size = new System.Drawing.Size(31, 23);
            this.label41.TabIndex = 300;
            this.label41.Text = "ms";
            this.label41.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // nudFlashOn6
            // 
            this.nudFlashOn6.Increment = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this.nudFlashOn6.Location = new System.Drawing.Point(123, 350);
            this.nudFlashOn6.Maximum = new decimal(new int[] {
            6250,
            0,
            0,
            0});
            this.nudFlashOn6.Minimum = new decimal(new int[] {
            25,
            0,
            0,
            0});
            this.nudFlashOn6.Name = "nudFlashOn6";
            this.nudFlashOn6.Size = new System.Drawing.Size(60, 20);
            this.nudFlashOn6.TabIndex = 299;
            this.nudFlashOn6.Tag = "6";
            this.nudFlashOn6.Value = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.nudFlashOn6.ValueChanged += new System.EventHandler(this.nudFlashPeriod0_ValueChanged);
            // 
            // label42
            // 
            this.label42.Location = new System.Drawing.Point(6, 349);
            this.label42.Name = "label42";
            this.label42.Size = new System.Drawing.Size(38, 23);
            this.label42.TabIndex = 298;
            this.label42.Text = "7";
            this.label42.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cbxLedState5
            // 
            this.cbxLedState5.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxLedState5.FormattingEnabled = true;
            this.cbxLedState5.Items.AddRange(new object[] {
            "Off",
            "On",
            "Flash"});
            this.cbxLedState5.Location = new System.Drawing.Point(46, 320);
            this.cbxLedState5.Name = "cbxLedState5";
            this.cbxLedState5.Size = new System.Drawing.Size(69, 21);
            this.cbxLedState5.TabIndex = 293;
            this.cbxLedState5.Tag = "5";
            this.cbxLedState5.SelectedIndexChanged += new System.EventHandler(this.cbxLedState0_SelectedIndexChanged);
            // 
            // label43
            // 
            this.label43.Location = new System.Drawing.Point(189, 319);
            this.label43.Name = "label43";
            this.label43.Size = new System.Drawing.Size(31, 23);
            this.label43.TabIndex = 296;
            this.label43.Text = "ms";
            this.label43.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // nudFlashOn5
            // 
            this.nudFlashOn5.Increment = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this.nudFlashOn5.Location = new System.Drawing.Point(123, 322);
            this.nudFlashOn5.Maximum = new decimal(new int[] {
            6250,
            0,
            0,
            0});
            this.nudFlashOn5.Minimum = new decimal(new int[] {
            25,
            0,
            0,
            0});
            this.nudFlashOn5.Name = "nudFlashOn5";
            this.nudFlashOn5.Size = new System.Drawing.Size(60, 20);
            this.nudFlashOn5.TabIndex = 295;
            this.nudFlashOn5.Tag = "5";
            this.nudFlashOn5.Value = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.nudFlashOn5.ValueChanged += new System.EventHandler(this.nudFlashPeriod0_ValueChanged);
            // 
            // label44
            // 
            this.label44.Location = new System.Drawing.Point(6, 321);
            this.label44.Name = "label44";
            this.label44.Size = new System.Drawing.Size(38, 23);
            this.label44.TabIndex = 294;
            this.label44.Text = "6";
            this.label44.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cbxLedState4
            // 
            this.cbxLedState4.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxLedState4.FormattingEnabled = true;
            this.cbxLedState4.Items.AddRange(new object[] {
            "Off",
            "On",
            "Flash"});
            this.cbxLedState4.Location = new System.Drawing.Point(46, 292);
            this.cbxLedState4.Name = "cbxLedState4";
            this.cbxLedState4.Size = new System.Drawing.Size(69, 21);
            this.cbxLedState4.TabIndex = 289;
            this.cbxLedState4.Tag = "4";
            this.cbxLedState4.SelectedIndexChanged += new System.EventHandler(this.cbxLedState0_SelectedIndexChanged);
            // 
            // label45
            // 
            this.label45.Location = new System.Drawing.Point(189, 291);
            this.label45.Name = "label45";
            this.label45.Size = new System.Drawing.Size(31, 23);
            this.label45.TabIndex = 292;
            this.label45.Text = "ms";
            this.label45.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // nudFlashOn4
            // 
            this.nudFlashOn4.Increment = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this.nudFlashOn4.Location = new System.Drawing.Point(123, 294);
            this.nudFlashOn4.Maximum = new decimal(new int[] {
            6250,
            0,
            0,
            0});
            this.nudFlashOn4.Minimum = new decimal(new int[] {
            25,
            0,
            0,
            0});
            this.nudFlashOn4.Name = "nudFlashOn4";
            this.nudFlashOn4.Size = new System.Drawing.Size(60, 20);
            this.nudFlashOn4.TabIndex = 291;
            this.nudFlashOn4.Tag = "4";
            this.nudFlashOn4.Value = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.nudFlashOn4.ValueChanged += new System.EventHandler(this.nudFlashPeriod0_ValueChanged);
            // 
            // label46
            // 
            this.label46.Location = new System.Drawing.Point(6, 293);
            this.label46.Name = "label46";
            this.label46.Size = new System.Drawing.Size(38, 23);
            this.label46.TabIndex = 290;
            this.label46.Text = "5";
            this.label46.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cbxLedState3
            // 
            this.cbxLedState3.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxLedState3.FormattingEnabled = true;
            this.cbxLedState3.Items.AddRange(new object[] {
            "Off",
            "On",
            "Flash"});
            this.cbxLedState3.Location = new System.Drawing.Point(46, 264);
            this.cbxLedState3.Name = "cbxLedState3";
            this.cbxLedState3.Size = new System.Drawing.Size(69, 21);
            this.cbxLedState3.TabIndex = 285;
            this.cbxLedState3.Tag = "3";
            this.cbxLedState3.SelectedIndexChanged += new System.EventHandler(this.cbxLedState0_SelectedIndexChanged);
            // 
            // label37
            // 
            this.label37.Location = new System.Drawing.Point(189, 263);
            this.label37.Name = "label37";
            this.label37.Size = new System.Drawing.Size(31, 23);
            this.label37.TabIndex = 288;
            this.label37.Text = "ms";
            this.label37.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // nudFlashOn3
            // 
            this.nudFlashOn3.Increment = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this.nudFlashOn3.Location = new System.Drawing.Point(123, 266);
            this.nudFlashOn3.Maximum = new decimal(new int[] {
            6250,
            0,
            0,
            0});
            this.nudFlashOn3.Minimum = new decimal(new int[] {
            25,
            0,
            0,
            0});
            this.nudFlashOn3.Name = "nudFlashOn3";
            this.nudFlashOn3.Size = new System.Drawing.Size(60, 20);
            this.nudFlashOn3.TabIndex = 287;
            this.nudFlashOn3.Tag = "3";
            this.nudFlashOn3.Value = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.nudFlashOn3.ValueChanged += new System.EventHandler(this.nudFlashPeriod0_ValueChanged);
            // 
            // label38
            // 
            this.label38.Location = new System.Drawing.Point(6, 265);
            this.label38.Name = "label38";
            this.label38.Size = new System.Drawing.Size(38, 23);
            this.label38.TabIndex = 286;
            this.label38.Text = "4";
            this.label38.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cbxLedState2
            // 
            this.cbxLedState2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxLedState2.FormattingEnabled = true;
            this.cbxLedState2.Items.AddRange(new object[] {
            "Off",
            "On",
            "Flash"});
            this.cbxLedState2.Location = new System.Drawing.Point(46, 236);
            this.cbxLedState2.Name = "cbxLedState2";
            this.cbxLedState2.Size = new System.Drawing.Size(69, 21);
            this.cbxLedState2.TabIndex = 281;
            this.cbxLedState2.Tag = "2";
            this.cbxLedState2.SelectedIndexChanged += new System.EventHandler(this.cbxLedState0_SelectedIndexChanged);
            // 
            // label34
            // 
            this.label34.Location = new System.Drawing.Point(189, 235);
            this.label34.Name = "label34";
            this.label34.Size = new System.Drawing.Size(31, 23);
            this.label34.TabIndex = 284;
            this.label34.Text = "ms";
            this.label34.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // nudFlashOn2
            // 
            this.nudFlashOn2.Increment = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this.nudFlashOn2.Location = new System.Drawing.Point(123, 238);
            this.nudFlashOn2.Maximum = new decimal(new int[] {
            6250,
            0,
            0,
            0});
            this.nudFlashOn2.Minimum = new decimal(new int[] {
            25,
            0,
            0,
            0});
            this.nudFlashOn2.Name = "nudFlashOn2";
            this.nudFlashOn2.Size = new System.Drawing.Size(60, 20);
            this.nudFlashOn2.TabIndex = 283;
            this.nudFlashOn2.Tag = "2";
            this.nudFlashOn2.Value = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.nudFlashOn2.ValueChanged += new System.EventHandler(this.nudFlashPeriod0_ValueChanged);
            // 
            // label35
            // 
            this.label35.Location = new System.Drawing.Point(6, 237);
            this.label35.Name = "label35";
            this.label35.Size = new System.Drawing.Size(38, 23);
            this.label35.TabIndex = 282;
            this.label35.Text = "3";
            this.label35.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cbxLedState1
            // 
            this.cbxLedState1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxLedState1.FormattingEnabled = true;
            this.cbxLedState1.Items.AddRange(new object[] {
            "Off",
            "On",
            "Flash"});
            this.cbxLedState1.Location = new System.Drawing.Point(46, 208);
            this.cbxLedState1.Name = "cbxLedState1";
            this.cbxLedState1.Size = new System.Drawing.Size(69, 21);
            this.cbxLedState1.TabIndex = 277;
            this.cbxLedState1.Tag = "1";
            this.cbxLedState1.SelectedIndexChanged += new System.EventHandler(this.cbxLedState0_SelectedIndexChanged);
            // 
            // label32
            // 
            this.label32.Location = new System.Drawing.Point(189, 207);
            this.label32.Name = "label32";
            this.label32.Size = new System.Drawing.Size(31, 23);
            this.label32.TabIndex = 280;
            this.label32.Text = "ms";
            this.label32.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // nudFlashOn1
            // 
            this.nudFlashOn1.Increment = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this.nudFlashOn1.Location = new System.Drawing.Point(123, 210);
            this.nudFlashOn1.Maximum = new decimal(new int[] {
            6250,
            0,
            0,
            0});
            this.nudFlashOn1.Minimum = new decimal(new int[] {
            25,
            0,
            0,
            0});
            this.nudFlashOn1.Name = "nudFlashOn1";
            this.nudFlashOn1.Size = new System.Drawing.Size(60, 20);
            this.nudFlashOn1.TabIndex = 279;
            this.nudFlashOn1.Tag = "1";
            this.nudFlashOn1.Value = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.nudFlashOn1.ValueChanged += new System.EventHandler(this.nudFlashPeriod0_ValueChanged);
            // 
            // label33
            // 
            this.label33.Location = new System.Drawing.Point(6, 209);
            this.label33.Name = "label33";
            this.label33.Size = new System.Drawing.Size(38, 23);
            this.label33.TabIndex = 278;
            this.label33.Text = "2";
            this.label33.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cbxLedState0
            // 
            this.cbxLedState0.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxLedState0.FormattingEnabled = true;
            this.cbxLedState0.Items.AddRange(new object[] {
            "Off",
            "On",
            "Flash"});
            this.cbxLedState0.Location = new System.Drawing.Point(46, 180);
            this.cbxLedState0.Name = "cbxLedState0";
            this.cbxLedState0.Size = new System.Drawing.Size(69, 21);
            this.cbxLedState0.TabIndex = 271;
            this.cbxLedState0.Tag = "0";
            this.cbxLedState0.SelectedIndexChanged += new System.EventHandler(this.cbxLedState0_SelectedIndexChanged);
            // 
            // label31
            // 
            this.label31.Location = new System.Drawing.Point(45, 145);
            this.label31.Name = "label31";
            this.label31.Size = new System.Drawing.Size(70, 23);
            this.label31.TabIndex = 276;
            this.label31.Text = "State";
            this.label31.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label30
            // 
            this.label30.Location = new System.Drawing.Point(104, 145);
            this.label30.Name = "label30";
            this.label30.Size = new System.Drawing.Size(97, 23);
            this.label30.TabIndex = 275;
            this.label30.Text = "Flash Period";
            this.label30.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label29
            // 
            this.label29.Location = new System.Drawing.Point(189, 179);
            this.label29.Name = "label29";
            this.label29.Size = new System.Drawing.Size(31, 23);
            this.label29.TabIndex = 274;
            this.label29.Text = "ms";
            this.label29.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // nudFlashOn0
            // 
            this.nudFlashOn0.Increment = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this.nudFlashOn0.Location = new System.Drawing.Point(123, 182);
            this.nudFlashOn0.Maximum = new decimal(new int[] {
            6250,
            0,
            0,
            0});
            this.nudFlashOn0.Minimum = new decimal(new int[] {
            25,
            0,
            0,
            0});
            this.nudFlashOn0.Name = "nudFlashOn0";
            this.nudFlashOn0.Size = new System.Drawing.Size(60, 20);
            this.nudFlashOn0.TabIndex = 273;
            this.nudFlashOn0.Tag = "0";
            this.nudFlashOn0.Value = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.nudFlashOn0.ValueChanged += new System.EventHandler(this.nudFlashPeriod0_ValueChanged);
            // 
            // label28
            // 
            this.label28.Location = new System.Drawing.Point(6, 181);
            this.label28.Name = "label28";
            this.label28.Size = new System.Drawing.Size(38, 23);
            this.label28.TabIndex = 272;
            this.label28.Text = "1";
            this.label28.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label24
            // 
            this.label24.Location = new System.Drawing.Point(356, 43);
            this.label24.Name = "label24";
            this.label24.Size = new System.Drawing.Size(38, 23);
            this.label24.TabIndex = 270;
            this.label24.Text = "8";
            this.label24.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tbxSwitch7
            // 
            this.tbxSwitch7.Location = new System.Drawing.Point(356, 69);
            this.tbxSwitch7.Name = "tbxSwitch7";
            this.tbxSwitch7.ReadOnly = true;
            this.tbxSwitch7.Size = new System.Drawing.Size(38, 20);
            this.tbxSwitch7.TabIndex = 269;
            this.tbxSwitch7.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label25
            // 
            this.label25.Location = new System.Drawing.Point(312, 43);
            this.label25.Name = "label25";
            this.label25.Size = new System.Drawing.Size(38, 23);
            this.label25.TabIndex = 268;
            this.label25.Text = "7";
            this.label25.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tbxSwitch6
            // 
            this.tbxSwitch6.Location = new System.Drawing.Point(312, 69);
            this.tbxSwitch6.Name = "tbxSwitch6";
            this.tbxSwitch6.ReadOnly = true;
            this.tbxSwitch6.Size = new System.Drawing.Size(38, 20);
            this.tbxSwitch6.TabIndex = 267;
            this.tbxSwitch6.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label26
            // 
            this.label26.Location = new System.Drawing.Point(268, 43);
            this.label26.Name = "label26";
            this.label26.Size = new System.Drawing.Size(38, 23);
            this.label26.TabIndex = 266;
            this.label26.Text = "6";
            this.label26.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tbxSwitch5
            // 
            this.tbxSwitch5.Location = new System.Drawing.Point(268, 69);
            this.tbxSwitch5.Name = "tbxSwitch5";
            this.tbxSwitch5.ReadOnly = true;
            this.tbxSwitch5.Size = new System.Drawing.Size(38, 20);
            this.tbxSwitch5.TabIndex = 265;
            this.tbxSwitch5.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label27
            // 
            this.label27.Location = new System.Drawing.Point(224, 43);
            this.label27.Name = "label27";
            this.label27.Size = new System.Drawing.Size(38, 23);
            this.label27.TabIndex = 264;
            this.label27.Text = "5";
            this.label27.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tbxSwitch4
            // 
            this.tbxSwitch4.Location = new System.Drawing.Point(224, 69);
            this.tbxSwitch4.Name = "tbxSwitch4";
            this.tbxSwitch4.ReadOnly = true;
            this.tbxSwitch4.Size = new System.Drawing.Size(38, 20);
            this.tbxSwitch4.TabIndex = 263;
            this.tbxSwitch4.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label23
            // 
            this.label23.Location = new System.Drawing.Point(180, 43);
            this.label23.Name = "label23";
            this.label23.Size = new System.Drawing.Size(38, 23);
            this.label23.TabIndex = 262;
            this.label23.Text = "4";
            this.label23.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tbxSwitch3
            // 
            this.tbxSwitch3.Location = new System.Drawing.Point(180, 69);
            this.tbxSwitch3.Name = "tbxSwitch3";
            this.tbxSwitch3.ReadOnly = true;
            this.tbxSwitch3.Size = new System.Drawing.Size(38, 20);
            this.tbxSwitch3.TabIndex = 261;
            this.tbxSwitch3.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label22
            // 
            this.label22.Location = new System.Drawing.Point(136, 43);
            this.label22.Name = "label22";
            this.label22.Size = new System.Drawing.Size(38, 23);
            this.label22.TabIndex = 260;
            this.label22.Text = "3";
            this.label22.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tbxSwitch2
            // 
            this.tbxSwitch2.Location = new System.Drawing.Point(136, 69);
            this.tbxSwitch2.Name = "tbxSwitch2";
            this.tbxSwitch2.ReadOnly = true;
            this.tbxSwitch2.Size = new System.Drawing.Size(38, 20);
            this.tbxSwitch2.TabIndex = 259;
            this.tbxSwitch2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label21
            // 
            this.label21.Location = new System.Drawing.Point(92, 43);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(38, 23);
            this.label21.TabIndex = 258;
            this.label21.Text = "2";
            this.label21.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tbxSwitch1
            // 
            this.tbxSwitch1.Location = new System.Drawing.Point(92, 69);
            this.tbxSwitch1.Name = "tbxSwitch1";
            this.tbxSwitch1.ReadOnly = true;
            this.tbxSwitch1.Size = new System.Drawing.Size(38, 20);
            this.tbxSwitch1.TabIndex = 257;
            this.tbxSwitch1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label20
            // 
            this.label20.Location = new System.Drawing.Point(48, 43);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(38, 23);
            this.label20.TabIndex = 256;
            this.label20.Text = "1";
            this.label20.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tbxSwitch0
            // 
            this.tbxSwitch0.Location = new System.Drawing.Point(48, 69);
            this.tbxSwitch0.Name = "tbxSwitch0";
            this.tbxSwitch0.ReadOnly = true;
            this.tbxSwitch0.Size = new System.Drawing.Size(38, 20);
            this.tbxSwitch0.TabIndex = 255;
            this.tbxSwitch0.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label36
            // 
            this.label36.AutoSize = true;
            this.label36.Location = new System.Drawing.Point(20, 119);
            this.label36.Name = "label36";
            this.label36.Size = new System.Drawing.Size(89, 13);
            this.label36.TabIndex = 254;
            this.label36.Text = "Lamps and Relay";
            // 
            // groupBox7
            // 
            this.groupBox7.Location = new System.Drawing.Point(9, 127);
            this.groupBox7.Name = "groupBox7";
            this.groupBox7.Size = new System.Drawing.Size(505, 2);
            this.groupBox7.TabIndex = 253;
            this.groupBox7.TabStop = false;
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Location = new System.Drawing.Point(20, 14);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(50, 13);
            this.label19.TabIndex = 236;
            this.label19.Text = "Switches";
            // 
            // groupBox6
            // 
            this.groupBox6.Location = new System.Drawing.Point(9, 22);
            this.groupBox6.Name = "groupBox6";
            this.groupBox6.Size = new System.Drawing.Size(505, 2);
            this.groupBox6.TabIndex = 235;
            this.groupBox6.TabStop = false;
            // 
            // tpgExtended2
            // 
            this.tpgExtended2.Controls.Add(this.btnClearlightBarriers);
            this.tpgExtended2.Controls.Add(this.nudLbDebounce7);
            this.tpgExtended2.Controls.Add(this.nudLbDebounce6);
            this.tpgExtended2.Controls.Add(this.nudLbDebounce5);
            this.tpgExtended2.Controls.Add(this.nudLbDebounce4);
            this.tpgExtended2.Controls.Add(this.nudLbDebounce3);
            this.tpgExtended2.Controls.Add(this.nudLbDebounce2);
            this.tpgExtended2.Controls.Add(this.nudLbDebounce1);
            this.tpgExtended2.Controls.Add(this.nudLbDebounce0);
            this.tpgExtended2.Controls.Add(this.btnSetupIos);
            this.tpgExtended2.Controls.Add(this.tbxLbCovered7);
            this.tpgExtended2.Controls.Add(this.tbxLbCovered6);
            this.tpgExtended2.Controls.Add(this.tbxLbCovered5);
            this.tpgExtended2.Controls.Add(this.tbxLbCovered4);
            this.tpgExtended2.Controls.Add(this.label64);
            this.tpgExtended2.Controls.Add(this.tbxLbCovered3);
            this.tpgExtended2.Controls.Add(this.tbxLbCovered2);
            this.tpgExtended2.Controls.Add(this.tbxLbCovered1);
            this.tpgExtended2.Controls.Add(this.tbxLbCovered0);
            this.tpgExtended2.Controls.Add(this.label63);
            this.tpgExtended2.Controls.Add(this.label62);
            this.tpgExtended2.Controls.Add(this.groupBox8);
            this.tpgExtended2.Controls.Add(this.tbxGetIo7);
            this.tpgExtended2.Controls.Add(this.tbxGetIo6);
            this.tpgExtended2.Controls.Add(this.tbxGetIo5);
            this.tpgExtended2.Controls.Add(this.tbxGetIo4);
            this.tpgExtended2.Controls.Add(this.label61);
            this.tpgExtended2.Controls.Add(this.tbxGetIo3);
            this.tpgExtended2.Controls.Add(this.tbxGetIo2);
            this.tpgExtended2.Controls.Add(this.tbxGetIo1);
            this.tpgExtended2.Controls.Add(this.tbxGetIo0);
            this.tpgExtended2.Controls.Add(this.label51);
            this.tpgExtended2.Controls.Add(this.chkSetIo7);
            this.tpgExtended2.Controls.Add(this.chkSetIo6);
            this.tpgExtended2.Controls.Add(this.chkSetIo5);
            this.tpgExtended2.Controls.Add(this.chkSetIo4);
            this.tpgExtended2.Controls.Add(this.chkSetIo3);
            this.tpgExtended2.Controls.Add(this.chkSetIo2);
            this.tpgExtended2.Controls.Add(this.chkSetIo1);
            this.tpgExtended2.Controls.Add(this.chkSetIo0);
            this.tpgExtended2.Controls.Add(this.cbxIoMode7);
            this.tpgExtended2.Controls.Add(this.label52);
            this.tpgExtended2.Controls.Add(this.cbxIoMode6);
            this.tpgExtended2.Controls.Add(this.label53);
            this.tpgExtended2.Controls.Add(this.cbxIoMode5);
            this.tpgExtended2.Controls.Add(this.label54);
            this.tpgExtended2.Controls.Add(this.cbxIoMode4);
            this.tpgExtended2.Controls.Add(this.label55);
            this.tpgExtended2.Controls.Add(this.cbxIoMode3);
            this.tpgExtended2.Controls.Add(this.label56);
            this.tpgExtended2.Controls.Add(this.cbxIoMode2);
            this.tpgExtended2.Controls.Add(this.label57);
            this.tpgExtended2.Controls.Add(this.cbxIoMode1);
            this.tpgExtended2.Controls.Add(this.label58);
            this.tpgExtended2.Controls.Add(this.cbxIoMode0);
            this.tpgExtended2.Controls.Add(this.label59);
            this.tpgExtended2.Controls.Add(this.label60);
            this.tpgExtended2.Location = new System.Drawing.Point(4, 22);
            this.tpgExtended2.Name = "tpgExtended2";
            this.tpgExtended2.Size = new System.Drawing.Size(520, 433);
            this.tpgExtended2.TabIndex = 3;
            this.tpgExtended2.Text = "Extended 2";
            this.tpgExtended2.UseVisualStyleBackColor = true;
            // 
            // btnClearlightBarriers
            // 
            this.btnClearlightBarriers.Location = new System.Drawing.Point(311, 349);
            this.btnClearlightBarriers.Name = "btnClearlightBarriers";
            this.btnClearlightBarriers.Size = new System.Drawing.Size(132, 29);
            this.btnClearlightBarriers.TabIndex = 384;
            this.btnClearlightBarriers.Text = "Clear";
            this.btnClearlightBarriers.Click += new System.EventHandler(this.btnClearlightBarriers_Click);
            // 
            // nudLbDebounce7
            // 
            this.nudLbDebounce7.Location = new System.Drawing.Point(241, 304);
            this.nudLbDebounce7.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.nudLbDebounce7.Name = "nudLbDebounce7";
            this.nudLbDebounce7.Size = new System.Drawing.Size(51, 20);
            this.nudLbDebounce7.TabIndex = 383;
            // 
            // nudLbDebounce6
            // 
            this.nudLbDebounce6.Location = new System.Drawing.Point(241, 276);
            this.nudLbDebounce6.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.nudLbDebounce6.Name = "nudLbDebounce6";
            this.nudLbDebounce6.Size = new System.Drawing.Size(51, 20);
            this.nudLbDebounce6.TabIndex = 382;
            // 
            // nudLbDebounce5
            // 
            this.nudLbDebounce5.Location = new System.Drawing.Point(241, 248);
            this.nudLbDebounce5.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.nudLbDebounce5.Name = "nudLbDebounce5";
            this.nudLbDebounce5.Size = new System.Drawing.Size(51, 20);
            this.nudLbDebounce5.TabIndex = 381;
            // 
            // nudLbDebounce4
            // 
            this.nudLbDebounce4.Location = new System.Drawing.Point(241, 220);
            this.nudLbDebounce4.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.nudLbDebounce4.Name = "nudLbDebounce4";
            this.nudLbDebounce4.Size = new System.Drawing.Size(51, 20);
            this.nudLbDebounce4.TabIndex = 380;
            // 
            // nudLbDebounce3
            // 
            this.nudLbDebounce3.Location = new System.Drawing.Point(241, 192);
            this.nudLbDebounce3.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.nudLbDebounce3.Name = "nudLbDebounce3";
            this.nudLbDebounce3.Size = new System.Drawing.Size(51, 20);
            this.nudLbDebounce3.TabIndex = 379;
            // 
            // nudLbDebounce2
            // 
            this.nudLbDebounce2.Location = new System.Drawing.Point(241, 164);
            this.nudLbDebounce2.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.nudLbDebounce2.Name = "nudLbDebounce2";
            this.nudLbDebounce2.Size = new System.Drawing.Size(51, 20);
            this.nudLbDebounce2.TabIndex = 378;
            // 
            // nudLbDebounce1
            // 
            this.nudLbDebounce1.Location = new System.Drawing.Point(241, 136);
            this.nudLbDebounce1.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.nudLbDebounce1.Name = "nudLbDebounce1";
            this.nudLbDebounce1.Size = new System.Drawing.Size(51, 20);
            this.nudLbDebounce1.TabIndex = 377;
            // 
            // nudLbDebounce0
            // 
            this.nudLbDebounce0.Location = new System.Drawing.Point(241, 108);
            this.nudLbDebounce0.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.nudLbDebounce0.Name = "nudLbDebounce0";
            this.nudLbDebounce0.Size = new System.Drawing.Size(51, 20);
            this.nudLbDebounce0.TabIndex = 376;
            this.nudLbDebounce0.Value = new decimal(new int[] {
            5,
            0,
            0,
            0});
            // 
            // btnSetupIos
            // 
            this.btnSetupIos.Location = new System.Drawing.Point(59, 349);
            this.btnSetupIos.Name = "btnSetupIos";
            this.btnSetupIos.Size = new System.Drawing.Size(132, 29);
            this.btnSetupIos.TabIndex = 375;
            this.btnSetupIos.Text = "Set";
            this.btnSetupIos.Click += new System.EventHandler(this.btnSetupIos_Click);
            // 
            // tbxLbCovered7
            // 
            this.tbxLbCovered7.Location = new System.Drawing.Point(392, 303);
            this.tbxLbCovered7.Name = "tbxLbCovered7";
            this.tbxLbCovered7.ReadOnly = true;
            this.tbxLbCovered7.Size = new System.Drawing.Size(51, 20);
            this.tbxLbCovered7.TabIndex = 374;
            this.tbxLbCovered7.Text = "0";
            this.tbxLbCovered7.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // tbxLbCovered6
            // 
            this.tbxLbCovered6.Location = new System.Drawing.Point(392, 275);
            this.tbxLbCovered6.Name = "tbxLbCovered6";
            this.tbxLbCovered6.ReadOnly = true;
            this.tbxLbCovered6.Size = new System.Drawing.Size(51, 20);
            this.tbxLbCovered6.TabIndex = 373;
            this.tbxLbCovered6.Text = "0";
            this.tbxLbCovered6.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // tbxLbCovered5
            // 
            this.tbxLbCovered5.Location = new System.Drawing.Point(392, 247);
            this.tbxLbCovered5.Name = "tbxLbCovered5";
            this.tbxLbCovered5.ReadOnly = true;
            this.tbxLbCovered5.Size = new System.Drawing.Size(51, 20);
            this.tbxLbCovered5.TabIndex = 372;
            this.tbxLbCovered5.Text = "0";
            this.tbxLbCovered5.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // tbxLbCovered4
            // 
            this.tbxLbCovered4.Location = new System.Drawing.Point(392, 219);
            this.tbxLbCovered4.Name = "tbxLbCovered4";
            this.tbxLbCovered4.ReadOnly = true;
            this.tbxLbCovered4.Size = new System.Drawing.Size(51, 20);
            this.tbxLbCovered4.TabIndex = 371;
            this.tbxLbCovered4.Text = "0";
            this.tbxLbCovered4.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label64
            // 
            this.label64.Location = new System.Drawing.Point(380, 72);
            this.label64.Name = "label64";
            this.label64.Size = new System.Drawing.Size(76, 23);
            this.label64.TabIndex = 370;
            this.label64.Text = "LB Transits";
            this.label64.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tbxLbCovered3
            // 
            this.tbxLbCovered3.Location = new System.Drawing.Point(392, 191);
            this.tbxLbCovered3.Name = "tbxLbCovered3";
            this.tbxLbCovered3.ReadOnly = true;
            this.tbxLbCovered3.Size = new System.Drawing.Size(51, 20);
            this.tbxLbCovered3.TabIndex = 369;
            this.tbxLbCovered3.Text = "0";
            this.tbxLbCovered3.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // tbxLbCovered2
            // 
            this.tbxLbCovered2.Location = new System.Drawing.Point(392, 163);
            this.tbxLbCovered2.Name = "tbxLbCovered2";
            this.tbxLbCovered2.ReadOnly = true;
            this.tbxLbCovered2.Size = new System.Drawing.Size(51, 20);
            this.tbxLbCovered2.TabIndex = 368;
            this.tbxLbCovered2.Text = "0";
            this.tbxLbCovered2.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // tbxLbCovered1
            // 
            this.tbxLbCovered1.Location = new System.Drawing.Point(392, 135);
            this.tbxLbCovered1.Name = "tbxLbCovered1";
            this.tbxLbCovered1.ReadOnly = true;
            this.tbxLbCovered1.Size = new System.Drawing.Size(51, 20);
            this.tbxLbCovered1.TabIndex = 367;
            this.tbxLbCovered1.Text = "0";
            this.tbxLbCovered1.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // tbxLbCovered0
            // 
            this.tbxLbCovered0.Location = new System.Drawing.Point(392, 107);
            this.tbxLbCovered0.Name = "tbxLbCovered0";
            this.tbxLbCovered0.ReadOnly = true;
            this.tbxLbCovered0.Size = new System.Drawing.Size(51, 20);
            this.tbxLbCovered0.TabIndex = 366;
            this.tbxLbCovered0.Text = "0";
            this.tbxLbCovered0.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label63
            // 
            this.label63.Location = new System.Drawing.Point(229, 72);
            this.label63.Name = "label63";
            this.label63.Size = new System.Drawing.Size(76, 23);
            this.label63.TabIndex = 361;
            this.label63.Text = "Debounce/ms";
            this.label63.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label62
            // 
            this.label62.AutoSize = true;
            this.label62.Location = new System.Drawing.Point(18, 36);
            this.label62.Name = "label62";
            this.label62.Size = new System.Drawing.Size(85, 13);
            this.label62.TabIndex = 356;
            this.label62.Text = "Multi Purpose IO";
            // 
            // groupBox8
            // 
            this.groupBox8.Location = new System.Drawing.Point(7, 44);
            this.groupBox8.Name = "groupBox8";
            this.groupBox8.Size = new System.Drawing.Size(505, 2);
            this.groupBox8.TabIndex = 355;
            this.groupBox8.TabStop = false;
            // 
            // tbxGetIo7
            // 
            this.tbxGetIo7.Location = new System.Drawing.Point(341, 303);
            this.tbxGetIo7.Name = "tbxGetIo7";
            this.tbxGetIo7.ReadOnly = true;
            this.tbxGetIo7.Size = new System.Drawing.Size(29, 20);
            this.tbxGetIo7.TabIndex = 354;
            this.tbxGetIo7.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // tbxGetIo6
            // 
            this.tbxGetIo6.Location = new System.Drawing.Point(341, 275);
            this.tbxGetIo6.Name = "tbxGetIo6";
            this.tbxGetIo6.ReadOnly = true;
            this.tbxGetIo6.Size = new System.Drawing.Size(29, 20);
            this.tbxGetIo6.TabIndex = 353;
            this.tbxGetIo6.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // tbxGetIo5
            // 
            this.tbxGetIo5.Location = new System.Drawing.Point(341, 247);
            this.tbxGetIo5.Name = "tbxGetIo5";
            this.tbxGetIo5.ReadOnly = true;
            this.tbxGetIo5.Size = new System.Drawing.Size(29, 20);
            this.tbxGetIo5.TabIndex = 352;
            this.tbxGetIo5.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // tbxGetIo4
            // 
            this.tbxGetIo4.Location = new System.Drawing.Point(341, 219);
            this.tbxGetIo4.Name = "tbxGetIo4";
            this.tbxGetIo4.ReadOnly = true;
            this.tbxGetIo4.Size = new System.Drawing.Size(29, 20);
            this.tbxGetIo4.TabIndex = 351;
            this.tbxGetIo4.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label61
            // 
            this.label61.Location = new System.Drawing.Point(333, 72);
            this.label61.Name = "label61";
            this.label61.Size = new System.Drawing.Size(46, 23);
            this.label61.TabIndex = 350;
            this.label61.Text = "Get";
            this.label61.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tbxGetIo3
            // 
            this.tbxGetIo3.Location = new System.Drawing.Point(341, 191);
            this.tbxGetIo3.Name = "tbxGetIo3";
            this.tbxGetIo3.ReadOnly = true;
            this.tbxGetIo3.Size = new System.Drawing.Size(29, 20);
            this.tbxGetIo3.TabIndex = 345;
            this.tbxGetIo3.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // tbxGetIo2
            // 
            this.tbxGetIo2.Location = new System.Drawing.Point(341, 163);
            this.tbxGetIo2.Name = "tbxGetIo2";
            this.tbxGetIo2.ReadOnly = true;
            this.tbxGetIo2.Size = new System.Drawing.Size(29, 20);
            this.tbxGetIo2.TabIndex = 344;
            this.tbxGetIo2.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // tbxGetIo1
            // 
            this.tbxGetIo1.Location = new System.Drawing.Point(341, 135);
            this.tbxGetIo1.Name = "tbxGetIo1";
            this.tbxGetIo1.ReadOnly = true;
            this.tbxGetIo1.Size = new System.Drawing.Size(29, 20);
            this.tbxGetIo1.TabIndex = 343;
            this.tbxGetIo1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // tbxGetIo0
            // 
            this.tbxGetIo0.Location = new System.Drawing.Point(341, 107);
            this.tbxGetIo0.Name = "tbxGetIo0";
            this.tbxGetIo0.ReadOnly = true;
            this.tbxGetIo0.Size = new System.Drawing.Size(29, 20);
            this.tbxGetIo0.TabIndex = 342;
            this.tbxGetIo0.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label51
            // 
            this.label51.Location = new System.Drawing.Point(189, 72);
            this.label51.Name = "label51";
            this.label51.Size = new System.Drawing.Size(46, 23);
            this.label51.TabIndex = 341;
            this.label51.Text = "Set";
            this.label51.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // chkSetIo7
            // 
            this.chkSetIo7.AutoSize = true;
            this.chkSetIo7.Location = new System.Drawing.Point(207, 307);
            this.chkSetIo7.Name = "chkSetIo7";
            this.chkSetIo7.Size = new System.Drawing.Size(15, 14);
            this.chkSetIo7.TabIndex = 340;
            this.chkSetIo7.UseVisualStyleBackColor = true;
            // 
            // chkSetIo6
            // 
            this.chkSetIo6.AutoSize = true;
            this.chkSetIo6.Location = new System.Drawing.Point(207, 279);
            this.chkSetIo6.Name = "chkSetIo6";
            this.chkSetIo6.Size = new System.Drawing.Size(15, 14);
            this.chkSetIo6.TabIndex = 339;
            this.chkSetIo6.UseVisualStyleBackColor = true;
            // 
            // chkSetIo5
            // 
            this.chkSetIo5.AutoSize = true;
            this.chkSetIo5.Location = new System.Drawing.Point(207, 251);
            this.chkSetIo5.Name = "chkSetIo5";
            this.chkSetIo5.Size = new System.Drawing.Size(15, 14);
            this.chkSetIo5.TabIndex = 338;
            this.chkSetIo5.UseVisualStyleBackColor = true;
            // 
            // chkSetIo4
            // 
            this.chkSetIo4.AutoSize = true;
            this.chkSetIo4.Location = new System.Drawing.Point(207, 222);
            this.chkSetIo4.Name = "chkSetIo4";
            this.chkSetIo4.Size = new System.Drawing.Size(15, 14);
            this.chkSetIo4.TabIndex = 337;
            this.chkSetIo4.UseVisualStyleBackColor = true;
            // 
            // chkSetIo3
            // 
            this.chkSetIo3.AutoSize = true;
            this.chkSetIo3.Location = new System.Drawing.Point(207, 195);
            this.chkSetIo3.Name = "chkSetIo3";
            this.chkSetIo3.Size = new System.Drawing.Size(15, 14);
            this.chkSetIo3.TabIndex = 336;
            this.chkSetIo3.UseVisualStyleBackColor = true;
            // 
            // chkSetIo2
            // 
            this.chkSetIo2.AutoSize = true;
            this.chkSetIo2.Location = new System.Drawing.Point(207, 167);
            this.chkSetIo2.Name = "chkSetIo2";
            this.chkSetIo2.Size = new System.Drawing.Size(15, 14);
            this.chkSetIo2.TabIndex = 335;
            this.chkSetIo2.UseVisualStyleBackColor = true;
            // 
            // chkSetIo1
            // 
            this.chkSetIo1.AutoSize = true;
            this.chkSetIo1.Location = new System.Drawing.Point(207, 139);
            this.chkSetIo1.Name = "chkSetIo1";
            this.chkSetIo1.Size = new System.Drawing.Size(15, 14);
            this.chkSetIo1.TabIndex = 334;
            this.chkSetIo1.UseVisualStyleBackColor = true;
            // 
            // chkSetIo0
            // 
            this.chkSetIo0.AutoSize = true;
            this.chkSetIo0.Location = new System.Drawing.Point(207, 111);
            this.chkSetIo0.Name = "chkSetIo0";
            this.chkSetIo0.Size = new System.Drawing.Size(15, 14);
            this.chkSetIo0.TabIndex = 333;
            this.chkSetIo0.UseVisualStyleBackColor = true;
            // 
            // cbxIoMode7
            // 
            this.cbxIoMode7.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxIoMode7.FormattingEnabled = true;
            this.cbxIoMode7.Items.AddRange(new object[] {
            "Input",
            "Input with Pull-Up",
            "Output",
            "Output, Open Drain"});
            this.cbxIoMode7.Location = new System.Drawing.Point(59, 303);
            this.cbxIoMode7.Name = "cbxIoMode7";
            this.cbxIoMode7.Size = new System.Drawing.Size(125, 21);
            this.cbxIoMode7.TabIndex = 331;
            this.cbxIoMode7.Tag = "7";
            // 
            // label52
            // 
            this.label52.Location = new System.Drawing.Point(19, 301);
            this.label52.Name = "label52";
            this.label52.Size = new System.Drawing.Size(38, 23);
            this.label52.TabIndex = 332;
            this.label52.Text = "8";
            this.label52.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cbxIoMode6
            // 
            this.cbxIoMode6.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxIoMode6.FormattingEnabled = true;
            this.cbxIoMode6.Items.AddRange(new object[] {
            "Input",
            "Input with Pull-Up",
            "Output",
            "Output, Open Drain"});
            this.cbxIoMode6.Location = new System.Drawing.Point(59, 275);
            this.cbxIoMode6.Name = "cbxIoMode6";
            this.cbxIoMode6.Size = new System.Drawing.Size(125, 21);
            this.cbxIoMode6.TabIndex = 329;
            this.cbxIoMode6.Tag = "6";
            // 
            // label53
            // 
            this.label53.Location = new System.Drawing.Point(19, 273);
            this.label53.Name = "label53";
            this.label53.Size = new System.Drawing.Size(38, 23);
            this.label53.TabIndex = 330;
            this.label53.Text = "7";
            this.label53.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cbxIoMode5
            // 
            this.cbxIoMode5.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxIoMode5.FormattingEnabled = true;
            this.cbxIoMode5.Items.AddRange(new object[] {
            "Input",
            "Input with Pull-Up",
            "Output",
            "Output, Open Drain"});
            this.cbxIoMode5.Location = new System.Drawing.Point(59, 247);
            this.cbxIoMode5.Name = "cbxIoMode5";
            this.cbxIoMode5.Size = new System.Drawing.Size(125, 21);
            this.cbxIoMode5.TabIndex = 327;
            this.cbxIoMode5.Tag = "5";
            // 
            // label54
            // 
            this.label54.Location = new System.Drawing.Point(19, 245);
            this.label54.Name = "label54";
            this.label54.Size = new System.Drawing.Size(38, 23);
            this.label54.TabIndex = 328;
            this.label54.Text = "6";
            this.label54.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cbxIoMode4
            // 
            this.cbxIoMode4.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxIoMode4.FormattingEnabled = true;
            this.cbxIoMode4.Items.AddRange(new object[] {
            "Input",
            "Input with Pull-Up",
            "Output",
            "Output, Open Drain"});
            this.cbxIoMode4.Location = new System.Drawing.Point(59, 219);
            this.cbxIoMode4.Name = "cbxIoMode4";
            this.cbxIoMode4.Size = new System.Drawing.Size(125, 21);
            this.cbxIoMode4.TabIndex = 325;
            this.cbxIoMode4.Tag = "4";
            // 
            // label55
            // 
            this.label55.Location = new System.Drawing.Point(19, 217);
            this.label55.Name = "label55";
            this.label55.Size = new System.Drawing.Size(38, 23);
            this.label55.TabIndex = 326;
            this.label55.Text = "5";
            this.label55.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cbxIoMode3
            // 
            this.cbxIoMode3.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxIoMode3.FormattingEnabled = true;
            this.cbxIoMode3.Items.AddRange(new object[] {
            "Input",
            "Input with Pull-Up",
            "Output",
            "Output, Open Drain"});
            this.cbxIoMode3.Location = new System.Drawing.Point(59, 191);
            this.cbxIoMode3.Name = "cbxIoMode3";
            this.cbxIoMode3.Size = new System.Drawing.Size(125, 21);
            this.cbxIoMode3.TabIndex = 323;
            this.cbxIoMode3.Tag = "3";
            // 
            // label56
            // 
            this.label56.Location = new System.Drawing.Point(19, 189);
            this.label56.Name = "label56";
            this.label56.Size = new System.Drawing.Size(38, 23);
            this.label56.TabIndex = 324;
            this.label56.Text = "4";
            this.label56.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cbxIoMode2
            // 
            this.cbxIoMode2.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxIoMode2.FormattingEnabled = true;
            this.cbxIoMode2.Items.AddRange(new object[] {
            "Input",
            "Input with Pull-Up",
            "Output",
            "Output, Open Drain"});
            this.cbxIoMode2.Location = new System.Drawing.Point(59, 163);
            this.cbxIoMode2.Name = "cbxIoMode2";
            this.cbxIoMode2.Size = new System.Drawing.Size(125, 21);
            this.cbxIoMode2.TabIndex = 321;
            this.cbxIoMode2.Tag = "2";
            // 
            // label57
            // 
            this.label57.Location = new System.Drawing.Point(19, 161);
            this.label57.Name = "label57";
            this.label57.Size = new System.Drawing.Size(38, 23);
            this.label57.TabIndex = 322;
            this.label57.Text = "3";
            this.label57.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cbxIoMode1
            // 
            this.cbxIoMode1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxIoMode1.FormattingEnabled = true;
            this.cbxIoMode1.Items.AddRange(new object[] {
            "Input",
            "Input with Pull-Up",
            "Output",
            "Output, Open Drain"});
            this.cbxIoMode1.Location = new System.Drawing.Point(59, 135);
            this.cbxIoMode1.Name = "cbxIoMode1";
            this.cbxIoMode1.Size = new System.Drawing.Size(125, 21);
            this.cbxIoMode1.TabIndex = 319;
            this.cbxIoMode1.Tag = "1";
            // 
            // label58
            // 
            this.label58.Location = new System.Drawing.Point(19, 133);
            this.label58.Name = "label58";
            this.label58.Size = new System.Drawing.Size(38, 23);
            this.label58.TabIndex = 320;
            this.label58.Text = "2";
            this.label58.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cbxIoMode0
            // 
            this.cbxIoMode0.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxIoMode0.FormattingEnabled = true;
            this.cbxIoMode0.Items.AddRange(new object[] {
            "Input",
            "Input with Pull-Up",
            "Output",
            "Output, Open Drain"});
            this.cbxIoMode0.Location = new System.Drawing.Point(59, 107);
            this.cbxIoMode0.Name = "cbxIoMode0";
            this.cbxIoMode0.Size = new System.Drawing.Size(125, 21);
            this.cbxIoMode0.TabIndex = 316;
            this.cbxIoMode0.Tag = "0";
            // 
            // label59
            // 
            this.label59.Location = new System.Drawing.Point(58, 72);
            this.label59.Name = "label59";
            this.label59.Size = new System.Drawing.Size(126, 23);
            this.label59.TabIndex = 318;
            this.label59.Text = "Mode";
            this.label59.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label60
            // 
            this.label60.Location = new System.Drawing.Point(19, 105);
            this.label60.Name = "label60";
            this.label60.Size = new System.Drawing.Size(38, 23);
            this.label60.TabIndex = 317;
            this.label60.Text = "1";
            this.label60.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tpgDispenser
            // 
            this.tpgDispenser.Controls.Add(this.tbDispenserType);
            this.tpgDispenser.Controls.Add(this.label17);
            this.tpgDispenser.Controls.Add(this.btnStopPayout);
            this.tpgDispenser.Controls.Add(this.btnPayOut);
            this.tpgDispenser.Controls.Add(this.nudNumberOfCards);
            this.tpgDispenser.Controls.Add(this.label13);
            this.tpgDispenser.Controls.Add(this.label14);
            this.tpgDispenser.Controls.Add(this.groupBox5);
            this.tpgDispenser.Controls.Add(this.tbRemainingCards);
            this.tpgDispenser.Controls.Add(this.label15);
            this.tpgDispenser.Controls.Add(this.tbPayoutStatus);
            this.tpgDispenser.Controls.Add(this.label16);
            this.tpgDispenser.Location = new System.Drawing.Point(4, 22);
            this.tpgDispenser.Name = "tpgDispenser";
            this.tpgDispenser.Size = new System.Drawing.Size(520, 433);
            this.tpgDispenser.TabIndex = 2;
            this.tpgDispenser.Text = "Dispenser";
            this.tpgDispenser.UseVisualStyleBackColor = true;
            // 
            // tbDispenserType
            // 
            this.tbDispenserType.Location = new System.Drawing.Point(160, 38);
            this.tbDispenserType.Name = "tbDispenserType";
            this.tbDispenserType.ReadOnly = true;
            this.tbDispenserType.Size = new System.Drawing.Size(80, 20);
            this.tbDispenserType.TabIndex = 245;
            // 
            // label17
            // 
            this.label17.Location = new System.Drawing.Point(18, 41);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(136, 22);
            this.label17.TabIndex = 244;
            this.label17.Text = "Current Type:";
            // 
            // btnStopPayout
            // 
            this.btnStopPayout.Location = new System.Drawing.Point(260, 130);
            this.btnStopPayout.Name = "btnStopPayout";
            this.btnStopPayout.Size = new System.Drawing.Size(132, 29);
            this.btnStopPayout.TabIndex = 243;
            this.btnStopPayout.Text = "Stop Payout";
            this.btnStopPayout.Click += new System.EventHandler(this.btnStopPayout_Click);
            // 
            // btnPayOut
            // 
            this.btnPayOut.Location = new System.Drawing.Point(260, 79);
            this.btnPayOut.Name = "btnPayOut";
            this.btnPayOut.Size = new System.Drawing.Size(132, 29);
            this.btnPayOut.TabIndex = 242;
            this.btnPayOut.Text = "Pay out";
            this.btnPayOut.Click += new System.EventHandler(this.btnPayOut_Click);
            // 
            // nudNumberOfCards
            // 
            this.nudNumberOfCards.Enabled = false;
            this.nudNumberOfCards.Location = new System.Drawing.Point(160, 83);
            this.nudNumberOfCards.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.nudNumberOfCards.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudNumberOfCards.Name = "nudNumberOfCards";
            this.nudNumberOfCards.Size = new System.Drawing.Size(80, 20);
            this.nudNumberOfCards.TabIndex = 241;
            this.nudNumberOfCards.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.nudNumberOfCards.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // label13
            // 
            this.label13.Location = new System.Drawing.Point(18, 85);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(136, 22);
            this.label13.TabIndex = 240;
            this.label13.Text = "Number of cards:";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(18, 187);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(69, 13);
            this.label14.TabIndex = 239;
            this.label14.Text = "Polled Status";
            // 
            // groupBox5
            // 
            this.groupBox5.Location = new System.Drawing.Point(7, 188);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Size = new System.Drawing.Size(505, 8);
            this.groupBox5.TabIndex = 238;
            this.groupBox5.TabStop = false;
            // 
            // tbRemainingCards
            // 
            this.tbRemainingCards.Location = new System.Drawing.Point(160, 254);
            this.tbRemainingCards.Name = "tbRemainingCards";
            this.tbRemainingCards.ReadOnly = true;
            this.tbRemainingCards.Size = new System.Drawing.Size(80, 20);
            this.tbRemainingCards.TabIndex = 237;
            this.tbRemainingCards.TabStop = false;
            this.tbRemainingCards.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label15
            // 
            this.label15.Location = new System.Drawing.Point(18, 254);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(136, 22);
            this.label15.TabIndex = 236;
            this.label15.Text = "Remaining cards";
            // 
            // tbPayoutStatus
            // 
            this.tbPayoutStatus.Location = new System.Drawing.Point(160, 226);
            this.tbPayoutStatus.Name = "tbPayoutStatus";
            this.tbPayoutStatus.ReadOnly = true;
            this.tbPayoutStatus.Size = new System.Drawing.Size(297, 20);
            this.tbPayoutStatus.TabIndex = 235;
            this.tbPayoutStatus.TabStop = false;
            // 
            // label16
            // 
            this.label16.Location = new System.Drawing.Point(18, 226);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(136, 22);
            this.label16.TabIndex = 234;
            this.label16.Text = "Status";
            // 
            // tbFeatures
            // 
            this.tbFeatures.Location = new System.Drawing.Point(116, 102);
            this.tbFeatures.Name = "tbFeatures";
            this.tbFeatures.ReadOnly = true;
            this.tbFeatures.Size = new System.Drawing.Size(379, 20);
            this.tbFeatures.TabIndex = 219;
            this.tbFeatures.TabStop = false;
            // 
            // label18
            // 
            this.label18.Location = new System.Drawing.Point(24, 105);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(100, 22);
            this.label18.TabIndex = 218;
            this.label18.Text = "Features";
            // 
            // tbIoPortUsage
            // 
            this.tbIoPortUsage.Location = new System.Drawing.Point(116, 74);
            this.tbIoPortUsage.Name = "tbIoPortUsage";
            this.tbIoPortUsage.ReadOnly = true;
            this.tbIoPortUsage.Size = new System.Drawing.Size(129, 20);
            this.tbIoPortUsage.TabIndex = 221;
            this.tbIoPortUsage.TabStop = false;
            // 
            // label47
            // 
            this.label47.Location = new System.Drawing.Point(23, 77);
            this.label47.Name = "label47";
            this.label47.Size = new System.Drawing.Size(100, 22);
            this.label47.TabIndex = 220;
            this.label47.Text = "IO Port";
            // 
            // PeripheralForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(529, 663);
            this.Controls.Add(this.tbIoPortUsage);
            this.Controls.Add(this.label47);
            this.Controls.Add(this.tbFeatures);
            this.Controls.Add(this.label18);
            this.Controls.Add(this.tclVariants);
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
            this.Name = "PeripheralForm";
            this.Text = "Dongle (Periperal Device)";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.PeripheralForm_FormClosing);
            this.Load += new System.EventHandler(this.PeripheralForm_Load);
            this.VisibleChanged += new System.EventHandler(this.PeripheralForm_VisibleChanged);
            this.ssPay.ResumeLayout(false);
            this.ssPay.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudPollingRate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudDuration)).EndInit();
            this.tclVariants.ResumeLayout(false);
            this.tpgCommon.ResumeLayout(false);
            this.tpgCommon.PerformLayout();
            this.tpgExtended1.ResumeLayout(false);
            this.tpgExtended1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudFlashPeriod)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudFlashOn7)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudFlashOn6)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudFlashOn5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudFlashOn4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudFlashOn3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudFlashOn2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudFlashOn1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudFlashOn0)).EndInit();
            this.tpgExtended2.ResumeLayout(false);
            this.tpgExtended2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudLbDebounce7)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudLbDebounce6)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudLbDebounce5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudLbDebounce4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudLbDebounce3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudLbDebounce2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudLbDebounce1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudLbDebounce0)).EndInit();
            this.tpgDispenser.ResumeLayout(false);
            this.tpgDispenser.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudNumberOfCards)).EndInit();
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
        private System.Windows.Forms.Label label202;
        private System.Windows.Forms.NumericUpDown nudPollingRate;
        private System.Windows.Forms.Label label201;
        private System.Windows.Forms.Button btnPoll;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox tbEscrowSwitch;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox tbEscrowFlaps;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox tbAntiPinStatus;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox tbAntiPinSetup;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button btnMotorReject;
        private System.Windows.Forms.Button btnCollectCoins;
        private System.Windows.Forms.Button btnReturnCoins;
        private System.Windows.Forms.NumericUpDown nudDuration;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.ComboBox cbxAntiPinSetting;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox tbMotorRejectSwitch;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TabControl tclVariants;
        private System.Windows.Forms.TabPage tpgCommon;
        private System.Windows.Forms.TabPage tpgExtended1;
        private System.Windows.Forms.TextBox tbFeatures;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.GroupBox groupBox6;
        private System.Windows.Forms.Label label36;
        private System.Windows.Forms.GroupBox groupBox7;
        private System.Windows.Forms.TabPage tpgDispenser;
        private System.Windows.Forms.TextBox tbDispenserType;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Button btnStopPayout;
        private System.Windows.Forms.Button btnPayOut;
        private System.Windows.Forms.NumericUpDown nudNumberOfCards;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.GroupBox groupBox5;
        private System.Windows.Forms.TextBox tbRemainingCards;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.TextBox tbPayoutStatus;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Label label24;
        private System.Windows.Forms.TextBox tbxSwitch7;
        private System.Windows.Forms.Label label25;
        private System.Windows.Forms.TextBox tbxSwitch6;
        private System.Windows.Forms.Label label26;
        private System.Windows.Forms.TextBox tbxSwitch5;
        private System.Windows.Forms.Label label27;
        private System.Windows.Forms.TextBox tbxSwitch4;
        private System.Windows.Forms.Label label23;
        private System.Windows.Forms.TextBox tbxSwitch3;
        private System.Windows.Forms.Label label22;
        private System.Windows.Forms.TextBox tbxSwitch2;
        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.TextBox tbxSwitch1;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.TextBox tbxSwitch0;
        private System.Windows.Forms.ComboBox cbxLedState7;
        private System.Windows.Forms.Label label39;
        private System.Windows.Forms.NumericUpDown nudFlashOn7;
        private System.Windows.Forms.Label label40;
        private System.Windows.Forms.ComboBox cbxLedState6;
        private System.Windows.Forms.Label label41;
        private System.Windows.Forms.NumericUpDown nudFlashOn6;
        private System.Windows.Forms.Label label42;
        private System.Windows.Forms.ComboBox cbxLedState5;
        private System.Windows.Forms.Label label43;
        private System.Windows.Forms.NumericUpDown nudFlashOn5;
        private System.Windows.Forms.Label label44;
        private System.Windows.Forms.ComboBox cbxLedState4;
        private System.Windows.Forms.Label label45;
        private System.Windows.Forms.NumericUpDown nudFlashOn4;
        private System.Windows.Forms.Label label46;
        private System.Windows.Forms.ComboBox cbxLedState3;
        private System.Windows.Forms.Label label37;
        private System.Windows.Forms.NumericUpDown nudFlashOn3;
        private System.Windows.Forms.Label label38;
        private System.Windows.Forms.ComboBox cbxLedState2;
        private System.Windows.Forms.Label label34;
        private System.Windows.Forms.NumericUpDown nudFlashOn2;
        private System.Windows.Forms.Label label35;
        private System.Windows.Forms.ComboBox cbxLedState1;
        private System.Windows.Forms.Label label32;
        private System.Windows.Forms.NumericUpDown nudFlashOn1;
        private System.Windows.Forms.Label label33;
        private System.Windows.Forms.ComboBox cbxLedState0;
        private System.Windows.Forms.Label label31;
        private System.Windows.Forms.Label label30;
        private System.Windows.Forms.Label label29;
        private System.Windows.Forms.NumericUpDown nudFlashOn0;
        private System.Windows.Forms.Label label28;
        private System.Windows.Forms.TextBox tbIoPortUsage;
        private System.Windows.Forms.Label label47;
        private System.Windows.Forms.Button btnSetSyncFlash;
        private System.Windows.Forms.Label label50;
        private System.Windows.Forms.NumericUpDown nudFlashPeriod;
        private System.Windows.Forms.Label label49;
        private System.Windows.Forms.CheckBox chkSetSyncFlash7;
        private System.Windows.Forms.CheckBox chkSetSyncFlash6;
        private System.Windows.Forms.CheckBox chkSetSyncFlash5;
        private System.Windows.Forms.CheckBox chkSetSyncFlash4;
        private System.Windows.Forms.CheckBox chkSetSyncFlash3;
        private System.Windows.Forms.CheckBox chkSetSyncFlash2;
        private System.Windows.Forms.CheckBox chkSetSyncFlash1;
        private System.Windows.Forms.CheckBox chkSetSyncFlash0;
        private System.Windows.Forms.Label label48;
        private System.Windows.Forms.ComboBox cbxRelayState;
        private System.Windows.Forms.TabPage tpgExtended2;
        private System.Windows.Forms.Label label62;
        private System.Windows.Forms.GroupBox groupBox8;
        private System.Windows.Forms.TextBox tbxGetIo7;
        private System.Windows.Forms.TextBox tbxGetIo6;
        private System.Windows.Forms.TextBox tbxGetIo5;
        private System.Windows.Forms.TextBox tbxGetIo4;
        private System.Windows.Forms.Label label61;
        private System.Windows.Forms.TextBox tbxGetIo3;
        private System.Windows.Forms.TextBox tbxGetIo2;
        private System.Windows.Forms.TextBox tbxGetIo1;
        private System.Windows.Forms.TextBox tbxGetIo0;
        private System.Windows.Forms.Label label51;
        private System.Windows.Forms.CheckBox chkSetIo7;
        private System.Windows.Forms.CheckBox chkSetIo6;
        private System.Windows.Forms.CheckBox chkSetIo5;
        private System.Windows.Forms.CheckBox chkSetIo4;
        private System.Windows.Forms.CheckBox chkSetIo3;
        private System.Windows.Forms.CheckBox chkSetIo2;
        private System.Windows.Forms.CheckBox chkSetIo1;
        private System.Windows.Forms.CheckBox chkSetIo0;
        private System.Windows.Forms.ComboBox cbxIoMode7;
        private System.Windows.Forms.Label label52;
        private System.Windows.Forms.ComboBox cbxIoMode6;
        private System.Windows.Forms.Label label53;
        private System.Windows.Forms.ComboBox cbxIoMode5;
        private System.Windows.Forms.Label label54;
        private System.Windows.Forms.ComboBox cbxIoMode4;
        private System.Windows.Forms.Label label55;
        private System.Windows.Forms.ComboBox cbxIoMode3;
        private System.Windows.Forms.Label label56;
        private System.Windows.Forms.ComboBox cbxIoMode2;
        private System.Windows.Forms.Label label57;
        private System.Windows.Forms.ComboBox cbxIoMode1;
        private System.Windows.Forms.Label label58;
        private System.Windows.Forms.ComboBox cbxIoMode0;
        private System.Windows.Forms.Label label59;
        private System.Windows.Forms.Label label60;
        private System.Windows.Forms.TextBox tbxLbCovered7;
        private System.Windows.Forms.TextBox tbxLbCovered6;
        private System.Windows.Forms.TextBox tbxLbCovered5;
        private System.Windows.Forms.TextBox tbxLbCovered4;
        private System.Windows.Forms.Label label64;
        private System.Windows.Forms.TextBox tbxLbCovered3;
        private System.Windows.Forms.TextBox tbxLbCovered2;
        private System.Windows.Forms.TextBox tbxLbCovered1;
        private System.Windows.Forms.TextBox tbxLbCovered0;
        private System.Windows.Forms.Label label63;
        private System.Windows.Forms.Button btnSetupIos;
        private System.Windows.Forms.NumericUpDown nudLbDebounce7;
        private System.Windows.Forms.NumericUpDown nudLbDebounce6;
        private System.Windows.Forms.NumericUpDown nudLbDebounce5;
        private System.Windows.Forms.NumericUpDown nudLbDebounce4;
        private System.Windows.Forms.NumericUpDown nudLbDebounce3;
        private System.Windows.Forms.NumericUpDown nudLbDebounce2;
        private System.Windows.Forms.NumericUpDown nudLbDebounce1;
        private System.Windows.Forms.NumericUpDown nudLbDebounce0;
        private System.Windows.Forms.Button btnClearlightBarriers;
    }
}
