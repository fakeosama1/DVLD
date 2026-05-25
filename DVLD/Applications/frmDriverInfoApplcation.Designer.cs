namespace DVLD
{
    partial class frmDriverInfoApplcation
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.ctrDrivingLicenseApplications1 = new DVLD.Controls.ctrDrivingLicenseApplications();
            this.SuspendLayout();
            // 
            // ctrDrivingLicenseApplications1
            // 
            this.ctrDrivingLicenseApplications1.Location = new System.Drawing.Point(50, 2);
            this.ctrDrivingLicenseApplications1.Name = "ctrDrivingLicenseApplications1";
            this.ctrDrivingLicenseApplications1.Size = new System.Drawing.Size(891, 644);
            this.ctrDrivingLicenseApplications1.TabIndex = 1;
            // 
            // frmDriverInfoApplcation
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(953, 658);
            this.Controls.Add(this.ctrDrivingLicenseApplications1);
            this.Name = "frmDriverInfoApplcation";
            this.Text = "frmDriverInfoApplcation";
            this.Load += new System.EventHandler(this.frmDriverInfoApplcation_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private Controls.ctrDrivingLicenseApplications ctrDrivingLicenseApplications1;
    }
}