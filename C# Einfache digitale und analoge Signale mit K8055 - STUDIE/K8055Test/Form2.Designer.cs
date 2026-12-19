namespace K8055Test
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.btnGrafikBeenden = new System.Windows.Forms.Button();
            this.chart1 = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.lblXWert = new System.Windows.Forms.Label();
            this.lblYWert = new System.Windows.Forms.Label();
            this.picAnzeigen = new System.Windows.Forms.PictureBox();
            this.btnGraph = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.chart1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picAnzeigen)).BeginInit();
            this.SuspendLayout();
            // 
            // btnGrafikBeenden
            // 
            this.btnGrafikBeenden.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnGrafikBeenden.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGrafikBeenden.Location = new System.Drawing.Point(430, 398);
            this.btnGrafikBeenden.Name = "btnGrafikBeenden";
            this.btnGrafikBeenden.Size = new System.Drawing.Size(144, 40);
            this.btnGrafikBeenden.TabIndex = 45;
            this.btnGrafikBeenden.Text = "zurück";
            this.btnGrafikBeenden.UseVisualStyleBackColor = false;
            this.btnGrafikBeenden.Click += new System.EventHandler(this.btnGrafikBeenden_Click);
            // 
            // chart1
            // 
            chartArea1.Name = "ChartArea1";
            this.chart1.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            this.chart1.Legends.Add(legend1);
            this.chart1.Location = new System.Drawing.Point(243, 12);
            this.chart1.Name = "chart1";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            this.chart1.Series.Add(series1);
            this.chart1.Size = new System.Drawing.Size(352, 98);
            this.chart1.TabIndex = 47;
            this.chart1.Text = "chart1";
            // 
            // btnUpdate
            // 
            this.btnUpdate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnUpdate.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdate.Location = new System.Drawing.Point(280, 398);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(144, 40);
            this.btnUpdate.TabIndex = 48;
            this.btnUpdate.Text = "Update";
            this.btnUpdate.UseVisualStyleBackColor = false;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // lblXWert
            // 
            this.lblXWert.Location = new System.Drawing.Point(162, 398);
            this.lblXWert.Name = "lblXWert";
            this.lblXWert.Size = new System.Drawing.Size(61, 40);
            this.lblXWert.TabIndex = 49;
            this.lblXWert.Text = "lblXWert";
            // 
            // lblYWert
            // 
            this.lblYWert.Location = new System.Drawing.Point(229, 398);
            this.lblYWert.Name = "lblYWert";
            this.lblYWert.Size = new System.Drawing.Size(49, 40);
            this.lblYWert.TabIndex = 50;
            this.lblYWert.Text = "lblYWert";
            // 
            // picAnzeigen
            // 
            this.picAnzeigen.Location = new System.Drawing.Point(12, 12);
            this.picAnzeigen.Name = "picAnzeigen";
            this.picAnzeigen.Size = new System.Drawing.Size(562, 368);
            this.picAnzeigen.TabIndex = 51;
            this.picAnzeigen.TabStop = false;
            // 
            // btnGraph
            // 
            this.btnGraph.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnGraph.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGraph.Location = new System.Drawing.Point(12, 398);
            this.btnGraph.Name = "btnGraph";
            this.btnGraph.Size = new System.Drawing.Size(144, 40);
            this.btnGraph.TabIndex = 52;
            this.btnGraph.Text = "Graph zeichnen!";
            this.btnGraph.UseVisualStyleBackColor = false;
            this.btnGraph.Click += new System.EventHandler(this.btnGraph_Click);
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(593, 450);
            this.Controls.Add(this.btnGraph);
            this.Controls.Add(this.picAnzeigen);
            this.Controls.Add(this.lblYWert);
            this.Controls.Add(this.lblXWert);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.chart1);
            this.Controls.Add(this.btnGrafikBeenden);
            this.Name = "Form2";
            this.Text = "Form2";
            this.Load += new System.EventHandler(this.Form2_Load);
            ((System.ComponentModel.ISupportInitialize)(this.chart1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picAnzeigen)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        internal System.Windows.Forms.Button btnGrafikBeenden;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart1;
        internal System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Label lblXWert;
        private System.Windows.Forms.Label lblYWert;
        private System.Windows.Forms.PictureBox picAnzeigen;
        internal System.Windows.Forms.Button btnGraph;
    }
}