using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Robot_modestov
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                robot [] robots = new robot[3];
                for (int i = 0; i < 3; i++) robots[i] = new robot();

                robots[0].kollife = Convert.ToInt32(textBox1.Text);
                robots[1].kollife = Convert.ToInt32(textBox2.Text);
                robots[2].kollife = Convert.ToInt32(textBox3.Text);

                int startLife1 = robots[0].kollife;

                label1.Text = "робот 1 до: " + robots[0].kollife;
                label4.Text = "робот 2 до: " + robots[1].kollife;
                label6.Text = "робот 3 до: " + robots[2].kollife;

                robots[0].Min(startLife1);
                robots[0].ApplyLogic(startLife1, new robot[] { robots[1], robots[2] });

                label2.Text = "робот 1 после: " + robots[0].getlife();
                label3.Text = "робот 2 после: " + robots[1].getlife();
                label5.Text = "робот 3 после: " + robots[2].getlife();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Произошла ошибка ввода");
            }
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }
    }
}
