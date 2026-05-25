namespace DVLD.Controls
{
    partial class ctrPersonLicenseHistorycs
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.LocalLicenses = new System.Windows.Forms.TabPage();
            this.dgvDriverLocalLicenseHistory = new System.Windows.Forms.DataGridView();
            this.internationalLicenses = new System.Windows.Forms.TabPage();
            this.dgvDriverinternationalLicenseHistory = new System.Windows.Forms.DataGridView();
            this.groupBox1.SuspendLayout();
            this.tabControl1.SuspendLayout();
            this.LocalLicenses.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDriverLocalLicenseHistory)).BeginInit();
            this.internationalLicenses.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDriverinternationalLicenseHistory)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.tabControl1);
            this.groupBox1.Location = new System.Drawing.Point(3, 3);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(857, 272);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Driver OldLicense";
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.LocalLicenses);
            this.tabControl1.Controls.Add(this.internationalLicenses);
            this.tabControl1.Location = new System.Drawing.Point(6, 19);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(851, 253);
            this.tabControl1.TabIndex = 0;
            // 
            // LocalLicenses
            // 
            this.LocalLicenses.Controls.Add(this.dgvDriverLocalLicenseHistory);
            this.LocalLicenses.Location = new System.Drawing.Point(4, 22);
            this.LocalLicenses.Name = "LocalLicenses";
            this.LocalLicenses.Padding = new System.Windows.Forms.Padding(3);
            this.LocalLicenses.Size = new System.Drawing.Size(843, 227);
            this.LocalLicenses.TabIndex = 0;
            this.LocalLicenses.Text = "LocalLicense";
            this.LocalLicenses.UseVisualStyleBackColor = true;
            // 
            // dgvDriverLocalLicenseHistory
            // 
            this.dgvDriverLocalLicenseHistory.AllowUserToAddRows = false;
            this.dgvDriverLocalLicenseHistory.AllowUserToDeleteRows = false;
            this.dgvDriverLocalLicenseHistory.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDriverLocalLicenseHistory.Location = new System.Drawing.Point(3, 20);
            this.dgvDriverLocalLicenseHistory.Name = "dgvDriverLocalLicenseHistory";
            this.dgvDriverLocalLicenseHistory.ReadOnly = true;
            this.dgvDriverLocalLicenseHistory.Size = new System.Drawing.Size(834, 211);
            this.dgvDriverLocalLicenseHistory.TabIndex = 0;
            // 
            // internationalLicenses
            // 
            this.internationalLicenses.Controls.Add(this.dgvDriverinternationalLicenseHistory);
            this.internationalLicenses.Location = new System.Drawing.Point(4, 22);
            this.internationalLicenses.Name = "internationalLicenses";
            this.internationalLicenses.Padding = new System.Windows.Forms.Padding(3);
            this.internationalLicenses.Size = new System.Drawing.Size(843, 227);
            this.internationalLicenses.TabIndex = 1;
            this.internationalLicenses.Text = "internationalLicense";
            this.internationalLicenses.UseVisualStyleBackColor = true;
            // 
            // dgvDriverinternationalLicenseHistory
            // 
            this.dgvDriverinternationalLicenseHistory.AllowUserToAddRows = false;
            this.dgvDriverinternationalLicenseHistory.AllowUserToDeleteRows = false;
            this.dgvDriverinternationalLicenseHistory.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDriverinternationalLicenseHistory.Location = new System.Drawing.Point(0, 22);
            this.dgvDriverinternationalLicenseHistory.Name = "dgvDriverinternationalLicenseHistory";
            this.dgvDriverinternationalLicenseHistory.ReadOnly = true;
            this.dgvDriverinternationalLicenseHistory.Size = new System.Drawing.Size(847, 203);
            this.dgvDriverinternationalLicenseHistory.TabIndex = 2;
            // 
            // ctrPersonLicenseHistorycs
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.groupBox1);
            this.Name = "ctrPersonLicenseHistorycs";
            this.Size = new System.Drawing.Size(859, 277);
            this.groupBox1.ResumeLayout(false);
            this.tabControl1.ResumeLayout(false);
            this.LocalLicenses.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDriverLocalLicenseHistory)).EndInit();
            this.internationalLicenses.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDriverinternationalLicenseHistory)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage LocalLicenses;
        private System.Windows.Forms.DataGridView dgvDriverLocalLicenseHistory;
        private System.Windows.Forms.TabPage internationalLicenses;
        private System.Windows.Forms.DataGridView dgvDriverinternationalLicenseHistory;
    }
}
