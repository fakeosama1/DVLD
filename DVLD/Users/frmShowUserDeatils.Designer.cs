namespace DVLD.Users
{
    partial class frmShowUserDeatils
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
           this.ctrUserDetails1 = new DVLD.Controls.ctrUserDetails();
           this.person_details1 = new DVLD.Controls.Person_details();
            this.SuspendLayout();
            // 
            // ctrUserDetails1
            // 
            this.ctrUserDetails1.Location = new System.Drawing.Point(46, 359);
            this.ctrUserDetails1.Name = "ctrUserDetails1";
            this.ctrUserDetails1.Size = new System.Drawing.Size(750, 140);
            this.ctrUserDetails1.TabIndex = 0;
            //    // 
            // person_details1
            // 
            //            this.person_details1.Location = new System.Drawing.Point(46, 2);
            this.person_details1.Name = "person_details1";
            this.person_details1.PersonID = 0;
            this.person_details1.Size = new System.Drawing.Size(750, 351);
            this.person_details1.TabIndex = 1;
            // 
            // frmShowUserDeatils
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(831, 539);
            this.Controls.Add(this.person_details1);
            this.Controls.Add(this.ctrUserDetails1);
            this.Name = "frmShowUserDeatils";
            this.Text = "frmShowUserDeatils";
            this.Load += new System.EventHandler(this.frmShowUserDeatils_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private DVLD.Controls.ctrUserDetails ctrUserDetails1;
        private DVLD.Controls.Person_details person_details1;
    }
}