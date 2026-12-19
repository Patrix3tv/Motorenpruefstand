using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Arbeiten_mit_mehreren_Forms
{
    public partial class Form1 : Form
    {
    // ACHTUNG! man muss folgendermaßen vorgehen, wenn man eine 
    // neue Form erstellen und verwenden will 
    // hier: Dateiname Form2.cs, C#-Name (im 
    // Eigenschaftenfenster eingestellt): Form2
    // Über Menü: Projekt > Windows Form hinzufügen... > dann 
    // Dateinamen angeben - hier: Form2 (ergibt Form2.cs)

    // Im Eigenschaftenfenster weitere Grundeinstellungen 
    // vornehmen (C#-Name, Überschrift etc.)

    // Dann eine neue Instanz dieser neuen Form bilden
    // und auf diese Instanz (hier: frm2) können alle Befehle (z.B. Show,
    // Hide usw.) angewendet werden!

    // Hier ist eine Variable, die auf Form1 erzeugt wird, auch auf Form2 sichtbar!


        // PUBLIC und statisch (!) deklarierte Variable "übergabetext", damit sie auch in Form2 "sichtbar" ist.
        public static String übergabetext;

        public Form1()
        {
            InitializeComponent();
        }


        private void btnNeueForm_Click(object sender, EventArgs e)
        {
            übergabetext = txtEingabe.Text; // String aus Textfeld übernehmen

            Form2 frm2 = new Form2();   // Objekt frm2 aus Form2 erzeugen
            frm2.Show();                // dieses Objekt frm2 jetzt öffnen

        }


        private void btnEnde_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
