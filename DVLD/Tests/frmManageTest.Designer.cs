using DVLD.Controls;
namespace DVLD
{
    partial class frmManageTest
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmManageTest));
            this.dgvPersonTests = new System.Windows.Forms.DataGridView();
            this.btnAddNewTestAppoiment = new System.Windows.Forms.Button();
            this.pbTestType = new System.Windows.Forms.PictureBox();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.updateTestToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.takeTestToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.ctrDrivingLicenseApplications1 = new DVLD.Controls.ctrDrivingLicenseApplications();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPersonTests)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbTestType)).BeginInit();
            this.contextMenuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvPersonTests
            // 
            this.dgvPersonTests.AllowUserToAddRows = false;
            this.dgvPersonTests.AllowUserToDeleteRows = false;
            this.dgvPersonTests.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvPersonTests.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPersonTests.ContextMenuStrip = this.contextMenuStrip1;
            this.dgvPersonTests.Location = new System.Drawing.Point(61, 860);
            this.dgvPersonTests.Name = "dgvPersonTests";
            this.dgvPersonTests.ReadOnly = true;
            this.dgvPersonTests.Size = new System.Drawing.Size(984, 188);
            this.dgvPersonTests.TabIndex = 14;
            // 
            // btnAddNewTestAppoiment
            // 
            this.btnAddNewTestAppoiment.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddNewTestAppoiment.Image = ((System.Drawing.Image)(resources.GetObject("btnAddNewTestAppoiment.Image")));
            this.btnAddNewTestAppoiment.Location = new System.Drawing.Point(1040, 790);
            this.btnAddNewTestAppoiment.Name = "btnAddNewTestAppoiment";
            this.btnAddNewTestAppoiment.Size = new System.Drawing.Size(69, 64);
            this.btnAddNewTestAppoiment.TabIndex = 43;
            this.btnAddNewTestAppoiment.UseVisualStyleBackColor = true;
            this.btnAddNewTestAppoiment.Click += new System.EventHandler(this.btnAddNewTestAppoiment_Click);
            // 
            // pbTestType
            // 
            this.pbTestType.Image = global::DVLD.Properties.Resources.test_3748178;
            this.pbTestType.Location = new System.Drawing.Point(479, 12);
            this.pbTestType.Name = "pbTestType";
            this.pbTestType.Size = new System.Drawing.Size(198, 160);
            this.pbTestType.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbTestType.TabIndex = 13;
            this.pbTestType.TabStop = false;
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.updateTestToolStripMenuItem,
            this.takeTestToolStripMenuItem});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(181, 70);
            // 
            // updateTestToolStripMenuItem
            // 
            this.updateTestToolStripMenuItem.Name = "updateTestToolStripMenuItem";
            this.updateTestToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.updateTestToolStripMenuItem.Text = "Update Test";
            this.updateTestToolStripMenuItem.Click += new System.EventHandler(this.updateTestToolStripMenuItem_Click);
            // 
            // takeTestToolStripMenuItem
            // 
            this.takeTestToolStripMenuItem.Name = "takeTestToolStripMenuItem";
            this.takeTestToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.takeTestToolStripMenuItem.Text = "Take Test";
            this.takeTestToolStripMenuItem.Click += new System.EventHandler(this.takeTestToolStripMenuItem_Click);
            // 
            // ctrDrivingLicenseApplications1
            // 
            this.ctrDrivingLicenseApplications1.Location = new System.Drawing.Point(61, 207);
            this.ctrDrivingLicenseApplications1.Name = "ctrDrivingLicenseApplications1";
            this.ctrDrivingLicenseApplications1.Size = new System.Drawing.Size(984, 647);
            this.ctrDrivingLicenseApplications1.TabIndex = 0;
            // 
            // frmManageTest
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1121, 1044);
            this.Controls.Add(this.btnAddNewTestAppoiment);
            this.Controls.Add(this.dgvPersonTests);
            this.Controls.Add(this.pbTestType);
            this.Controls.Add(this.ctrDrivingLicenseApplications1);
            this.Name = "frmManageTest";
            this.Text = "frmManageTest";
            this.Load += new System.EventHandler(this.frmManageTest_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPersonTests)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbTestType)).EndInit();
            this.contextMenuStrip1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private ctrDrivingLicenseApplications ctrDrivingLicenseApplications1;
        private System.Windows.Forms.PictureBox pbTestType;
        private System.Windows.Forms.DataGridView dgvPersonTests;
        private System.Windows.Forms.Button btnAddNewTestAppoiment;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem updateTestToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem takeTestToolStripMenuItem;
    }
}