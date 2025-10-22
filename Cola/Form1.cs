using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Cola
{
    public partial class Form1 : Form
    {

        Queue<string> cola = new Queue<string>();


        public Form1()
        {
            InitializeComponent();


            timer1.Interval = 5000;


            timer1.Tick += timer1_Tick;
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            string element = tbElemento.Text;

            cola.Enqueue(element);

            lblCola.Text = GetMostrar();

            tbElemento.Clear();
            tbElemento.Focus();



        }


        private string GetMostrar()
        {
            string msn = "";

            if (cola.Count == 0)
            {

                btnSacar.Enabled = false;
                btnPeek.Enabled = false;

                timer1.Stop();

                return "";

                MessageBox.Show("No hay elementos");

            }

            btnPeek.Enabled = true;
            btnSacar.Enabled = true;


            foreach (String element in cola)
            {
                msn += " " + element + " | ";
            }
            return msn;

        }

        private void btnSacar_Click(object sender, EventArgs e)
        {

            timer1.Start();


            

        }

        private void Sacar()
        {

            if (cola.Count > 0)
            {

                cola.Dequeue();

                lblCola.Text = GetMostrar();



            }
            else
            {

                MessageBox.Show("No hay elementos");
                timer1.Stop();


            }

                
        }



        private void btnPeek_Click(object sender, EventArgs e)
        {

            MessageBox.Show(cola.Peek());




        }

        private void timer1_Tick(object sender, EventArgs e)
        {

        }
    }
}
