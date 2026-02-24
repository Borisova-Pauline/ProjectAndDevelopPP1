using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

namespace ProjectAndDevelopPP1
{
    public partial class Task3 : Form
    {
        int[] nums = new int[15];
        public Task3()
        {
            InitializeComponent();
            nums = generateArray(15);
            getBeautifulArrayText(nums);
        }

        private void Task3_Load(object sender, EventArgs e)
        {

        }
        private int[] generateArray(int n)
        {
            Random r = new Random();
            int[] temp = new int[n];
            for(int i = 0; i<n; i++)
            {
                temp[i] = r.Next(10, 51);
            }
            return temp;
        }

        private string evenOddNums(int[] nums)
        {
            int even = 0; //чётное
            int odd = 0; //нечётное
            foreach (var item in nums)
            {
                if (item % 2 == 0)
                {
                    even++;
                }
                else
                {
                    odd++;
                }
            }
            return $"Чётных {even}\nНечётных {odd}";
        }

        private void getBeautifulArrayText(int[] nums)
        {
            label1.Text += "[";
            for (int i = 0; i < nums.Length; i++)
            {
                label1.Text += nums[i];
                if (i < nums.Length - 1)
                {
                    label1.Text += "; ";
                }
                else
                {
                    label1.Text += "]";
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            label2.Text = evenOddNums(nums);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            label1.Text = "Случайный массив: ";
            nums = generateArray(15);
            getBeautifulArrayText(nums);
            label2.Text = "";
        }
    }
}
