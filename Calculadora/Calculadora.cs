using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Calculadora
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        public void Calcular()
        {
            try
            {
                decimal nota1, nota2, nota3, nota4, maiornota, menornota, media;
                nota1 = Convert.ToDecimal(txtnota1.Text);
                nota2 = Convert.ToDecimal(txtnota2.Text);
                nota3 = Convert.ToDecimal(txtnota3.Text);
                nota4 = Convert.ToDecimal(txtnota4.Text);
                maiornota = Convert.ToDecimal(IsTextValidated(lblMaiorNota));
                menornota = Convert.ToDecimal(IsTextValidated(lblMaiorNota));
                media = Convert.ToDecimal(IsTextValidated(lblMaiorNota));

                catch(FormatException)
            {
                Massagebox.Show("Digite números de 0 a 10, com ou sem vírgurla",
                    "Aviso");
            }   


            }
        }
        private void TextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void Button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Label1_Click(object sender, EventArgs e)
        {

        }

        private void Label2_Click(object sender, EventArgs e)
        {

        }

        private void Label3_Click(object sender, EventArgs e)
        {

        }

        private void Label4_Click(object sender, EventArgs e)
        {

        }

        private void Label5_Click(object sender, EventArgs e)
        {

        }

        private void Label6_Click(object sender, EventArgs e)
        {

        }

        private void Label7_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void Button1_Click(object sender, EventArgs e)
        {

        }

        private void Button2_Click(object sender, EventArgs e)
        {
            txtnota1.Text = "";
            txtnota2.Text = "";
            txtnota3.Text = "";
            txtnota4.Text = "";
            lblMaiorNota.Text = "";
            lblMenorNota.Text = "";
            lblMedia.Text = "";
        }
    }
}
