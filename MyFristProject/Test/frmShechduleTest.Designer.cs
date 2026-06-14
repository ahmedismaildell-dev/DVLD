namespace MyFristProject.Test
{
    partial class frmShechduleTest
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmShechduleTest));
            this.ctrlSechduleTest1 = new MyFristProject.Test.Control.ctrlSechduleTest();
            this.btnClose = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // ctrlSechduleTest1
            // 
            this.ctrlSechduleTest1.BackColor = System.Drawing.Color.White;
            this.ctrlSechduleTest1.Location = new System.Drawing.Point(21, 12);
            this.ctrlSechduleTest1.Name = "ctrlSechduleTest1";
            this.ctrlSechduleTest1.Size = new System.Drawing.Size(557, 729);
            this.ctrlSechduleTest1.TabIndex = 0;
            this.ctrlSechduleTest1.TestTypeID = DVLD_BuisnessLayer.clsTestType.enTestType.VisionTest;
            // 
            // btnClose
            // 
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.Image = ((System.Drawing.Image)(resources.GetObject("btnClose.Image")));
            this.btnClose.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnClose.Location = new System.Drawing.Point(204, 749);
            this.btnClose.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(126, 37);
            this.btnClose.TabIndex = 17;
            this.btnClose.Text = "     Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // frmShechduleTest
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(593, 807);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.ctrlSechduleTest1);
            this.Name = "frmShechduleTest";
            this.Text = "frmShechduleTest";
            this.Load += new System.EventHandler(this.frmShechduleTest_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private Control.ctrlSechduleTest ctrlSechduleTest1;
        private System.Windows.Forms.Button btnClose;
    }
}