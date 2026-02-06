using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Smagin_pract11
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            student stud = new student((double)numericUpDown1.Value);
            stud.name = textBox1.Text;
            stud.rost=(double)numericUpDown1.Value;
            stud.ves = (double)numericUpDown2.Value;
            stud.edaced = (double)numericUpDown3.Value;
            stud.SetEat(stud.edaced);
            MessageBox.Show(string.Format($"Студент:{0} \nрост: {1} см \nвес: {2}кг", stud.name,stud.rost,stud.GetEat()));

        }
    }
}
