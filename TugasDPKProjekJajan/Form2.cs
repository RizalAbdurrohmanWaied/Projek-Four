using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TugasDPKProjekJajan
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        int totalUang = 0;
        int hitungInput = 1;

        private void button1_Click(object sender, EventArgs e)
        {
            int batasJajan = int.Parse(Program.Masukan[0]);

            if (hitungInput < batasJajan)
            {
                if (int.TryParse(txtInputJajan.Text, out int harga))
                {
                    hitungInput++;
                    totalUang += harga;

                    label2.Text = "Jajan Ke - " + hitungInput;
                    textBox1.Text = totalUang.ToString();

                    txtInputJajan.Clear();
                    txtInputJajan.Focus();

                    if (hitungInput == batasJajan)
                    {
                        button1.Enabled = false;
                    }
                }
            }
        }

        private void Form_Closed(object sender, FormClosedEventArgs e)
        {
            Environment.Exit(0);
        }
    }
}
