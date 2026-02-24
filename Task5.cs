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
    public partial class Task5 : Form
    {
        float[] nums = new float[5];
        float[] numsShift = new float[5];
        public Task5()
        {
            InitializeComponent();
        }

        private void Task5_Load(object sender, EventArgs e)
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
                label2.Text = "Массив: " +getBeautifulArrayText(nums);
                numsShift = (float[]) nums.Clone();
            }
            catch (Exception ex) {
                label2.Text = "Неправильный ввод данных";
            }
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

        private void button2_Click(object sender, EventArgs e)
        {
            nums = (float[])numsShift.Clone();
            label2.Text = "Массив: " + getBeautifulArrayText(nums);
            numsShift[0] = nums[nums.Length - 1];
            for (int i = 0; i < nums.Length-1; i++) {
                numsShift[i+1]=nums[i];
            }
            label3.Text = "Сдвинутый массив: " + getBeautifulArrayText(numsShift);
        }
    }
}
