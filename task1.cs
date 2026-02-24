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
    public partial class task1 : Form
    {
        float[] nums = new float[10];
        public task1()
        {
            InitializeComponent();
        }

        private void task1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                nums[0] = Convert.ToSingle(textBox1.Text);
                nums[1] = Convert.ToSingle(textBox2.Text);
                nums[2] = Convert.ToSingle(textBox3.Text);
                nums[3] = Convert.ToSingle(textBox4.Text);
                nums[4] = Convert.ToSingle(textBox5.Text);
                nums[5] = Convert.ToSingle(textBox6.Text);
                nums[6] = Convert.ToSingle(textBox7.Text);
                nums[7] = Convert.ToSingle(textBox8.Text);
                nums[8] = Convert.ToSingle(textBox9.Text);
                nums[9] = Convert.ToSingle(textBox10.Text);
                float sum = 0;
                for (int i = 0; i < nums.Length; i++)
                {
                    sum += nums[i];
                }
                label2.Text = "Ответ: " + sum;
            }
            catch (Exception ex)
            {
                label2.Text = "Неправильный ввод элемента/ов";
            }
        }
    }
}
