namespace Arbeiten_mit_mehreren_Forms
{
    partial class Form2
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
            this.Label1 = new System.Windows.Forms.Label();
            this.lblAusgabe = new System.Windows.Forms.Label();
            this.btnZurück = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // Label1
            // 
            this.Label1.Location = new System.Drawing.Point(34, 60);
            this.Label1.Name = "Label1";
            this.Label1.Size = new System.Drawing.Size(272, 16);
            this.Label1.TabIndex = 5;
            this.Label1.Text = "Begrüßung wird hier mit Form2_Load direkt gezeigt:";
            // 
            // lblAusgabe
            // 
            this.lblAusgabe.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblAusgabe.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAusgabe.Location = new System.Drawing.Point(34, 84);
            this.lblAusgabe.Name = "lblAusgabe";
            this.lblAusgabe.Size = new System.Drawing.Size(256, 40);
            this.lblAusgabe.TabIndex = 4;
            // 
            // btnZurück
            // 
            this.btnZurück.Location = new System.Drawing.Point(194, 164);
            this.btnZurück.Name = "btnZurück";
            this.btnZurück.Size = new System.Drawing.Size(104, 40);
            this.btnZurück.TabIndex = 3;
            this.btnZurück.Text = "Zurück";
            this.btnZurück.Click += new System.EventHandler(this.btnZurück_Click);
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(314, 225);
            this.Controls.Add(this.Label1);
            this.Controls.Add(this.lblAusgabe);
            this.Controls.Add(this.btnZurück);
            this.Name = "Form2";
            this.Text = "Form2";
            this.Load += new System.EventHandler(this.Form2_Load);
            this.ResumeLayout(false);

        }

        #endregion

        internal System.Windows.Forms.Label Label1;
        internal System.Windows.Forms.Label lblAusgabe;
        internal System.Windows.Forms.Button btnZurück;
    }
}