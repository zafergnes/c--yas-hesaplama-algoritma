namespace Yaş_Hesaplama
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
            this.txt_Gun = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txt_Ay = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txt_Yil = new System.Windows.Forms.TextBox();
            this.lbl_Guncel_Tarih = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.btn_Hesapla = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // txt_Gun
            // 
            this.txt_Gun.Location = new System.Drawing.Point(156, 178);
            this.txt_Gun.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txt_Gun.Name = "txt_Gun";
            this.txt_Gun.Size = new System.Drawing.Size(74, 26);
            this.txt_Gun.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Montserrat", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.Location = new System.Drawing.Point(156, 134);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(85, 40);
            this.label1.TabIndex = 1;
            this.label1.Text = "GÜN";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Montserrat", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.Location = new System.Drawing.Point(278, 134);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(58, 40);
            this.label2.TabIndex = 3;
            this.label2.Text = "AY";
            // 
            // txt_Ay
            // 
            this.txt_Ay.Location = new System.Drawing.Point(267, 178);
            this.txt_Ay.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txt_Ay.Name = "txt_Ay";
            this.txt_Ay.Size = new System.Drawing.Size(74, 26);
            this.txt_Ay.TabIndex = 2;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Montserrat", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label3.Location = new System.Drawing.Point(393, 134);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(64, 40);
            this.label3.TabIndex = 5;
            this.label3.Text = "YIL";
            // 
            // txt_Yil
            // 
            this.txt_Yil.Location = new System.Drawing.Point(384, 178);
            this.txt_Yil.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txt_Yil.Name = "txt_Yil";
            this.txt_Yil.Size = new System.Drawing.Size(74, 26);
            this.txt_Yil.TabIndex = 4;
            // 
            // lbl_Guncel_Tarih
            // 
            this.lbl_Guncel_Tarih.AutoSize = true;
            this.lbl_Guncel_Tarih.Dock = System.Windows.Forms.DockStyle.Top;
            this.lbl_Guncel_Tarih.Font = new System.Drawing.Font("Montserrat", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lbl_Guncel_Tarih.Location = new System.Drawing.Point(0, 0);
            this.lbl_Guncel_Tarih.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbl_Guncel_Tarih.Name = "lbl_Guncel_Tarih";
            this.lbl_Guncel_Tarih.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lbl_Guncel_Tarih.Size = new System.Drawing.Size(0, 40);
            this.lbl_Guncel_Tarih.TabIndex = 6;
            this.lbl_Guncel_Tarih.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Montserrat", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label4.Location = new System.Drawing.Point(158, 94);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(301, 40);
            this.label4.TabIndex = 7;
            this.label4.Text = "DOĞUM TARİHİNİZ";
            // 
            // btn_Hesapla
            // 
            this.btn_Hesapla.Font = new System.Drawing.Font("Montserrat SemiBold", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btn_Hesapla.Location = new System.Drawing.Point(482, 134);
            this.btn_Hesapla.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btn_Hesapla.Name = "btn_Hesapla";
            this.btn_Hesapla.Size = new System.Drawing.Size(178, 75);
            this.btn_Hesapla.TabIndex = 8;
            this.btn_Hesapla.Text = "HESAPLA";
            this.btn_Hesapla.UseVisualStyleBackColor = true;
            this.btn_Hesapla.Click += new System.EventHandler(this.btn_Hesapla_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(678, 323);
            this.Controls.Add(this.btn_Hesapla);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.lbl_Guncel_Tarih);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txt_Yil);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txt_Ay);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txt_Gun);
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Yaş Hesaplama";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txt_Gun;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txt_Ay;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txt_Yil;
        private System.Windows.Forms.Label lbl_Guncel_Tarih;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btn_Hesapla;
    }
}

