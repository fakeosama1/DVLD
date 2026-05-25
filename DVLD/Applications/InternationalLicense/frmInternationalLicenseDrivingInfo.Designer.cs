using DVLD.Controls;
namespace DVLD
{
    partial class frmInternationalLicenseDrivingInfo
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmInternationalLicenseDrivingInfo));
            this.ctrInternationalLicenseDrivingInfo1 = new DVLD.Controls.ctrInternationalLicenseDrivingInfo();
            this.label3 = new System.Windows.Forms.Label();
            this.pbTestType = new System.Windows.Forms.PictureBox();
            this.btnClose = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pbTestType)).BeginInit();
            this.SuspendLayout();
            // 
            // ctrInternationalLicenseDrivingInfo1
            // 
            this.ctrInternationalLicenseDrivingInfo1.Location = new System.Drawing.Point(47, 262);
            this.ctrInternationalLicenseDrivingInfo1.Name = "ctrInternationalLicenseDrivingInfo1";
            this.ctrInternationalLicenseDrivingInfo1.Size = new System.Drawing.Size(904, 387);
            this.ctrInternationalLicenseDrivingInfo1.TabIndex = 0;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.SystemColors.Control;
            this.label3.Font = new System.Drawing.Font("Tahoma", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.Red;
            this.label3.Location = new System.Drawing.Point(272, 40);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(476, 39);
            this.label3.TabIndex = 42;
            this.label3.Text = "Driver International OldLicense Info";
            // 
            // pbTestType
            // 
            this.pbTestType.Image = ((System.Drawing.Image)(resources.GetObject("pbTestType.Image")));
            this.pbTestType.Location = new System.Drawing.Point(433, 82);
            this.pbTestType.Name = "pbTestType";
            this.pbTestType.Size = new System.Drawing.Size(198, 160);
            this.pbTestType.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbTestType.TabIndex = 43;
            this.pbTestType.TabStop = false;
            // 
            // btnClose
            // 
            this.btnClose.Font = new System.Drawing.Font("Tahoma", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.Image = ((System.Drawing.Image)(resources.GetObject("btnClose.Image")));
            this.btnClose.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnClose.Location = new System.Drawing.Point(749, 655);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(133, 35);
            this.btnClose.TabIndex = 74;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // frmInternationalLicenseDrivingInfo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(980, 715);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.pbTestType);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.ctrInternationalLicenseDrivingInfo1);
            this.Name = "frmInternationalLicenseDrivingInfo";
            this.Text = "frmInternationalLicenseDrivingInfo";
            this.Load += new System.EventHandler(this.frmInternationalLicenseDrivingInfo_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pbTestType)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private ctrInternationalLicenseDrivingInfo ctrInternationalLicenseDrivingInfo1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.PictureBox pbTestType;
        private System.Windows.Forms.Button btnClose;
    }
}