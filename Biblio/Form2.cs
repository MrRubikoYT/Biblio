using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Biblio
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void поставкиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form5 myForm2 = new Form5();
            myForm2.Show();
        }

        private void выходToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form1 myForm2 = new Form1();
            myForm2.Show();
        }

        private void издательстваToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form3 myForm2 = new Form3();
            myForm2.Show();
        }

        private void книгиToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form4 myForm2 = new Form4();
            myForm2.Show();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
