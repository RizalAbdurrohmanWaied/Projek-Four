using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace TugasDPKProjekJajan
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void btnYa_Click(object sender, EventArgs e)
        {
            string jmljajan = txtInput.Text;

            if (string.IsNullOrWhiteSpace(txtInput.Text))
            {
                MessageBox.Show("Jangan kosoangkan input nya");
                return;
            }
            else
            {
                MessageBox.Show("Jajan di proses, tekan OK umtuk melanjutkan");

                Program.Masukan[Program.Jml] = jmljajan;
                Program.Jml++;

                Form2 form2 = new Form2();
                form2.Show();
                this.Hide();
            }
        }

        private void btnTidak_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Oke,jajan dengan bijak ya..");
            Environment.Exit(0);
        }

        private void Form_Closed(object sender, FormClosedEventArgs e)
        {
            Environment.Exit(0);
        }
    }
}
