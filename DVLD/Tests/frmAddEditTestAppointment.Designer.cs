
namespace DVLD
{
    partial class frmAddEditTestAppointment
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
            this.ctrPersonTestSchedule1 = new DVLD.Controls.ctrPersonTestSchedule();
            this.ctrPersonTestSchedule2 = new DVLD.Controls.ctrPersonTestSchedule();
            this.SuspendLayout();
            // 
            // ctrPersonTestSchedule1
            // 
            this.ctrPersonTestSchedule1.LocalDrivingLicenseApplicationID = 0;
            this.ctrPersonTestSchedule1.Location = new System.Drawing.Point(12, 33);
            this.ctrPersonTestSchedule1.Name = "ctrPersonTestSchedule1";
            this.ctrPersonTestSchedule1.Size = new System.Drawing.Size(590, 850);
            this.ctrPersonTestSchedule1.TabIndex = 0;
            this.ctrPersonTestSchedule1.TestappointmentID = 0;
            this.ctrPersonTestSchedule1.Trial = ((byte)(0));
            // 
            // ctrPersonTestSchedule2
            // 
            this.ctrPersonTestSchedule2.LocalDrivingLicenseApplicationID = 0;
            this.ctrPersonTestSchedule2.Location = new System.Drawing.Point(802, 109);
            this.ctrPersonTestSchedule2.Name = "ctrPersonTestSchedule2";
            this.ctrPersonTestSchedule2.Size = new System.Drawing.Size(590, 850);
            this.ctrPersonTestSchedule2.TabIndex = 1;
            this.ctrPersonTestSchedule2.TestappointmentID = 0;
            this.ctrPersonTestSchedule2.Trial = ((byte)(0));
            // 
            // frmAddEditTestAppointment
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(640, 890);
            this.Controls.Add(this.ctrPersonTestSchedule2);
            this.Controls.Add(this.ctrPersonTestSchedule1);
            this.Name = "frmAddEditTestAppointment";
            this.Text = "frmAddEditTestAppointment";
            this.Load += new System.EventHandler(this.frmAddEditTestAppointment_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private DVLD.Controls.ctrPersonTestSchedule ctrPersonTestSchedule1;
        private DVLD.Controls.ctrPersonTestSchedule ctrPersonTestSchedule2;
    }
}