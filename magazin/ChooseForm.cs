using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace magazin
{
    public partial class ChooseForm : Form
    {
        public ChooseForm()
        {
            InitializeComponent();
            
        
        }

        private void MonsButton_Click(object sender, EventArgs e)
        {
            AdminForm form = new AdminForm();
            form.ShowDialog();
        }

        private void DopButton_Click(object sender, EventArgs e)
        {
            AdminDops form = new AdminDops();
            form.ShowDialog();
        }

        private void InfoForm_Click(object sender, EventArgs e)
        {
            InfoPanel form = new InfoPanel();
            form.ShowDialog();
        }
    }
}
