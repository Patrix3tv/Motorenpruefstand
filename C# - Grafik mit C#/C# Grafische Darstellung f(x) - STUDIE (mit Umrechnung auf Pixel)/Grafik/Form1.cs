using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Grafik
{
    public partial class Form1 : Form
    {
        //------------------------- Globale Variablen ----------------------------------------------------------
        //Fest vorgegebene Funktion f(x) - hier: f(x) = Y = 0.1 * (x + 2) * (x + 1) * (x - 3)
        //in fest vorgegebenen Grenzen - hier: Xmin = -3, Xmax = 5 Ymin = -2, Ymax =4, zeichnen:

        //Grafikobjekte deklarieren (Grafiktreiber g, Pens, Brushes und Fonts):
        Graphics g;
        Pen p1 = new Pen(Color.Black);              //Schrwarz, Strichbreite 1 (=voreingestellt)
        Pen p2 = new Pen(Color.Red, 3);             //Rot, Strichbreite 3
        Brush b1 = new SolidBrush(Color.Blue);      //Hier: für die Achsbeschriftung verwendet
        Font f1 = new Font("Times New Roman", 12);  //Schriftsatz, 12er Größe für die Achsenbeschriftung

        // ACHTUNG: Zeichnen nur mit FLOAT-Typen, nicht mit double-Typen möglich !
        float Xmin  = -3;      //Achsenkreuz - Endwerte (Hier: fest voreingestellt)
        float Xmax  = 5;
        float Ymin  = -2;
        float Ymax  = 4;

        float xGesamt;         //gesamter X-Abstand von Xmin nach Xmax
        float yGesamt;         //gesamter Y-Abstand von Ymin nach Ymax

        float Breite;          //picAnzeigen.Width (gesamte Breite, in Pixeln)
        float Höhe;            //picAnzeigen.Height (gesamte Höhe, in Pixeln)

        //Hilfsvariablen zum Zeichnen des Achsenkreuzes und der Funktion:
        float x1, x2, y1, y2;    //ZEICHNEN NUR MIT FLOAT, NICHT DOUBLE - TYPEN MÖGLICH !!!
        float x;

        //------------------------- Funktionen ----------------------------------------------------------
        public Form1()
        {
            InitializeComponent();
        }

        //WICHTIG (!) ...sind die Funktionen FormX und FormY, die stets die eigenen gewählten Koordinaten 
        //meines Achsenkreuzes in die entsprechenden Pixel-Koodinaten zum Zeichnen umrechnen !
        private float FormX(float x)      //Umrechnen der Koordinaten - X-Werte in Pixel
        {
            return Breite / xGesamt * (x - Xmin);
        }
  

        private float FormY(float y)      //Umrechnen der Koordinaten - Y-Werte in Pixel
        {
            return Höhe - (Höhe / yGesamt * (y - Ymin));
        }


        float  f(float x)     //Funktion: f(x)
        {
            float Y;
            Y =  0.1F * (x + 2) * (x - 1) * (x - 3);    //Beispielfunktion - willkürlich festgelegt ("0.1F" --> Umwandlung in FLOAT)
            return Y;
        }


        private void cmdGraph_Click(object sender, EventArgs e)
        {
            achsenkreuz();      //Achsenkreuz mit Beschriftung herstellen.
            zeichnen();         //Funktion in den zuvor festgelegten Grenzen zeichnen.
        }


        private void cmdEnde_Click(object sender, EventArgs e)
        {
            this.Close();
        }


        private void Form1_Load(object sender, EventArgs e)
        {
            g = picAnzeigen.CreateGraphics();
            Breite = picAnzeigen.Width;     //Gesamtlängen der Achsen in Pixeln ermitteln
            Höhe = picAnzeigen.Height;
            xGesamt = Xmax - Xmin;          //Gesamtlängen der X- und Y- Achse - in Realwerten
            yGesamt = Ymax - Ymin;
        }


        void achsenkreuz()   //Achsenkreuz mit Beschriftung herstellen:
        {
            // Achsenkreuz malen und mit Zahlen und Strichen skalieren
            g.Clear(Color.Yellow);   //Hintergrundfarbe = Gelb

            //X - Achse konstruieren:
            x1 = FormX(Xmin);
            y1 = FormY(0);
            x2 = FormX(Xmax);
            y2 = FormY(0);
            g.DrawLine(p1, x1, y1, x2, y2);

            //Y - Achse konstruieren:
            x1 = FormX(0);
            y1 = FormY(Ymin);
            x2 = FormX(0);
            y2 = FormY(Ymax);
            g.DrawLine(p1, x1, y1, x2, y2);

            //Zahlen in X-Richtung:
            // . . . Restliche Zahlen von Xmin bis Xmax selbst machen . . . !
            x1 = FormX(Xmax - 0.04F * xGesamt);     //ACHTUNG ! - die "0.04" in FLOAT umwandeln: 0.04F !
            y1 = FormY(0 - 0.02F * yGesamt);        // s.o. !
            g.DrawString(Xmax.ToString(), f1, b1, x1, y1);

            //Zahlen in Y-Richtung:
            // . . . Restliche Zahlen von Ymin bis Ymax selbst machen . . . !
            x1 = FormX(0 - 0.04F * xGesamt);
            y1 = FormY(Ymax - 0.02F * yGesamt);
            g.DrawString(Ymax.ToString(), f1, b1, x1, y1);

            //Skalierungsstriche in der x- und Y-Achse (nur erster Anzatz):
            float lx = 0.03F * xGesamt;
            float ly = 0.03F * yGesamt;

            //Kurze Striche in der X-Achse an den Zahlen (Länge lx: 0.03 * xGesamt)
            //Hier nur beispielhaft den vorletzen Strich gezeichnet (bei X = Xmax-1)
            //. . . Restliche Striche selbst machen . . . !
            g.DrawLine(p1, FormX(Xmax - 1), FormY(0 - ly / 2), FormX(Xmax - 1), FormY(0 + ly / 2));

            //Kurze Striche in der Y-Achse an den Zahlen (Länge ly: 0.03 * yGesamt)
            //Hier nur beispielhaft den vorletzen Strich gezeichnet (bei Y = Ymax-1)
            //. . . Restliche Striche selbst machen . . . !
            g.DrawLine(p1, FormX(0 - lx / 2), FormY(Ymax - 1), FormX(0 + lx / 2), FormY(Ymax - 1));
        }


        void zeichnen()          //Funktion in den zuvor festgelegten Grenzen zeichnen.
        {
            float Schritt = xGesamt / 1000;        //1000 willkürlich gewählt --> 1000 Werte berechnen.
            for (x = Xmin; x<=Xmax; x+=Schritt)      //In kleinen Tausendstel-Schritten f(x) zeichnen...
            {
                x1 = FormX(x);       //x- und y-Werte in Pixel umrechnen lassen:
                y1 = FormY(f(x));
                x2 = FormX(x + Schritt);
                y2 = FormY(f(x + Schritt));
                //Zeichnen einer kurzen Linie, von x1,y1 nach x2,y2:
                g.DrawLine(p2, x1, y1, x2, y2);
            }
        }
    }
}
