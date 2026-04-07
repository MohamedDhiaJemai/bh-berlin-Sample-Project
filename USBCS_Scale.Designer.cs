namespace CcTalkDevices
{
    partial class ScaleForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ScaleForm));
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
            this.tbCoinCount = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.tbCurrency07 = new System.Windows.Forms.TextBox();
            this.label008 = new System.Windows.Forms.Label();
            this.tbValue07 = new System.Windows.Forms.TextBox();
            this.tbCurrency06 = new System.Windows.Forms.TextBox();
            this.label007 = new System.Windows.Forms.Label();
            this.tbValue06 = new System.Windows.Forms.TextBox();
            this.tbCurrency05 = new System.Windows.Forms.TextBox();
            this.label006 = new System.Windows.Forms.Label();
            this.tbValue05 = new System.Windows.Forms.TextBox();
            this.tbCurrency04 = new System.Windows.Forms.TextBox();
            this.label005 = new System.Windows.Forms.Label();
            this.tbValue04 = new System.Windows.Forms.TextBox();
            this.tbCurrency03 = new System.Windows.Forms.TextBox();
            this.label004 = new System.Windows.Forms.Label();
            this.tbValue03 = new System.Windows.Forms.TextBox();
            this.tbCurrency02 = new System.Windows.Forms.TextBox();
            this.label003 = new System.Windows.Forms.Label();
            this.tbValue02 = new System.Windows.Forms.TextBox();
            this.tbCurrency01 = new System.Windows.Forms.TextBox();
            this.label002 = new System.Windows.Forms.Label();
            this.tbValue01 = new System.Windows.Forms.TextBox();
            this.label022 = new System.Windows.Forms.Label();
            this.tbCurrency00 = new System.Windows.Forms.TextBox();
            this.label021 = new System.Windows.Forms.Label();
            this.label001 = new System.Windows.Forms.Label();
            this.label020 = new System.Windows.Forms.Label();
            this.tbValue00 = new System.Windows.Forms.TextBox();
            this.tbCurrency15 = new System.Windows.Forms.TextBox();
            this.label016 = new System.Windows.Forms.Label();
            this.tbValue15 = new System.Windows.Forms.TextBox();
            this.tbCurrency14 = new System.Windows.Forms.TextBox();
            this.label015 = new System.Windows.Forms.Label();
            this.tbValue14 = new System.Windows.Forms.TextBox();
            this.tbCurrency13 = new System.Windows.Forms.TextBox();
            this.label014 = new System.Windows.Forms.Label();
            this.tbValue13 = new System.Windows.Forms.TextBox();
            this.tbCurrency12 = new System.Windows.Forms.TextBox();
            this.label013 = new System.Windows.Forms.Label();
            this.tbValue12 = new System.Windows.Forms.TextBox();
            this.tbCurrency11 = new System.Windows.Forms.TextBox();
            this.label012 = new System.Windows.Forms.Label();
            this.tbValue11 = new System.Windows.Forms.TextBox();
            this.tbCurrency10 = new System.Windows.Forms.TextBox();
            this.label011 = new System.Windows.Forms.Label();
            this.tbValue10 = new System.Windows.Forms.TextBox();
            this.tbCurrency09 = new System.Windows.Forms.TextBox();
            this.label010 = new System.Windows.Forms.Label();
            this.tbValue09 = new System.Windows.Forms.TextBox();
            this.label122 = new System.Windows.Forms.Label();
            this.tbCurrency08 = new System.Windows.Forms.TextBox();
            this.label121 = new System.Windows.Forms.Label();
            this.label009 = new System.Windows.Forms.Label();
            this.label120 = new System.Windows.Forms.Label();
            this.tbValue08 = new System.Windows.Forms.TextBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label2 = new System.Windows.Forms.Label();
            this.nudActiveCoin = new System.Windows.Forms.NumericUpDown();
            this.tbWeight = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.btnSetTara = new System.Windows.Forms.Button();
            this.ssPay.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudActiveCoin)).BeginInit();
            this.SuspendLayout();
            // 
            // btnRead
            // 
            this.btnRead.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnRead.Location = new System.Drawing.Point(133, 516);
            this.btnRead.Name = "btnRead";
            this.btnRead.Size = new System.Drawing.Size(132, 29);
            this.btnRead.TabIndex = 20;
            this.btnRead.Text = "Read Scale";
            this.btnRead.Click += new System.EventHandler(this.btnRead_Click);
            // 
            // btnOpenClose
            // 
            this.btnOpenClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnOpenClose.Location = new System.Drawing.Point(1, 516);
            this.btnOpenClose.Name = "btnOpenClose";
            this.btnOpenClose.Size = new System.Drawing.Size(132, 29);
            this.btnOpenClose.TabIndex = 19;
            this.btnOpenClose.Text = "Open Scale";
            this.btnOpenClose.Click += new System.EventHandler(this.btnOpenClose_Click);
            // 
            // btnQuit
            // 
            this.btnQuit.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnQuit.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnQuit.Location = new System.Drawing.Point(397, 516);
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
            this.ssPay.Location = new System.Drawing.Point(0, 546);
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
            this.btnPoll.Location = new System.Drawing.Point(265, 516);
            this.btnPoll.Name = "btnPoll";
            this.btnPoll.Size = new System.Drawing.Size(132, 29);
            this.btnPoll.TabIndex = 21;
            this.btnPoll.Text = "Start Polling";
            this.btnPoll.Click += new System.EventHandler(this.btnPoll_Click);
            // 
            // tbCoinCount
            // 
            this.tbCoinCount.Location = new System.Drawing.Point(436, 381);
            this.tbCoinCount.Name = "tbCoinCount";
            this.tbCoinCount.ReadOnly = true;
            this.tbCoinCount.Size = new System.Drawing.Size(60, 20);
            this.tbCoinCount.TabIndex = 206;
            this.tbCoinCount.TabStop = false;
            this.tbCoinCount.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label1
            // 
            this.label1.Location = new System.Drawing.Point(336, 384);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(94, 22);
            this.label1.TabIndex = 205;
            this.label1.Text = "Coin Count";
            // 
            // tbCurrency07
            // 
            this.tbCurrency07.Location = new System.Drawing.Point(185, 320);
            this.tbCurrency07.Name = "tbCurrency07";
            this.tbCurrency07.ReadOnly = true;
            this.tbCurrency07.Size = new System.Drawing.Size(60, 20);
            this.tbCurrency07.TabIndex = 233;
            this.tbCurrency07.TabStop = false;
            this.tbCurrency07.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label008
            // 
            this.label008.Location = new System.Drawing.Point(34, 320);
            this.label008.Name = "label008";
            this.label008.Size = new System.Drawing.Size(48, 22);
            this.label008.TabIndex = 232;
            this.label008.Text = "8";
            this.label008.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tbValue07
            // 
            this.tbValue07.Location = new System.Drawing.Point(88, 320);
            this.tbValue07.Name = "tbValue07";
            this.tbValue07.ReadOnly = true;
            this.tbValue07.Size = new System.Drawing.Size(91, 20);
            this.tbValue07.TabIndex = 231;
            this.tbValue07.TabStop = false;
            this.tbValue07.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // tbCurrency06
            // 
            this.tbCurrency06.Location = new System.Drawing.Point(185, 292);
            this.tbCurrency06.Name = "tbCurrency06";
            this.tbCurrency06.ReadOnly = true;
            this.tbCurrency06.Size = new System.Drawing.Size(60, 20);
            this.tbCurrency06.TabIndex = 230;
            this.tbCurrency06.TabStop = false;
            this.tbCurrency06.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label007
            // 
            this.label007.Location = new System.Drawing.Point(34, 292);
            this.label007.Name = "label007";
            this.label007.Size = new System.Drawing.Size(48, 22);
            this.label007.TabIndex = 229;
            this.label007.Text = "7";
            this.label007.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tbValue06
            // 
            this.tbValue06.Location = new System.Drawing.Point(88, 292);
            this.tbValue06.Name = "tbValue06";
            this.tbValue06.ReadOnly = true;
            this.tbValue06.Size = new System.Drawing.Size(91, 20);
            this.tbValue06.TabIndex = 228;
            this.tbValue06.TabStop = false;
            this.tbValue06.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // tbCurrency05
            // 
            this.tbCurrency05.Location = new System.Drawing.Point(185, 264);
            this.tbCurrency05.Name = "tbCurrency05";
            this.tbCurrency05.ReadOnly = true;
            this.tbCurrency05.Size = new System.Drawing.Size(60, 20);
            this.tbCurrency05.TabIndex = 227;
            this.tbCurrency05.TabStop = false;
            this.tbCurrency05.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label006
            // 
            this.label006.Location = new System.Drawing.Point(34, 264);
            this.label006.Name = "label006";
            this.label006.Size = new System.Drawing.Size(48, 22);
            this.label006.TabIndex = 226;
            this.label006.Text = "6";
            this.label006.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tbValue05
            // 
            this.tbValue05.Location = new System.Drawing.Point(88, 264);
            this.tbValue05.Name = "tbValue05";
            this.tbValue05.ReadOnly = true;
            this.tbValue05.Size = new System.Drawing.Size(91, 20);
            this.tbValue05.TabIndex = 225;
            this.tbValue05.TabStop = false;
            this.tbValue05.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // tbCurrency04
            // 
            this.tbCurrency04.Location = new System.Drawing.Point(185, 236);
            this.tbCurrency04.Name = "tbCurrency04";
            this.tbCurrency04.ReadOnly = true;
            this.tbCurrency04.Size = new System.Drawing.Size(60, 20);
            this.tbCurrency04.TabIndex = 224;
            this.tbCurrency04.TabStop = false;
            this.tbCurrency04.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label005
            // 
            this.label005.Location = new System.Drawing.Point(34, 236);
            this.label005.Name = "label005";
            this.label005.Size = new System.Drawing.Size(48, 22);
            this.label005.TabIndex = 223;
            this.label005.Text = "5";
            this.label005.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tbValue04
            // 
            this.tbValue04.Location = new System.Drawing.Point(88, 236);
            this.tbValue04.Name = "tbValue04";
            this.tbValue04.ReadOnly = true;
            this.tbValue04.Size = new System.Drawing.Size(91, 20);
            this.tbValue04.TabIndex = 222;
            this.tbValue04.TabStop = false;
            this.tbValue04.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // tbCurrency03
            // 
            this.tbCurrency03.Location = new System.Drawing.Point(185, 208);
            this.tbCurrency03.Name = "tbCurrency03";
            this.tbCurrency03.ReadOnly = true;
            this.tbCurrency03.Size = new System.Drawing.Size(60, 20);
            this.tbCurrency03.TabIndex = 221;
            this.tbCurrency03.TabStop = false;
            this.tbCurrency03.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label004
            // 
            this.label004.Location = new System.Drawing.Point(34, 208);
            this.label004.Name = "label004";
            this.label004.Size = new System.Drawing.Size(48, 22);
            this.label004.TabIndex = 220;
            this.label004.Text = "4";
            this.label004.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tbValue03
            // 
            this.tbValue03.Location = new System.Drawing.Point(88, 208);
            this.tbValue03.Name = "tbValue03";
            this.tbValue03.ReadOnly = true;
            this.tbValue03.Size = new System.Drawing.Size(91, 20);
            this.tbValue03.TabIndex = 219;
            this.tbValue03.TabStop = false;
            this.tbValue03.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // tbCurrency02
            // 
            this.tbCurrency02.Location = new System.Drawing.Point(185, 180);
            this.tbCurrency02.Name = "tbCurrency02";
            this.tbCurrency02.ReadOnly = true;
            this.tbCurrency02.Size = new System.Drawing.Size(60, 20);
            this.tbCurrency02.TabIndex = 218;
            this.tbCurrency02.TabStop = false;
            this.tbCurrency02.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label003
            // 
            this.label003.Location = new System.Drawing.Point(34, 180);
            this.label003.Name = "label003";
            this.label003.Size = new System.Drawing.Size(48, 22);
            this.label003.TabIndex = 217;
            this.label003.Text = "3";
            this.label003.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tbValue02
            // 
            this.tbValue02.Location = new System.Drawing.Point(88, 180);
            this.tbValue02.Name = "tbValue02";
            this.tbValue02.ReadOnly = true;
            this.tbValue02.Size = new System.Drawing.Size(91, 20);
            this.tbValue02.TabIndex = 216;
            this.tbValue02.TabStop = false;
            this.tbValue02.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // tbCurrency01
            // 
            this.tbCurrency01.Location = new System.Drawing.Point(185, 152);
            this.tbCurrency01.Name = "tbCurrency01";
            this.tbCurrency01.ReadOnly = true;
            this.tbCurrency01.Size = new System.Drawing.Size(60, 20);
            this.tbCurrency01.TabIndex = 215;
            this.tbCurrency01.TabStop = false;
            this.tbCurrency01.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label002
            // 
            this.label002.Location = new System.Drawing.Point(34, 152);
            this.label002.Name = "label002";
            this.label002.Size = new System.Drawing.Size(48, 22);
            this.label002.TabIndex = 214;
            this.label002.Text = "2";
            this.label002.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tbValue01
            // 
            this.tbValue01.Location = new System.Drawing.Point(88, 152);
            this.tbValue01.Name = "tbValue01";
            this.tbValue01.ReadOnly = true;
            this.tbValue01.Size = new System.Drawing.Size(91, 20);
            this.tbValue01.TabIndex = 213;
            this.tbValue01.TabStop = false;
            this.tbValue01.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label022
            // 
            this.label022.Location = new System.Drawing.Point(185, 98);
            this.label022.Name = "label022";
            this.label022.Size = new System.Drawing.Size(60, 23);
            this.label022.TabIndex = 212;
            this.label022.Text = "ID";
            this.label022.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tbCurrency00
            // 
            this.tbCurrency00.Location = new System.Drawing.Point(185, 124);
            this.tbCurrency00.Name = "tbCurrency00";
            this.tbCurrency00.ReadOnly = true;
            this.tbCurrency00.Size = new System.Drawing.Size(60, 20);
            this.tbCurrency00.TabIndex = 211;
            this.tbCurrency00.TabStop = false;
            this.tbCurrency00.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label021
            // 
            this.label021.Location = new System.Drawing.Point(88, 98);
            this.label021.Name = "label021";
            this.label021.Size = new System.Drawing.Size(91, 23);
            this.label021.TabIndex = 210;
            this.label021.Text = "Value";
            this.label021.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label001
            // 
            this.label001.Location = new System.Drawing.Point(34, 124);
            this.label001.Name = "label001";
            this.label001.Size = new System.Drawing.Size(48, 22);
            this.label001.TabIndex = 209;
            this.label001.Text = "1";
            this.label001.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label020
            // 
            this.label020.Location = new System.Drawing.Point(32, 98);
            this.label020.Name = "label020";
            this.label020.Size = new System.Drawing.Size(50, 23);
            this.label020.TabIndex = 208;
            this.label020.Text = "Coin";
            this.label020.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tbValue00
            // 
            this.tbValue00.Location = new System.Drawing.Point(88, 124);
            this.tbValue00.Name = "tbValue00";
            this.tbValue00.ReadOnly = true;
            this.tbValue00.Size = new System.Drawing.Size(91, 20);
            this.tbValue00.TabIndex = 207;
            this.tbValue00.TabStop = false;
            this.tbValue00.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // tbCurrency15
            // 
            this.tbCurrency15.Location = new System.Drawing.Point(436, 320);
            this.tbCurrency15.Name = "tbCurrency15";
            this.tbCurrency15.ReadOnly = true;
            this.tbCurrency15.Size = new System.Drawing.Size(60, 20);
            this.tbCurrency15.TabIndex = 260;
            this.tbCurrency15.TabStop = false;
            this.tbCurrency15.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label016
            // 
            this.label016.Location = new System.Drawing.Point(285, 320);
            this.label016.Name = "label016";
            this.label016.Size = new System.Drawing.Size(48, 22);
            this.label016.TabIndex = 259;
            this.label016.Text = "16";
            this.label016.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tbValue15
            // 
            this.tbValue15.Location = new System.Drawing.Point(339, 320);
            this.tbValue15.Name = "tbValue15";
            this.tbValue15.ReadOnly = true;
            this.tbValue15.Size = new System.Drawing.Size(91, 20);
            this.tbValue15.TabIndex = 258;
            this.tbValue15.TabStop = false;
            this.tbValue15.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // tbCurrency14
            // 
            this.tbCurrency14.Location = new System.Drawing.Point(436, 292);
            this.tbCurrency14.Name = "tbCurrency14";
            this.tbCurrency14.ReadOnly = true;
            this.tbCurrency14.Size = new System.Drawing.Size(60, 20);
            this.tbCurrency14.TabIndex = 257;
            this.tbCurrency14.TabStop = false;
            this.tbCurrency14.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label015
            // 
            this.label015.Location = new System.Drawing.Point(285, 292);
            this.label015.Name = "label015";
            this.label015.Size = new System.Drawing.Size(48, 22);
            this.label015.TabIndex = 256;
            this.label015.Text = "15";
            this.label015.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tbValue14
            // 
            this.tbValue14.Location = new System.Drawing.Point(339, 292);
            this.tbValue14.Name = "tbValue14";
            this.tbValue14.ReadOnly = true;
            this.tbValue14.Size = new System.Drawing.Size(91, 20);
            this.tbValue14.TabIndex = 255;
            this.tbValue14.TabStop = false;
            this.tbValue14.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // tbCurrency13
            // 
            this.tbCurrency13.Location = new System.Drawing.Point(436, 264);
            this.tbCurrency13.Name = "tbCurrency13";
            this.tbCurrency13.ReadOnly = true;
            this.tbCurrency13.Size = new System.Drawing.Size(60, 20);
            this.tbCurrency13.TabIndex = 254;
            this.tbCurrency13.TabStop = false;
            this.tbCurrency13.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label014
            // 
            this.label014.Location = new System.Drawing.Point(285, 264);
            this.label014.Name = "label014";
            this.label014.Size = new System.Drawing.Size(48, 22);
            this.label014.TabIndex = 253;
            this.label014.Text = "14";
            this.label014.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tbValue13
            // 
            this.tbValue13.Location = new System.Drawing.Point(339, 264);
            this.tbValue13.Name = "tbValue13";
            this.tbValue13.ReadOnly = true;
            this.tbValue13.Size = new System.Drawing.Size(91, 20);
            this.tbValue13.TabIndex = 252;
            this.tbValue13.TabStop = false;
            this.tbValue13.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // tbCurrency12
            // 
            this.tbCurrency12.Location = new System.Drawing.Point(436, 236);
            this.tbCurrency12.Name = "tbCurrency12";
            this.tbCurrency12.ReadOnly = true;
            this.tbCurrency12.Size = new System.Drawing.Size(60, 20);
            this.tbCurrency12.TabIndex = 251;
            this.tbCurrency12.TabStop = false;
            this.tbCurrency12.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label013
            // 
            this.label013.Location = new System.Drawing.Point(285, 236);
            this.label013.Name = "label013";
            this.label013.Size = new System.Drawing.Size(48, 22);
            this.label013.TabIndex = 250;
            this.label013.Text = "13";
            this.label013.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tbValue12
            // 
            this.tbValue12.Location = new System.Drawing.Point(339, 236);
            this.tbValue12.Name = "tbValue12";
            this.tbValue12.ReadOnly = true;
            this.tbValue12.Size = new System.Drawing.Size(91, 20);
            this.tbValue12.TabIndex = 249;
            this.tbValue12.TabStop = false;
            this.tbValue12.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // tbCurrency11
            // 
            this.tbCurrency11.Location = new System.Drawing.Point(436, 208);
            this.tbCurrency11.Name = "tbCurrency11";
            this.tbCurrency11.ReadOnly = true;
            this.tbCurrency11.Size = new System.Drawing.Size(60, 20);
            this.tbCurrency11.TabIndex = 248;
            this.tbCurrency11.TabStop = false;
            this.tbCurrency11.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label012
            // 
            this.label012.Location = new System.Drawing.Point(285, 208);
            this.label012.Name = "label012";
            this.label012.Size = new System.Drawing.Size(48, 22);
            this.label012.TabIndex = 247;
            this.label012.Text = "12";
            this.label012.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tbValue11
            // 
            this.tbValue11.Location = new System.Drawing.Point(339, 208);
            this.tbValue11.Name = "tbValue11";
            this.tbValue11.ReadOnly = true;
            this.tbValue11.Size = new System.Drawing.Size(91, 20);
            this.tbValue11.TabIndex = 246;
            this.tbValue11.TabStop = false;
            this.tbValue11.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // tbCurrency10
            // 
            this.tbCurrency10.Location = new System.Drawing.Point(436, 180);
            this.tbCurrency10.Name = "tbCurrency10";
            this.tbCurrency10.ReadOnly = true;
            this.tbCurrency10.Size = new System.Drawing.Size(60, 20);
            this.tbCurrency10.TabIndex = 245;
            this.tbCurrency10.TabStop = false;
            this.tbCurrency10.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label011
            // 
            this.label011.Location = new System.Drawing.Point(285, 180);
            this.label011.Name = "label011";
            this.label011.Size = new System.Drawing.Size(48, 22);
            this.label011.TabIndex = 244;
            this.label011.Text = "11";
            this.label011.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tbValue10
            // 
            this.tbValue10.Location = new System.Drawing.Point(339, 180);
            this.tbValue10.Name = "tbValue10";
            this.tbValue10.ReadOnly = true;
            this.tbValue10.Size = new System.Drawing.Size(91, 20);
            this.tbValue10.TabIndex = 243;
            this.tbValue10.TabStop = false;
            this.tbValue10.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // tbCurrency09
            // 
            this.tbCurrency09.Location = new System.Drawing.Point(436, 152);
            this.tbCurrency09.Name = "tbCurrency09";
            this.tbCurrency09.ReadOnly = true;
            this.tbCurrency09.Size = new System.Drawing.Size(60, 20);
            this.tbCurrency09.TabIndex = 242;
            this.tbCurrency09.TabStop = false;
            this.tbCurrency09.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label010
            // 
            this.label010.Location = new System.Drawing.Point(285, 152);
            this.label010.Name = "label010";
            this.label010.Size = new System.Drawing.Size(48, 22);
            this.label010.TabIndex = 241;
            this.label010.Text = "10";
            this.label010.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tbValue09
            // 
            this.tbValue09.Location = new System.Drawing.Point(339, 152);
            this.tbValue09.Name = "tbValue09";
            this.tbValue09.ReadOnly = true;
            this.tbValue09.Size = new System.Drawing.Size(91, 20);
            this.tbValue09.TabIndex = 240;
            this.tbValue09.TabStop = false;
            this.tbValue09.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label122
            // 
            this.label122.Location = new System.Drawing.Point(436, 98);
            this.label122.Name = "label122";
            this.label122.Size = new System.Drawing.Size(60, 23);
            this.label122.TabIndex = 239;
            this.label122.Text = "ID";
            this.label122.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tbCurrency08
            // 
            this.tbCurrency08.Location = new System.Drawing.Point(436, 124);
            this.tbCurrency08.Name = "tbCurrency08";
            this.tbCurrency08.ReadOnly = true;
            this.tbCurrency08.Size = new System.Drawing.Size(60, 20);
            this.tbCurrency08.TabIndex = 238;
            this.tbCurrency08.TabStop = false;
            this.tbCurrency08.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label121
            // 
            this.label121.Location = new System.Drawing.Point(339, 98);
            this.label121.Name = "label121";
            this.label121.Size = new System.Drawing.Size(91, 23);
            this.label121.TabIndex = 237;
            this.label121.Text = "Value";
            this.label121.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label009
            // 
            this.label009.Location = new System.Drawing.Point(285, 124);
            this.label009.Name = "label009";
            this.label009.Size = new System.Drawing.Size(48, 22);
            this.label009.TabIndex = 236;
            this.label009.Text = "9";
            this.label009.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label120
            // 
            this.label120.Location = new System.Drawing.Point(283, 98);
            this.label120.Name = "label120";
            this.label120.Size = new System.Drawing.Size(50, 23);
            this.label120.TabIndex = 235;
            this.label120.Text = "Coin";
            this.label120.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tbValue08
            // 
            this.tbValue08.Location = new System.Drawing.Point(339, 124);
            this.tbValue08.Name = "tbValue08";
            this.tbValue08.ReadOnly = true;
            this.tbValue08.Size = new System.Drawing.Size(91, 20);
            this.tbValue08.TabIndex = 234;
            this.tbValue08.TabStop = false;
            this.tbValue08.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // groupBox1
            // 
            this.groupBox1.Location = new System.Drawing.Point(12, 357);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(505, 8);
            this.groupBox1.TabIndex = 261;
            this.groupBox1.TabStop = false;
            // 
            // label2
            // 
            this.label2.Location = new System.Drawing.Point(85, 384);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(87, 22);
            this.label2.TabIndex = 263;
            this.label2.Text = "Active Coin:";
            // 
            // nudActiveCoin
            // 
            this.nudActiveCoin.Location = new System.Drawing.Point(185, 382);
            this.nudActiveCoin.Maximum = new decimal(new int[] {
            16,
            0,
            0,
            0});
            this.nudActiveCoin.Name = "nudActiveCoin";
            this.nudActiveCoin.Size = new System.Drawing.Size(60, 20);
            this.nudActiveCoin.TabIndex = 264;
            // 
            // tbWeight
            // 
            this.tbWeight.Location = new System.Drawing.Point(436, 409);
            this.tbWeight.Name = "tbWeight";
            this.tbWeight.ReadOnly = true;
            this.tbWeight.Size = new System.Drawing.Size(60, 20);
            this.tbWeight.TabIndex = 266;
            this.tbWeight.TabStop = false;
            this.tbWeight.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label3
            // 
            this.label3.Location = new System.Drawing.Point(336, 412);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(94, 22);
            this.label3.TabIndex = 265;
            this.label3.Text = "Weight / g";
            // 
            // groupBox2
            // 
            this.groupBox2.Location = new System.Drawing.Point(12, 446);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(505, 8);
            this.groupBox2.TabIndex = 267;
            this.groupBox2.TabStop = false;
            // 
            // btnSetTara
            // 
            this.btnSetTara.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnSetTara.Location = new System.Drawing.Point(265, 468);
            this.btnSetTara.Name = "btnSetTara";
            this.btnSetTara.Size = new System.Drawing.Size(132, 29);
            this.btnSetTara.TabIndex = 268;
            this.btnSetTara.Text = "Set Tara";
            this.btnSetTara.Click += new System.EventHandler(this.btnSetTara_Click);
            // 
            // ScaleForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(529, 576);
            this.Controls.Add(this.btnSetTara);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.tbWeight);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.nudActiveCoin);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.tbCurrency15);
            this.Controls.Add(this.label016);
            this.Controls.Add(this.tbValue15);
            this.Controls.Add(this.tbCurrency14);
            this.Controls.Add(this.label015);
            this.Controls.Add(this.tbValue14);
            this.Controls.Add(this.tbCurrency13);
            this.Controls.Add(this.label014);
            this.Controls.Add(this.tbValue13);
            this.Controls.Add(this.tbCurrency12);
            this.Controls.Add(this.label013);
            this.Controls.Add(this.tbValue12);
            this.Controls.Add(this.tbCurrency11);
            this.Controls.Add(this.label012);
            this.Controls.Add(this.tbValue11);
            this.Controls.Add(this.tbCurrency10);
            this.Controls.Add(this.label011);
            this.Controls.Add(this.tbValue10);
            this.Controls.Add(this.tbCurrency09);
            this.Controls.Add(this.label010);
            this.Controls.Add(this.tbValue09);
            this.Controls.Add(this.label122);
            this.Controls.Add(this.tbCurrency08);
            this.Controls.Add(this.label121);
            this.Controls.Add(this.label009);
            this.Controls.Add(this.label120);
            this.Controls.Add(this.tbValue08);
            this.Controls.Add(this.tbCurrency07);
            this.Controls.Add(this.label008);
            this.Controls.Add(this.tbValue07);
            this.Controls.Add(this.tbCurrency06);
            this.Controls.Add(this.label007);
            this.Controls.Add(this.tbValue06);
            this.Controls.Add(this.tbCurrency05);
            this.Controls.Add(this.label006);
            this.Controls.Add(this.tbValue05);
            this.Controls.Add(this.tbCurrency04);
            this.Controls.Add(this.label005);
            this.Controls.Add(this.tbValue04);
            this.Controls.Add(this.tbCurrency03);
            this.Controls.Add(this.label004);
            this.Controls.Add(this.tbValue03);
            this.Controls.Add(this.tbCurrency02);
            this.Controls.Add(this.label003);
            this.Controls.Add(this.tbValue02);
            this.Controls.Add(this.tbCurrency01);
            this.Controls.Add(this.label002);
            this.Controls.Add(this.tbValue01);
            this.Controls.Add(this.label022);
            this.Controls.Add(this.tbCurrency00);
            this.Controls.Add(this.label021);
            this.Controls.Add(this.label001);
            this.Controls.Add(this.label020);
            this.Controls.Add(this.tbValue00);
            this.Controls.Add(this.tbCoinCount);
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
            this.Controls.Add(this.label2);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "ScaleForm";
            this.Text = "Coin Scale";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.ScaleForm_FormClosing);
            this.Load += new System.EventHandler(this.ScaleForm_Load);
            this.VisibleChanged += new System.EventHandler(this.ScaleForm_VisibleChanged);
            this.ssPay.ResumeLayout(false);
            this.ssPay.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudActiveCoin)).EndInit();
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
        private System.Windows.Forms.TextBox tbCoinCount;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox tbCurrency07;
        private System.Windows.Forms.Label label008;
        private System.Windows.Forms.TextBox tbValue07;
        private System.Windows.Forms.TextBox tbCurrency06;
        private System.Windows.Forms.Label label007;
        private System.Windows.Forms.TextBox tbValue06;
        private System.Windows.Forms.TextBox tbCurrency05;
        private System.Windows.Forms.Label label006;
        private System.Windows.Forms.TextBox tbValue05;
        private System.Windows.Forms.TextBox tbCurrency04;
        private System.Windows.Forms.Label label005;
        private System.Windows.Forms.TextBox tbValue04;
        private System.Windows.Forms.TextBox tbCurrency03;
        private System.Windows.Forms.Label label004;
        private System.Windows.Forms.TextBox tbValue03;
        private System.Windows.Forms.TextBox tbCurrency02;
        private System.Windows.Forms.Label label003;
        private System.Windows.Forms.TextBox tbValue02;
        private System.Windows.Forms.TextBox tbCurrency01;
        private System.Windows.Forms.Label label002;
        private System.Windows.Forms.TextBox tbValue01;
        private System.Windows.Forms.Label label022;
        private System.Windows.Forms.TextBox tbCurrency00;
        private System.Windows.Forms.Label label021;
        private System.Windows.Forms.Label label001;
        private System.Windows.Forms.Label label020;
        private System.Windows.Forms.TextBox tbValue00;
        private System.Windows.Forms.TextBox tbCurrency15;
        private System.Windows.Forms.Label label016;
        private System.Windows.Forms.TextBox tbValue15;
        private System.Windows.Forms.TextBox tbCurrency14;
        private System.Windows.Forms.Label label015;
        private System.Windows.Forms.TextBox tbValue14;
        private System.Windows.Forms.TextBox tbCurrency13;
        private System.Windows.Forms.Label label014;
        private System.Windows.Forms.TextBox tbValue13;
        private System.Windows.Forms.TextBox tbCurrency12;
        private System.Windows.Forms.Label label013;
        private System.Windows.Forms.TextBox tbValue12;
        private System.Windows.Forms.TextBox tbCurrency11;
        private System.Windows.Forms.Label label012;
        private System.Windows.Forms.TextBox tbValue11;
        private System.Windows.Forms.TextBox tbCurrency10;
        private System.Windows.Forms.Label label011;
        private System.Windows.Forms.TextBox tbValue10;
        private System.Windows.Forms.TextBox tbCurrency09;
        private System.Windows.Forms.Label label010;
        private System.Windows.Forms.TextBox tbValue09;
        private System.Windows.Forms.Label label122;
        private System.Windows.Forms.TextBox tbCurrency08;
        private System.Windows.Forms.Label label121;
        private System.Windows.Forms.Label label009;
        private System.Windows.Forms.Label label120;
        private System.Windows.Forms.TextBox tbValue08;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.NumericUpDown nudActiveCoin;
        private System.Windows.Forms.TextBox tbWeight;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button btnSetTara;
    }
}
