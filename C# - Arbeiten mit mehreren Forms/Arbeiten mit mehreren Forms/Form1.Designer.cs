namespace Arbeiten_mit_mehreren_Forms
{
    partial class Form1
    {
        /// <summary>
        /// Erforderliche Designervariable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Verwendete Ressourcen bereinigen.
        /// </summary>
        /// <param name="disposing">True, wenn verwaltete Ressourcen gelöscht werden sollen; andernfalls False.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Vom Windows Form-Designer generierter Code

        /// <summary>
        /// Erforderliche Methode für die Designerunterstützung.
        /// Der Inhalt der Methode darf nicht mit dem Code-Editor geändert werden.
        /// </summary>
        private void InitializeComponent()
        {
            this.Label1 = new System.Windows.Forms.Label();
            this.txtEingabe = new System.Windows.Forms.TextBox();
            this.btnNeueForm = new System.Windows.Forms.Button();
            this.btnEnde = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // Label1
            // 
            this.Label1.Location = new System.Drawing.Point(22, 49);
            this.Label1.Name = "Label1";
            this.Label1.Size = new System.Drawing.Size(104, 16);
            this.Label1.TabIndex = 17;
            this.Label1.Text = "Name eingeben: >";
            // 
            // txtEingabe
            // 
            this.txtEingabe.Location = new System.Drawing.Point(126, 49);
            this.txtEingabe.Name = "txtEingabe";
            this.txtEingabe.Size = new System.Drawing.Size(120, 20);
            this.txtEingabe.TabIndex = 16;
            this.txtEingabe.Text = "Rolf";
            // 
            // btnNeueForm
            // 
            this.btnNeueForm.Location = new System.Drawing.Point(22, 97);
            this.btnNeueForm.Name = "btnNeueForm";
            this.btnNeueForm.Size = new System.Drawing.Size(224, 40);
            this.btnNeueForm.TabIndex = 15;
            this.btnNeueForm.Text = "Neue Form zeigen";
            this.btnNeueForm.Click += new System.EventHandler(this.btnNeueForm_Click);
            // 
            // btnEnde
            // 
            this.btnEnde.BackColor = System.Drawing.SystemColors.Control;
            this.btnEnde.Cursor = System.Windows.Forms.Cursors.Default;
            this.btnEnde.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnEnde.Location = new System.Drawing.Point(166, 177);
            this.btnEnde.Name = "btnEnde";
            this.btnEnde.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.btnEnde.Size = new System.Drawing.Size(105, 40);
            this.btnEnde.TabIndex = 14;
            this.btnEnde.Text = "Beenden";
            this.btnEnde.UseVisualStyleBackColor = false;
            this.btnEnde.Click += new System.EventHandler(this.btnEnde_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(285, 237);
            this.Controls.Add(this.Label1);
            this.Controls.Add(this.txtEingabe);
            this.Controls.Add(this.btnNeueForm);
            this.Controls.Add(this.btnEnde);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        internal System.Windows.Forms.Label Label1;
        internal System.Windows.Forms.TextBox txtEingabe;
        internal System.Windows.Forms.Button btnNeueForm;
        public System.Windows.Forms.Button btnEnde;
    }
}

