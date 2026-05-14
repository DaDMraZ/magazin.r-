using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace magazin
{
    public partial class Form1 : Form
    {
        int currentMax2 = 100;
        int currentMax = 11;
        Random rnd = new Random();
        public Form1()
        {
            InitializeComponent();
            MessageBox.Show("Максимальная Ставка Равна  10" );


        }
        
        private void button1_Click(object sender, EventArgs e)
        {
            int number = rnd.Next(1, currentMax);
            label1.Text = number.ToString();
            
            if (number == currentMax - 1)
            {
                var result = MessageBox.Show("Хотите Повысить Ставку?", "ОТЛИЧНО ПОВЫШЕН!", MessageBoxButtons.YesNo);

                if (result == DialogResult.Yes)
                {
                    currentMax = (currentMax - 1) * 10 + 1;
                    number = rnd.Next(1, currentMax);
                    label1.Text = number.ToString();
                    MessageBox.Show("Максимальная Ставка Равна  " + (currentMax - 1));
                }
            }
        } 
        
        

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            int number2 = rnd.Next(1, currentMax2);
            label4.Text = number2.ToString();

            if (number2 == currentMax2 - 11)
            {
                var result = MessageBox.Show("Хотите Повысить Ставку?", "ОТЛИЧНО ПОВЫШЕН!", MessageBoxButtons.YesNo);

                if (result == DialogResult.Yes)
                {
                    currentMax2 = (currentMax2) * 2147483647 + 2147483647;
                    number2 = rnd.Next(1, currentMax2);
                    label4.Text = number2.ToString();
                    MessageBox.Show("Максимальная Ставка Равна  " + currentMax2 * 2147483647 + 2147483647);
                }
            }
        }
    }
    
}