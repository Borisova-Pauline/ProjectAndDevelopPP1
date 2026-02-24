using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProjectAndDevelopPP1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button6_Click(object sender, EventArgs e)
        {
            Task6 t6 = new Task6();
            t6.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            task1 t1 = new task1();
            t1.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Task2 t2 = new Task2();
            t2.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Task3 t3 = new Task3();
            t3.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Task4 t4 = new Task4();
            t4.Show();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Task5 t5 = new Task5();
            t5.Show();
        }
    }
}
