namespace Temperature_Converter
{
    partial class frmTemperature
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
            this.label1 = new System.Windows.Forms.Label();
            this.lblTempF = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.lblTempC = new System.Windows.Forms.Label();
            this.vsbTemp = new System.Windows.Forms.VScrollBar();
            this.btnExit = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(111, 60);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(154, 31);
            this.label1.TabIndex = 0;
            this.label1.Text = "Fahrenheit";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // lblTempF
            // 
            this.lblTempF.BackColor = System.Drawing.Color.White;
            this.lblTempF.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblTempF.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTempF.Location = new System.Drawing.Point(108, 113);
            this.lblTempF.Name = "lblTempF";
            this.lblTempF.Size = new System.Drawing.Size(169, 64);
            this.lblTempF.TabIndex = 1;
            this.lblTempF.Text = "32";
            this.lblTempF.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(600, 60);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(111, 31);
            this.label3.TabIndex = 2;
            this.label3.Text = "Celsius";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTempC
            // 
            this.lblTempC.BackColor = System.Drawing.Color.White;
            this.lblTempC.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblTempC.Location = new System.Drawing.Point(576, 113);
            this.lblTempC.Name = "lblTempC";
            this.lblTempC.Size = new System.Drawing.Size(167, 54);
            this.lblTempC.TabIndex = 3;
            this.lblTempC.Text = "0";
            this.lblTempC.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblTempC.Click += new System.EventHandler(this.lblTempC_Click);
            // 
            // vsbTemp
            // 
            this.vsbTemp.Location = new System.Drawing.Point(421, 60);
            this.vsbTemp.Minimum = -60;
            this.vsbTemp.Name = "vsbTemp";
            this.vsbTemp.Size = new System.Drawing.Size(48, 217);
            this.vsbTemp.TabIndex = 4;
            this.vsbTemp.Scroll += new System.Windows.Forms.ScrollEventHandler(this.vsbTemp_Scroll);
            // 
            // btnExit
            // 
            this.btnExit.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExit.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnExit.Location = new System.Drawing.Point(363, 345);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(163, 40);
            this.btnExit.TabIndex = 5;
            this.btnExit.Text = "Exit";
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // frmTemperature
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.ClientSize = new System.Drawing.Size(858, 471);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.vsbTemp);
            this.Controls.Add(this.lblTempC);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.lblTempF);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "frmTemperature";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Temperature Conversion";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblTempF;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblTempC;
        private System.Windows.Forms.VScrollBar vsbTemp;
        private System.Windows.Forms.Button btnExit;
    }
}

