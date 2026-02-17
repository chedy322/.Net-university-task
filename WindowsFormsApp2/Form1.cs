using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private double CalculateSpeedInMeter(double speed)
        {
            return speed / 3.6;
        }

       
        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                textBox4.Text = CalculateSpeedInMeter(double.Parse(textBox3.Text)).ToString();
            }
            catch (Exception err)
            {
                MessageBox.Show("Error: " + err.Message);
            }

        }
    }
}
