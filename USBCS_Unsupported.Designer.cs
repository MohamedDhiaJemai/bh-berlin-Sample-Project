namespace CcTalkDevices
{
    partial class UnsupportedForm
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
            this.label01 = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label01
            // 
            this.label01.Location = new System.Drawing.Point(12, 9);
            this.label01.Name = "label01";
            this.label01.Size = new System.Drawing.Size(250, 62);
            this.label01.TabIndex = 0;
            this.label01.Text = "Unsupported device!";
            this.label01.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(91, 89);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(92, 28);
            this.btnClose.TabIndex = 1;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // UnsupportedForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(274, 129);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.label01);
            this.Name = "UnsupportedForm";
            this.Text = "Unsupported Device";
            this.Load += new System.EventHandler(this.UnsupportedForm_Load);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.UnsupportedForm_FormClosing);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label01;
        private System.Windows.Forms.Button btnClose;
    }
}
