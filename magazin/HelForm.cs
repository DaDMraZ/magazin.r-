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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace magazin
{
    public partial class HelForm : Form
    {
        public HelForm(string NameButton)
        {
            InitializeComponent();
            if (NameButton == "HelpAddButton")
            {
                    label1.Text = "Инструкция по добавлению объекта в приложение";
                    textBox1.Text = System.IO.File.ReadAllText("Add.txt");
            }
            else if (NameButton == "HelpDelButton")
            {
                    label1.Text = "Инструкция по удалению объекта из приложения";
                    textBox1.Text = System.IO.File.ReadAllText("Del.txt");
            }
        }
        
                
            
    }
}



