using System;
using System.CodeDom.Compiler;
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
    public partial class Task4 : Form
    {
        float[] nums = new float[5];
        public Task4()
        {
            InitializeComponent();
        }

        private void Task4_Load(object sender, EventArgs e)
        {

        }

        private string getBeautifulArrayText(float[] nums)
        {
            string text = "[";
            for (int i = 0; i < nums.Length; i++)
            {
                text += nums[i];
                if (i < nums.Length - 1)
                {
                    text += "; ";
                }
                else
                {
                    text += "]";
                }
            }
            return text;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            label2.Text = "Оригинальный массив: ";
            label3.Text = "Реверс массива: ";
            try
            {
                nums[0] = Convert.ToSingle(textBox1.Text);
                nums[1] = Convert.ToSingle(textBox2.Text);
                nums[2] = Convert.ToSingle(textBox3.Text);
                nums[3] = Convert.ToSingle(textBox4.Text);
                nums[4] = Convert.ToSingle(textBox5.Text);
                label2.Text+= getBeautifulArrayText(nums);

                for (int i = 0; i < nums.Length / 2; i++) {
                    float temp = nums[i];
                    nums[i] = nums[nums.Length - 1-i];
                    nums[nums.Length - 1 - i] = temp;
                }
                label3.Text += getBeautifulArrayText(nums);
            }
            catch (Exception ex) {
                label2.Text += "Неправильный ввод чисел массива";
            }
        }
    }
}
