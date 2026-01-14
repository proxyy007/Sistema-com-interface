using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SistemaPrincipal
{
    public partial class Form1 : Form
    {

        float n1, n2, n3, n4, media;

        private void btnlimpar_Click(object sender, EventArgs e)
        {
            txtnota1.Text = "";
            txtnota2.Text = "";
            txtnota3.Text = "";
            txtnota4.Text = "";
            txtsituacao.Text = "";
            txtmedia.Text = "";

        }

        string situacao;
        public Form1()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            n1 = float.Parse(txtnota1.Text);
            n2 = float.Parse(txtnota2.Text);
            n3 = float.Parse(txtnota3.Text);
            n4 = float.Parse(txtnota4.Text);

            media = (n1 + n2 + n3 + n4) / 4;

            txtmedia.Text = Convert.ToString(media);

            
        }

    }
}
