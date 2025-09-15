using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PT_GUIAPP
{
    public partial class MasterForm : Form
    {
        public MasterForm()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            StudentRegistration studentregistrartion=new StudentRegistration();
            studentregistrartion.Show();
            studentregistrartion.MdiParent = this;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            MessageBox.Show("This page is under development");
        }

        private void button3_Click(object sender, EventArgs e)
        {
            MessageBox.Show("This page is under development");

        }

        private void button4_Click(object sender, EventArgs e)
        {
            MessageBox.Show("This page is under development");
        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }
    }
}
