using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;

namespace PT_GUIAPP
{
    public partial class StudentRegistration : Form
    {
        public StudentRegistration()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Text = "";
            textBox2.Text = "";
            textBox3.Text = "";
            dateTimePicker1.Text = "";
            radioButton1.Checked = false;
            radioButton2.Checked = false;
            radioButton3.Checked = false;
            comboBox1.Text = "";
            comboBox2.Text = "";

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "" || textBox2.Text == "" || textBox3.Text == "" || dateTimePicker1.Text == "" || comboBox1.Text == "" || comboBox2.Text == "")
            {
                MessageBox.Show("All fields are required!");
            }
            else
            {
                MessageBox.Show("Message saved successfully!");
                string stucode, sname, add, dob, year, course;
                string result;
                stucode = "Student Code:" + textBox1.Text + "\n";
                sname = "Student Name: " + textBox2.Text + "\n";
                add = "Address: " + textBox3.Text + "\n";
                dob = "Date of birth: " + dateTimePicker1.Text + "\n";
                //gen="Gender: "+radioButton
                year = "Year : " + comboBox1.Text + "\n";
                course = "Course:"+comboBox2.Text + "\n";
                result = stucode + sname + add + dob +  year + course;
                MessageBox.Show(result);
                MessageBox.Show("Data saved successfully!");
                dataGridView1.Rows.Add(textBox1.Text, textBox2.Text, textBox3.Text, dateTimePicker1.Text,radioButton2.Text
                    
                    ,comboBox1.Text, comboBox2.Text);
            }
        }

        private void StudentRegistration_Load(object sender, EventArgs e)
        {
            dataGridView1.ColumnCount = 8;
            dataGridView1.Columns[0].HeaderText = "Student Code";
            dataGridView1.Columns[1].HeaderText = "Student Name";
            dataGridView1.Columns[2].HeaderText = "Address";
            dataGridView1.Columns[3].HeaderText = "Date of Birth";
            dataGridView1.Columns[4].HeaderText = "Gender";
            dataGridView1.Columns[5].HeaderText = "Year";
            dataGridView1.Columns[6].HeaderText = "Course";

        }
    }
}
