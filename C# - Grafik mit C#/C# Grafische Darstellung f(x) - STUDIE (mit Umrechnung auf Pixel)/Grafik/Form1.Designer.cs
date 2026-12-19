namespace Grafik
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
            this.picAnzeigen = new System.Windows.Forms.PictureBox();
            this.cmdGraph = new System.Windows.Forms.Button();
            this.cmdEnde = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.picAnzeigen)).BeginInit();
            this.SuspendLayout();
            // 
            // picAnzeigen
            // 
            this.picAnzeigen.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.picAnzeigen.Location = new System.Drawing.Point(21, 8);
            this.picAnzeigen.Name = "picAnzeigen";
            this.picAnzeigen.Size = new System.Drawing.Size(600, 450);
            this.picAnzeigen.TabIndex = 18;
            this.picAnzeigen.TabStop = false;
            // 
            // cmdGraph
            // 
            this.cmdGraph.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmdGraph.Location = new System.Drawing.Point(21, 472);
            this.cmdGraph.Name = "cmdGraph";
            this.cmdGraph.Size = new System.Drawing.Size(168, 48);
            this.cmdGraph.TabIndex = 17;
            this.cmdGraph.Text = "Graph zeichnen!";
            this.cmdGraph.Click += new System.EventHandler(this.cmdGraph_Click);
            // 
            // cmdEnde
            // 
            this.cmdEnde.Location = new System.Drawing.Point(461, 488);
            this.cmdEnde.Name = "cmdEnde";
            this.cmdEnde.Size = new System.Drawing.Size(176, 48);
            this.cmdEnde.TabIndex = 16;
            this.cmdEnde.Text = "Beenden";
            this.cmdEnde.Click += new System.EventHandler(this.cmdEnde_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(659, 545);
            this.Controls.Add(this.picAnzeigen);
            this.Controls.Add(this.cmdGraph);
            this.Controls.Add(this.cmdEnde);
            this.Name = "Form1";
            this.Text = "Grafische Darstellung einer mathematischen Funktion f(x) - Studie";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.picAnzeigen)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        internal System.Windows.Forms.PictureBox picAnzeigen;
        internal System.Windows.Forms.Button cmdGraph;
        internal System.Windows.Forms.Button cmdEnde;
    }
}

