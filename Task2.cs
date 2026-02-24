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
    public partial class Task2 : Form
    {
        Random random = new Random();
        int n = 0;
        public Task2()
        {
            InitializeComponent();
        }

        private void Task2_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                n = int.Parse(textBox1.Text);
                int[] nums = new int[n];
                int min = 101;
                int max = 0;
                string text = "[";
                for (int i = 0; i < nums.Length; i++)
                {
                    nums[i] = random.Next(1, 101);
                    if(nums[i] < min) min = nums[i];
                    if(nums[i] > max) max = nums[i];
                    text += nums[i];
                    if(i<nums.Length-1)
                    {
                        text += "; ";
                    }
                    else
                    {
                        text += "]\nmin="+min+"\nmax="+max;
                    }
                }
                label2.Text = text;

            }
            catch (Exception ex) {
                label2.Text = "Ошибка ввода размера массива. Попробуйте снова";
            }
        }
    }
}
