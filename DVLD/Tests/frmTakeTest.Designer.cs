namespace DVLD
{
    partial class frmTakeTest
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
            this.ctrTakeTest1 = new DVLD.Controls.ctrTakeTest();
            this.SuspendLayout();
            // 
            // ctrTakeTest1
            // 
            this.ctrTakeTest1.LocalDrivingLicenseApplicationID = 0;
            this.ctrTakeTest1.Location = new System.Drawing.Point(33, 13);
            this.ctrTakeTest1.Name = "ctrTakeTest1";
            this.ctrTakeTest1.Size = new System.Drawing.Size(601, 897);
            this.ctrTakeTest1.TabIndex = 0;
            this.ctrTakeTest1.TestappointmentID = 0;
            this.ctrTakeTest1.Trial = ((byte)(0));
            // 
            // frmTakeTest
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(642, 922);
            this.Controls.Add(this.ctrTakeTest1);
            this.Name = "frmTakeTest";
            this.Text = "frmTakeTest";
            this.Load += new System.EventHandler(this.frmTakeTest_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private DVLD.Controls.ctrTakeTest ctrTakeTest1;
    }
}