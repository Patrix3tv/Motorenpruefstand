using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using System.Runtime.InteropServices;

namespace K8055Test
{

    public partial class Form1 : Form
    {
        #region Unterprogramme der Karte K8055 - ACHTUNG: NICHT ÄNDERN !
        public sealed class api
        {
            [DllImport("k8055d.dll")]
            public static extern int OpenDevice(int devNumber);

            [DllImport("k8055d.dll")]
            public static extern void CloseDevice();

            [DllImport("k8055d.dll")]
            public static extern int ReadAnalogChannel(int Channel);

            [DllImport("k8055d.dll")]
            public static extern void ReadAllAnalog(ref int Data1, ref int Data2);

            [DllImport("k8055d.dll")]
            public static extern void OutputAnalogChannel(int Channel, int Data);

            [DllImport("k8055d.dll")]
            public static extern void OutputAllAnalog(int Data1, int Data2);

            [DllImport("k8055d.dll")]
            public static extern void ClearAnalogChannel(int Channel);

            [DllImport("k8055d.dll")]
            public static extern void SetAllAnalog();

            [DllImport("k8055d.dll")]
            public static extern void ClearAllAnalog();

            [DllImport("k8055d.dll")]
            public static extern void SetAnalogChannel(int Channel);

            [DllImport("k8055d.dll")]
            public static extern void WriteAllDigital(int Data);

            [DllImport("k8055d.dll")]
            public static extern void ClearDigitalChannel(int Channel);

            [DllImport("k8055d.dll")]
            public static extern void ClearAllDigital();

            [DllImport("k8055d.dll")]
            public static extern void SetDigitalChannel(int Channel);

            [DllImport("k8055d.dll")]
            public static extern void SetAllDigital();

            [DllImport("k8055d.dll")]
            public static extern bool ReadDigitalChannel(int Channel);

            [DllImport("k8055d.dll")]
            public static extern int ReadAllDigital();

            [DllImport("k8055d.dll")]
            public static extern int ReadCounter(int CounterNr);

            [DllImport("k8055d.dll")]
            public static extern void ResetCounter(int CounterNr);

            [DllImport("k8055d.dll")]
            public static extern void SetCounterDebounceTime(int CounterNr, int DebounceTime);

            [DllImport("k8055d.dll")]
            public static extern void Version();

            [DllImport("k8055d.dll")]
            public static extern int SearchDevices();

            [DllImport("k8055d.dll")]
            public static extern int SetCurrentDevice(int lngCardAddress);
        }
        #endregion


        //Globale Variablen:
        bool digital1;           //Digitaleingang 1 (True, False)
        bool digital2;           //Digitaleingang 2 (True, False)
        int analog1;             //Analogeingang 1 (0 ... 255)
        int enddrehzahl = 1000;  //Enddrehzahl 1000, 1500 oder 3000 (mit radio-Buttons)
        double umrechnung;   
        int zeitangabe = 50;     //gibt zeit für timer an
        int zaehler = 0;         //zählt bis 200 hoch
        public static String uebergabetext;

        int zeit = 0;
        private FileStream   strom;
        private StreamWriter schreiben;

         
        

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_FormClosed(object sender, FormClosedEventArgs e)
        {
            api.ClearAllDigital();   //Alle Digitalausgänge zurücksetzen (Wichtig! - bleiben sonst EIN)
            api.ClearAllAnalog();    //Alle Analogausgänge zurücksetzen (Wichtig! - bleiben sonst EIN)
            api.CloseDevice();       //K8055 außer Betrieb nehmen
        }
        
        private void Form1_Load(object sender, EventArgs e)
        {
            //Verbindung mit USB-Karte K8055 herstellen:
            int i = 0;
            int CardAddress = -1;
            do
            {
                CardAddress = api.OpenDevice(i);
                if (CardAddress != -1)
                {
                    lblVerbindung.BackColor = Color.Lime;
                    lblVerbindung.Text = "K 8055 auf Adr. " + CardAddress.ToString() + " verbunden";
                }
                else
                {
                    lblVerbindung.BackColor = Color.Red;
                    lblVerbindung.Text = "Keine Verbindung K 8055!";
                }
                i += 1;
            }
            while (i <= 3 && CardAddress == -1);

            //Timereinstellungen für das Lesen der Analogeingänge:
            tmrDigitalLesen.Interval = 100;  //Abtastintervall: HIER auf 100 ms eingestellt
            tmrDigitalLesen.Enabled = true;  //Timer starten, zum dauernden Lesen der Digitaleingänge

            //Timereinstellungen für das Lesen der Analogeingänge:
            tmrAnalogLesen.Interval = zeitangabe;    //s.o. (HIER: 50 ms)
            tmrAnalogLesen.Enabled = false;   //s.o. (Analogeingänge)
        }

        private void tmrDigitalLesen_Tick(object sender, EventArgs e)
        {
             //Digital - Eingang 1 lesen und anzeigen:
            digital1 = api.ReadDigitalChannel(1);
            digital2 = api.ReadDigitalChannel(2);

            int zeitangabe = Convert.ToInt32(numericUpDown1.Value);

            if (digital1 == true)
            {
                MessageBox.Show("Messung bis 200 Messungen", "Messung läuft");

                tmrAnalogLesen.Start();
            }

            if (digital2 == true)
            {
                MessageBox.Show("NOT AUS betätigt", "Messung angehalten");

                tmrAnalogLesen.Stop();
            }
        }

        private void tmrAnalogLesen_Tick(object sender, EventArgs e)
        {
             //Analog - Eingang 1 lesen und anzeigen:
            analog1 = api.ReadAnalogChannel(1);
            lblAnalog1.Text = analog1.ToString();
            string zeile;


            umrechnung = (analog1 * 1.0 / 255) * enddrehzahl;
            lblumrechnung.Text = umrechnung.ToString("0.00");

            zaehler += 1;
            listBox1.Items.Add(umrechnung.ToString("0.00"));

            strom = new FileStream("Motor.txt", FileMode.Append, FileAccess.Write);
            schreiben = new StreamWriter(strom);

            
            
            string umrech = umrechnung.ToString();
            zeile =  zeit + "#" + umrech;

            schreiben.WriteLine(zeile);

            schreiben.Close();

            if (zaehler == 200)
            {
                tmrAnalogLesen.Stop();
                MessageBox.Show("Messung angehalten");
            }

            zeit = zeit + tmrAnalogLesen.Interval;
        }

        private void btnEnde_Click(object sender, EventArgs e)
        {
            this.Close();   //Beenden
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            enddrehzahl = 1000;
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            enddrehzahl = 1500;
        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {
            enddrehzahl = 3000;
        }

        private void btnGrafikAnzeigen_Click(object sender, EventArgs e)
        {
            uebergabetext = lblumrechnung.Text;

            Form2 frm = new Form2();
            frm.Show();
        }

        
    }
}