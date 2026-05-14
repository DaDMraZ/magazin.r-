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
    public partial class RegForm : Form
    {
        public RegForm()
        {
            InitializeComponent();
        }

        

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void RegButton_Click_1(object sender, EventArgs e)
        {
            if (ParolTextBox.Text == PovParolTextBox.Text && ParolTextBox.Text != "" && NameTextBox.Text != "" && FamTextBox.Text != "")
            {
                SQLClass.myUpdate("INSERT INTO users (name, fam, login, parol, admin) VALUE ('" + NameTextBox.Text + "', '" + FamTextBox.Text + "', '" + LoginTextBox.Text + "', '" + ParolTextBox.Text + "', '" + "0" + "')");

                MessageBox.Show("Регистрация Прошла Успешно");
                Close();
            }
            else
            {
                MessageBox.Show("Обязательное поле пустое или Пароли не совпадают");

            }

        }
    }
}
