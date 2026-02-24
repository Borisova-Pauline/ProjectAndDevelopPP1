using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ProjectAndDevelopPP1
{
    public partial class Task6 : Form
    {
        float[] nums = new float[10];
        public Task6()
        {
            InitializeComponent();
        }

        private void Task6_Load(object sender, EventArgs e)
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
                label2.Text = "Массив: " + getBeautifulArrayText(nums)+"\n\n"+howMuch(nums);
               
            }
            catch (Exception ex)
            {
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
        private string howMuch(float[] nums)
        {
            List<float> numUnic = new List<float>();
            string res = "";
            foreach(float n in nums)
            {
                bool skip = false;
                foreach (var item in numUnic)
                {
                    if (n == item)
                    {
                        skip = true;
                        break;
                    }
                }
                if (skip)
                {
                    continue;
                }
                numUnic.Add(n);
                int i = 0;
                foreach(float nt in nums)
                {
                    if (n == nt)
                    {
                        i++;
                    }
                }
                res += $"Число {n} встречается {i} раз(а)\n";
            }
            return res;
        }
    }
}
