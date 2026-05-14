using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Forms;

namespace magazin
{
    public partial class AdminDops : Form
    {
        public AdminDops()
        {
            InitializeComponent();
            for (int i = 0; i < MainForm.mons.Count; i++)
            {
                DelComboBox.Items.Add(MainForm.mons[i].name);
                CovComboBox.Items.Add(MainForm.mons[i].name);
            }
        }
        private void AddButton_Click_1(object sender, EventArgs e)
        {
            if (NameTextBox.Text != "" && OpicTextBox.Text != "")
            {
                 SQLClass.myUpdate("INSERT INTO dop (name, mon_id, opic) VALUES ('" + NameTextBox.Text + "', '" + CovComboBox.Text + "', '" + OpicTextBox.Text + "')");

                if (FileName != "")
                {
                    System.IO.File.Copy(FileName, "../../Files/" + NameTextBox.Text + ".png");

                    MessageBox.Show("Добавлени Прошло Успешно");
                    Close();
                }
                else
                {
                    MessageBox.Show("Обязательное поле пустое не заполнены");
                    return;
                }
            }
        }
    string FileName = "";

        private void LoadPicButton_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                FileName = openFileDialog1.FileName;
                LoadPictureBox.Load(FileName);
            }
        }

        private void DelButton_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Вы Уверены Что Хотите Удалить Выбраный Обьект", "Удаления Обьекта", MessageBoxButtons.YesNo);
            if (result == DialogResult.Yes)
            {
                SQLClass.myUpdate("DELETE FROM dop WHERE name = '" + DelLabel.Text + "'");
                MessageBox.Show("Удалено");
                DelLabel.Text = "";
                DelComboBox.Text = "";
            }

  }     }
}

