namespace K8055Test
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
            this.components = new System.ComponentModel.Container();
            this.lblVerbindung = new System.Windows.Forms.Label();
            this.lblAnalog1 = new System.Windows.Forms.Label();
            this.btnEnde = new System.Windows.Forms.Button();
            this.tmrDigitalLesen = new System.Windows.Forms.Timer(this.components);
            this.tmrAnalogLesen = new System.Windows.Forms.Timer(this.components);
            this.lblumrechnung = new System.Windows.Forms.Label();
            this.btnGrafikAnzeigen = new System.Windows.Forms.Button();
            this.radioButton1 = new System.Windows.Forms.RadioButton();
            this.radioButton2 = new System.Windows.Forms.RadioButton();
            this.radioButton3 = new System.Windows.Forms.RadioButton();
            this.label2 = new System.Windows.Forms.Label();
            this.listBox1 = new System.Windows.Forms.ListBox();
            this.label13 = new System.Windows.Forms.Label();
            this.numericUpDown1 = new System.Windows.Forms.NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).BeginInit();
            this.SuspendLayout();
            // 
            // lblVerbindung
            // 
            this.lblVerbindung.BackColor = System.Drawing.SystemColors.Control;
            this.lblVerbindung.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblVerbindung.Cursor = System.Windows.Forms.Cursors.Default;
            this.lblVerbindung.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblVerbindung.ForeColor = System.Drawing.SystemColors.ControlText;
            this.lblVerbindung.Location = new System.Drawing.Point(12, 19);
            this.lblVerbindung.Name = "lblVerbindung";
            this.lblVerbindung.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblVerbindung.Size = new System.Drawing.Size(232, 25);
            this.lblVerbindung.TabIndex = 41;
            this.lblVerbindung.Text = "- - -";
            // 
            // lblAnalog1
            // 
            this.lblAnalog1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.lblAnalog1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblAnalog1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAnalog1.Location = new System.Drawing.Point(17, 156);
            this.lblAnalog1.Name = "lblAnalog1";
            this.lblAnalog1.Size = new System.Drawing.Size(88, 32);
            this.lblAnalog1.TabIndex = 38;
            // 
            // btnEnde
            // 
            this.btnEnde.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnEnde.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEnde.Location = new System.Drawing.Point(199, 410);
            this.btnEnde.Name = "btnEnde";
            this.btnEnde.Size = new System.Drawing.Size(144, 40);
            this.btnEnde.TabIndex = 28;
            this.btnEnde.Text = "Beenden";
            this.btnEnde.UseVisualStyleBackColor = false;
            this.btnEnde.Click += new System.EventHandler(this.btnEnde_Click);
            // 
            // tmrDigitalLesen
            // 
            this.tmrDigitalLesen.Enabled = true;
            this.tmrDigitalLesen.Tick += new System.EventHandler(this.tmrDigitalLesen_Tick);
            // 
            // tmrAnalogLesen
            // 
            this.tmrAnalogLesen.Interval = 50;
            this.tmrAnalogLesen.Tick += new System.EventHandler(this.tmrAnalogLesen_Tick);
            // 
            // lblumrechnung
            // 
            this.lblumrechnung.AutoSize = true;
            this.lblumrechnung.Location = new System.Drawing.Point(14, 132);
            this.lblumrechnung.Name = "lblumrechnung";
            this.lblumrechnung.Size = new System.Drawing.Size(68, 13);
            this.lblumrechnung.TabIndex = 43;
            this.lblumrechnung.Text = "Umrechnung";
            // 
            // btnGrafikAnzeigen
            // 
            this.btnGrafikAnzeigen.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnGrafikAnzeigen.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGrafikAnzeigen.Location = new System.Drawing.Point(12, 410);
            this.btnGrafikAnzeigen.Name = "btnGrafikAnzeigen";
            this.btnGrafikAnzeigen.Size = new System.Drawing.Size(144, 40);
            this.btnGrafikAnzeigen.TabIndex = 44;
            this.btnGrafikAnzeigen.Text = "Grafik anzeigen";
            this.btnGrafikAnzeigen.UseVisualStyleBackColor = false;
            this.btnGrafikAnzeigen.Click += new System.EventHandler(this.btnGrafikAnzeigen_Click);
            // 
            // radioButton1
            // 
            this.radioButton1.AutoSize = true;
            this.radioButton1.Checked = true;
            this.radioButton1.Location = new System.Drawing.Point(17, 74);
            this.radioButton1.Name = "radioButton1";
            this.radioButton1.Size = new System.Drawing.Size(49, 17);
            this.radioButton1.TabIndex = 45;
            this.radioButton1.TabStop = true;
            this.radioButton1.Text = "1000";
            this.radioButton1.UseVisualStyleBackColor = true;
            this.radioButton1.CheckedChanged += new System.EventHandler(this.radioButton1_CheckedChanged);
            // 
            // radioButton2
            // 
            this.radioButton2.AutoSize = true;
            this.radioButton2.Location = new System.Drawing.Point(66, 74);
            this.radioButton2.Name = "radioButton2";
            this.radioButton2.Size = new System.Drawing.Size(49, 17);
            this.radioButton2.TabIndex = 46;
            this.radioButton2.TabStop = true;
            this.radioButton2.Text = "1500";
            this.radioButton2.UseVisualStyleBackColor = true;
            this.radioButton2.CheckedChanged += new System.EventHandler(this.radioButton2_CheckedChanged);
            // 
            // radioButton3
            // 
            this.radioButton3.AutoSize = true;
            this.radioButton3.Location = new System.Drawing.Point(121, 74);
            this.radioButton3.Name = "radioButton3";
            this.radioButton3.Size = new System.Drawing.Size(49, 17);
            this.radioButton3.TabIndex = 47;
            this.radioButton3.TabStop = true;
            this.radioButton3.Text = "3000";
            this.radioButton3.UseVisualStyleBackColor = true;
            this.radioButton3.CheckedChanged += new System.EventHandler(this.radioButton3_CheckedChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(14, 58);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(171, 13);
            this.label2.TabIndex = 49;
            this.label2.Text = "Bitte wählen Sie eine Enddrehzahl:";
            // 
            // listBox1
            // 
            this.listBox1.FormattingEnabled = true;
            this.listBox1.Location = new System.Drawing.Point(199, 74);
            this.listBox1.Name = "listBox1";
            this.listBox1.Size = new System.Drawing.Size(154, 264);
            this.listBox1.TabIndex = 54;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(196, 58);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(116, 13);
            this.label13.TabIndex = 55;
            this.label13.Text = "Messwerte (200 Stück)";
            // 
            // numericUpDown1
            // 
            this.numericUpDown1.Increment = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.numericUpDown1.Location = new System.Drawing.Point(17, 97);
            this.numericUpDown1.Maximum = new decimal(new int[] {
            120,
            0,
            0,
            0});
            this.numericUpDown1.Minimum = new decimal(new int[] {
            25,
            0,
            0,
            0});
            this.numericUpDown1.Name = "numericUpDown1";
            this.numericUpDown1.Size = new System.Drawing.Size(93, 20);
            this.numericUpDown1.TabIndex = 56;
            this.numericUpDown1.Value = new decimal(new int[] {
            50,
            0,
            0,
            0});
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(366, 454);
            this.Controls.Add(this.numericUpDown1);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.listBox1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.radioButton3);
            this.Controls.Add(this.radioButton2);
            this.Controls.Add(this.radioButton1);
            this.Controls.Add(this.btnGrafikAnzeigen);
            this.Controls.Add(this.lblumrechnung);
            this.Controls.Add(this.lblVerbindung);
            this.Controls.Add(this.lblAnalog1);
            this.Controls.Add(this.btnEnde);
            this.Name = "Form1";
            this.Text = "K8055 Test (C#)";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.Form1_FormClosed);
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        public System.Windows.Forms.Label lblVerbindung;
        internal System.Windows.Forms.Label lblAnalog1;
        internal System.Windows.Forms.Button btnEnde;
        internal System.Windows.Forms.Timer tmrDigitalLesen;
        internal System.Windows.Forms.Timer tmrAnalogLesen;
        private System.Windows.Forms.Label lblumrechnung;
        internal System.Windows.Forms.Button btnGrafikAnzeigen;
        private System.Windows.Forms.RadioButton radioButton1;
        private System.Windows.Forms.RadioButton radioButton2;
        private System.Windows.Forms.RadioButton radioButton3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ListBox listBox1;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.NumericUpDown numericUpDown1;
    }
}

