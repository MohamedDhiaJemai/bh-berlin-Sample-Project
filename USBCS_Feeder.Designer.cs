namespace CcTalkDevices
{
    partial class FeederForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FeederForm));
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
            this.label4 = new System.Windows.Forms.Label();
            this.tbFeederStatus = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.tbFeederStatusFlags = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.tbFeederErrorFlags = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.tbCapStatus = new System.Windows.Forms.TextBox();
            this.btnMotorReject = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label7 = new System.Windows.Forms.Label();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.btnCapControl = new System.Windows.Forms.Button();
            this.cbxCapCommand = new System.Windows.Forms.ComboBox();
            this.btnSolenoidOn = new System.Windows.Forms.Button();
            this.btnEjectCoins = new System.Windows.Forms.Button();
            this.label6 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.nudNumberOfCoins = new System.Windows.Forms.NumericUpDown();
            this.btnForwardMove = new System.Windows.Forms.Button();
            this.chkInhibit = new System.Windows.Forms.CheckBox();
            this.btnReverseMove = new System.Windows.Forms.Button();
            this.btnSolenoidOff = new System.Windows.Forms.Button();
            this.chkSynchronise = new System.Windows.Forms.CheckBox();
            this.ssPay.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudNumberOfCoins)).BeginInit();
            this.SuspendLayout();
            // 
            // btnRead
            // 
            this.btnRead.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnRead.Location = new System.Drawing.Point(133, 511);
            this.btnRead.Name = "btnRead";
            this.btnRead.Size = new System.Drawing.Size(132, 29);
            this.btnRead.TabIndex = 20;
            this.btnRead.Text = "Read Feeder";
            this.btnRead.Click += new System.EventHandler(this.btnRead_Click);
            // 
            // btnOpenClose
            // 
            this.btnOpenClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnOpenClose.Location = new System.Drawing.Point(1, 511);
            this.btnOpenClose.Name = "btnOpenClose";
            this.btnOpenClose.Size = new System.Drawing.Size(132, 29);
            this.btnOpenClose.TabIndex = 19;
            this.btnOpenClose.Text = "Open Feeder";
            this.btnOpenClose.Click += new System.EventHandler(this.btnOpenClose_Click);
            // 
            // btnQuit
            // 
            this.btnQuit.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnQuit.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnQuit.Location = new System.Drawing.Point(397, 511);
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
            this.ssPay.Location = new System.Drawing.Point(0, 541);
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
            this.sbLastPoll.Size = new System.Drawing.Size(200, 25);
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
            this.btnPoll.Location = new System.Drawing.Point(265, 511);
            this.btnPoll.Name = "btnPoll";
            this.btnPoll.Size = new System.Drawing.Size(132, 29);
            this.btnPoll.TabIndex = 21;
            this.btnPoll.Text = "Start Polling";
            this.btnPoll.Click += new System.EventHandler(this.btnPoll_Click);
            // 
            // label4
            // 
            this.label4.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.label4.Location = new System.Drawing.Point(23, 384);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(148, 22);
            this.label4.TabIndex = 201;
            this.label4.Text = "Feeder Status";
            // 
            // tbFeederStatus
            // 
            this.tbFeederStatus.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.tbFeederStatus.Location = new System.Drawing.Point(177, 381);
            this.tbFeederStatus.Name = "tbFeederStatus";
            this.tbFeederStatus.ReadOnly = true;
            this.tbFeederStatus.Size = new System.Drawing.Size(319, 20);
            this.tbFeederStatus.TabIndex = 202;
            this.tbFeederStatus.TabStop = false;
            // 
            // label1
            // 
            this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.label1.Location = new System.Drawing.Point(23, 412);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(148, 22);
            this.label1.TabIndex = 203;
            this.label1.Text = "Feeder Status Flags";
            // 
            // tbFeederStatusFlags
            // 
            this.tbFeederStatusFlags.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.tbFeederStatusFlags.Location = new System.Drawing.Point(177, 409);
            this.tbFeederStatusFlags.Name = "tbFeederStatusFlags";
            this.tbFeederStatusFlags.ReadOnly = true;
            this.tbFeederStatusFlags.Size = new System.Drawing.Size(319, 20);
            this.tbFeederStatusFlags.TabIndex = 204;
            this.tbFeederStatusFlags.TabStop = false;
            // 
            // label2
            // 
            this.label2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.label2.Location = new System.Drawing.Point(23, 440);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(148, 22);
            this.label2.TabIndex = 205;
            this.label2.Text = "Feeder Error Flags";
            // 
            // tbFeederErrorFlags
            // 
            this.tbFeederErrorFlags.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.tbFeederErrorFlags.Location = new System.Drawing.Point(177, 437);
            this.tbFeederErrorFlags.Name = "tbFeederErrorFlags";
            this.tbFeederErrorFlags.ReadOnly = true;
            this.tbFeederErrorFlags.Size = new System.Drawing.Size(319, 20);
            this.tbFeederErrorFlags.TabIndex = 206;
            this.tbFeederErrorFlags.TabStop = false;
            // 
            // label3
            // 
            this.label3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.label3.Location = new System.Drawing.Point(23, 468);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(148, 22);
            this.label3.TabIndex = 207;
            this.label3.Text = "Cap Status";
            // 
            // tbCapStatus
            // 
            this.tbCapStatus.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.tbCapStatus.Location = new System.Drawing.Point(177, 465);
            this.tbCapStatus.Name = "tbCapStatus";
            this.tbCapStatus.ReadOnly = true;
            this.tbCapStatus.Size = new System.Drawing.Size(319, 20);
            this.tbCapStatus.TabIndex = 208;
            this.tbCapStatus.TabStop = false;
            // 
            // btnMotorReject
            // 
            this.btnMotorReject.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnMotorReject.Location = new System.Drawing.Point(364, 301);
            this.btnMotorReject.Name = "btnMotorReject";
            this.btnMotorReject.Size = new System.Drawing.Size(132, 29);
            this.btnMotorReject.TabIndex = 211;
            this.btnMotorReject.Text = "Start Motor Reject";
            this.btnMotorReject.Click += new System.EventHandler(this.btnMotorReject_Click);
            // 
            // label5
            // 
            this.label5.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(23, 349);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(69, 13);
            this.label5.TabIndex = 213;
            this.label5.Text = "Polled Status";
            // 
            // groupBox1
            // 
            this.groupBox1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.groupBox1.Location = new System.Drawing.Point(12, 350);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(505, 8);
            this.groupBox1.TabIndex = 212;
            this.groupBox1.TabStop = false;
            // 
            // label7
            // 
            this.label7.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(23, 219);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(98, 13);
            this.label7.TabIndex = 215;
            this.label7.Text = "Auxiliary Equipment";
            // 
            // groupBox3
            // 
            this.groupBox3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.groupBox3.Location = new System.Drawing.Point(12, 227);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(505, 2);
            this.groupBox3.TabIndex = 214;
            this.groupBox3.TabStop = false;
            // 
            // btnCapControl
            // 
            this.btnCapControl.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnCapControl.Location = new System.Drawing.Point(39, 257);
            this.btnCapControl.Name = "btnCapControl";
            this.btnCapControl.Size = new System.Drawing.Size(132, 29);
            this.btnCapControl.TabIndex = 216;
            this.btnCapControl.Text = "Cap Control";
            this.btnCapControl.Click += new System.EventHandler(this.btnCapControl_Click);
            // 
            // cbxCapCommand
            // 
            this.cbxCapCommand.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.cbxCapCommand.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbxCapCommand.FormattingEnabled = true;
            this.cbxCapCommand.Items.AddRange(new object[] {
            "Open",
            "Close",
            "Clean",
            "Find Position",
            "Reset"});
            this.cbxCapCommand.Location = new System.Drawing.Point(179, 260);
            this.cbxCapCommand.Name = "cbxCapCommand";
            this.cbxCapCommand.Size = new System.Drawing.Size(132, 21);
            this.cbxCapCommand.TabIndex = 217;
            // 
            // btnSolenoidOn
            // 
            this.btnSolenoidOn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnSolenoidOn.Location = new System.Drawing.Point(39, 301);
            this.btnSolenoidOn.Name = "btnSolenoidOn";
            this.btnSolenoidOn.Size = new System.Drawing.Size(132, 29);
            this.btnSolenoidOn.TabIndex = 218;
            this.btnSolenoidOn.Text = "Solenoid On";
            this.btnSolenoidOn.Click += new System.EventHandler(this.btnSolenoidOn_Click);
            // 
            // btnEjectCoins
            // 
            this.btnEjectCoins.Location = new System.Drawing.Point(39, 123);
            this.btnEjectCoins.Name = "btnEjectCoins";
            this.btnEjectCoins.Size = new System.Drawing.Size(132, 29);
            this.btnEjectCoins.TabIndex = 220;
            this.btnEjectCoins.Text = "Eject Coins";
            this.btnEjectCoins.Click += new System.EventHandler(this.btnEjectCoins_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(23, 94);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(40, 13);
            this.label6.TabIndex = 222;
            this.label6.Text = "Feeder";
            // 
            // groupBox2
            // 
            this.groupBox2.Location = new System.Drawing.Point(12, 102);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(505, 2);
            this.groupBox2.TabIndex = 221;
            this.groupBox2.TabStop = false;
            // 
            // nudNumberOfCoins
            // 
            this.nudNumberOfCoins.Enabled = false;
            this.nudNumberOfCoins.Location = new System.Drawing.Point(179, 127);
            this.nudNumberOfCoins.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.nudNumberOfCoins.Name = "nudNumberOfCoins";
            this.nudNumberOfCoins.Size = new System.Drawing.Size(80, 20);
            this.nudNumberOfCoins.TabIndex = 224;
            this.nudNumberOfCoins.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.nudNumberOfCoins.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // btnForwardMove
            // 
            this.btnForwardMove.Location = new System.Drawing.Point(39, 172);
            this.btnForwardMove.Name = "btnForwardMove";
            this.btnForwardMove.Size = new System.Drawing.Size(132, 29);
            this.btnForwardMove.TabIndex = 226;
            this.btnForwardMove.Text = "Forward Move";
            this.btnForwardMove.Click += new System.EventHandler(this.btnForwardMove_Click);
            // 
            // chkInhibit
            // 
            this.chkInhibit.AutoSize = true;
            this.chkInhibit.Location = new System.Drawing.Point(364, 177);
            this.chkInhibit.Name = "chkInhibit";
            this.chkInhibit.Size = new System.Drawing.Size(101, 17);
            this.chkInhibit.TabIndex = 228;
            this.chkInhibit.Text = "Feeder disabled";
            this.chkInhibit.UseVisualStyleBackColor = true;
            this.chkInhibit.Visible = false;
            this.chkInhibit.CheckedChanged += new System.EventHandler(this.chkInhibit_CheckedChanged);
            // 
            // btnReverseMove
            // 
            this.btnReverseMove.Location = new System.Drawing.Point(179, 172);
            this.btnReverseMove.Name = "btnReverseMove";
            this.btnReverseMove.Size = new System.Drawing.Size(132, 29);
            this.btnReverseMove.TabIndex = 229;
            this.btnReverseMove.Text = "Reverse Move";
            this.btnReverseMove.Click += new System.EventHandler(this.btnReverseMove_Click);
            // 
            // btnSolenoidOff
            // 
            this.btnSolenoidOff.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnSolenoidOff.Location = new System.Drawing.Point(179, 301);
            this.btnSolenoidOff.Name = "btnSolenoidOff";
            this.btnSolenoidOff.Size = new System.Drawing.Size(132, 29);
            this.btnSolenoidOff.TabIndex = 230;
            this.btnSolenoidOff.Text = "Solenoid Off";
            this.btnSolenoidOff.Click += new System.EventHandler(this.btnSolenoidOff_Click);
            // 
            // chkSynchronise
            // 
            this.chkSynchronise.Location = new System.Drawing.Point(364, 110);
            this.chkSynchronise.Name = "chkSynchronise";
            this.chkSynchronise.Size = new System.Drawing.Size(153, 59);
            this.chkSynchronise.TabIndex = 231;
            this.chkSynchronise.Text = "Synchronise with Coin Acceptor";
            this.chkSynchronise.UseVisualStyleBackColor = true;
            this.chkSynchronise.CheckedChanged += new System.EventHandler(this.chkSynchronise_CheckedChanged);
            // 
            // FeederForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(529, 571);
            this.Controls.Add(this.chkSynchronise);
            this.Controls.Add(this.btnSolenoidOff);
            this.Controls.Add(this.btnReverseMove);
            this.Controls.Add(this.chkInhibit);
            this.Controls.Add(this.btnForwardMove);
            this.Controls.Add(this.nudNumberOfCoins);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.btnEjectCoins);
            this.Controls.Add(this.btnSolenoidOn);
            this.Controls.Add(this.cbxCapCommand);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.btnCapControl);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.btnMotorReject);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.tbCapStatus);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.tbFeederErrorFlags);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.tbFeederStatusFlags);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.tbFeederStatus);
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
            this.Name = "FeederForm";
            this.Text = "Coin Feeder";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FeederForm_FormClosing);
            this.Load += new System.EventHandler(this.FeederForm_Load);
            this.VisibleChanged += new System.EventHandler(this.FeederForm_VisibleChanged);
            this.ssPay.ResumeLayout(false);
            this.ssPay.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudNumberOfCoins)).EndInit();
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
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox tbFeederStatus;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox tbFeederStatusFlags;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox tbFeederErrorFlags;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox tbCapStatus;
        private System.Windows.Forms.Button btnMotorReject;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Button btnCapControl;
        private System.Windows.Forms.ComboBox cbxCapCommand;
        private System.Windows.Forms.Button btnSolenoidOn;
        private System.Windows.Forms.Button btnEjectCoins;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.NumericUpDown nudNumberOfCoins;
        private System.Windows.Forms.Button btnForwardMove;
        private System.Windows.Forms.CheckBox chkInhibit;
        private System.Windows.Forms.Button btnReverseMove;
        private System.Windows.Forms.Button btnSolenoidOff;
        private System.Windows.Forms.CheckBox chkSynchronise;
    }
}
