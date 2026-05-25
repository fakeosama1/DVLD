using DVLD.Controls;
namespace DVLD.People
{
    partial class frmViewPersonDetails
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
            this.person_details2 = new DVLD.Controls.Person_details();
            this.SuspendLayout();
            // 
            // person_details2
            // 
            this.person_details2.Location = new System.Drawing.Point(12, 86);
            this.person_details2.Name = "person_details2";
            this.person_details2.PersonID = 0;
            this.person_details2.Size = new System.Drawing.Size(780, 409);
            this.person_details2.TabIndex = 1;
            // 
            // frmViewDetails
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(806, 528);
            this.Controls.Add(this.person_details2);
            this.Name = "frmViewDetails";
            this.Text = "ViewDetails";
            this.Load += new System.EventHandler(this.ViewDetails_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private Person_details person_details2;
    }
}