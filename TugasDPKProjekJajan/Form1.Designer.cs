namespace TugasDPKProjekJajan
{
    partial class Form1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.label1 = new System.Windows.Forms.Label();
            this.txtInput = new System.Windows.Forms.TextBox();
            this.btnYa = new System.Windows.Forms.Button();
            this.btnTidak = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Uighur", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(354, 170);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(254, 39);
            this.label1.TabIndex = 0;
            this.label1.Text = "Meghitung jumlah jajan";
            // 
            // txtInput
            // 
            this.txtInput.Location = new System.Drawing.Point(579, 237);
            this.txtInput.Name = "txtInput";
            this.txtInput.Size = new System.Drawing.Size(100, 22);
            this.txtInput.TabIndex = 1;
            // 
            // btnYa
            // 
            this.btnYa.Location = new System.Drawing.Point(392, 314);
            this.btnYa.Name = "btnYa";
            this.btnYa.Size = new System.Drawing.Size(75, 23);
            this.btnYa.TabIndex = 2;
            this.btnYa.Text = "Y";
            this.btnYa.UseVisualStyleBackColor = true;
            this.btnYa.Click += new System.EventHandler(this.btnYa_Click);
            // 
            // btnTidak
            // 
            this.btnTidak.Location = new System.Drawing.Point(519, 314);
            this.btnTidak.Name = "btnTidak";
            this.btnTidak.Size = new System.Drawing.Size(75, 23);
            this.btnTidak.TabIndex = 3;
            this.btnTidak.Text = "T";
            this.btnTidak.UseVisualStyleBackColor = true;
            this.btnTidak.Click += new System.EventHandler(this.btnTidak_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(283, 241);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(242, 18);
            this.label2.TabIndex = 4;
            this.label2.Text = "Berapa kali kamu jajan hari ini?";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(334, 293);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(306, 18);
            this.label3.TabIndex = 5;
            this.label3.Text = "maukah kamu tau total jajanmu hari ini?";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(931, 522);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.btnTidak);
            this.Controls.Add(this.btnYa);
            this.Controls.Add(this.txtInput);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.Form_Closed);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtInput;
        private System.Windows.Forms.Button btnYa;
        private System.Windows.Forms.Button btnTidak;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
    }
}

