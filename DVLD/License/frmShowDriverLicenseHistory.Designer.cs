namespace DVLD
{
    partial class frmShowDriverLicenseHistory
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmShowDriverLicenseHistory));
            this.person_details_WithFilter1 = new DVLD.Controls.Person_details_WithFilter();
            this.ctrPersonLicenseHistorycs1 = new DVLD.Controls.ctrPersonLicenseHistorycs();
            this.btnClose = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // person_details_WithFilter1
            // 
            this.person_details_WithFilter1.Location = new System.Drawing.Point(76, 0);
            this.person_details_WithFilter1.Name = "person_details_WithFilter1";
            this.person_details_WithFilter1.PersonID = 0;
            this.person_details_WithFilter1.Size = new System.Drawing.Size(703, 433);
            this.person_details_WithFilter1.TabIndex = 0;
            // 
            // ctrPersonLicenseHistorycs1
            // 
            this.ctrPersonLicenseHistorycs1.Location = new System.Drawing.Point(-1, 439);
            this.ctrPersonLicenseHistorycs1.Name = "ctrPersonLicenseHistorycs1";
            this.ctrPersonLicenseHistorycs1.Size = new System.Drawing.Size(859, 277);
            this.ctrPersonLicenseHistorycs1.TabIndex = 1;
            // 
            // btnClose
            // 
            this.btnClose.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.Image = ((System.Drawing.Image)(resources.GetObject("btnClose.Image")));
            this.btnClose.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnClose.Location = new System.Drawing.Point(725, 722);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(133, 35);
            this.btnClose.TabIndex = 35;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // frmShowDriverLicenseHistory
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(851, 766);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.ctrPersonLicenseHistorycs1);
            this.Controls.Add(this.person_details_WithFilter1);
            this.Name = "frmShowDriverLicenseHistory";
            this.Text = "frmShowDriverLicenseHistory";
            this.Load += new System.EventHandler(this.frmShowDriverLicenseHistory_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private DVLD.Controls.Person_details_WithFilter person_details_WithFilter1;
        private DVLD.Controls.ctrPersonLicenseHistorycs ctrPersonLicenseHistorycs1;
        private System.Windows.Forms.Button btnClose;
    }
}