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
    public partial class AdminForm : Form
    {
        public AdminForm()
        {
            InitializeComponent();
            for (int i = 0; i < MainForm.mons.Count; i++) 
            { 
             DelComboBox.Items.Add(MainForm.mons[i].name);
            }   
        }

        private void AddButton_Click(object sender, EventArgs e)
        {
            if (LevelTextBox.Text != "" && RarityComboBox.Text != "" && TipComboBox.Text != "" && DamageTextBox.Text != "")
            {
                SQLClass.myUpdate("INSERT INTO mons (name, level, rarity, tip, damage, opic) VALUES ('" + NameTextBox.Text + "', '" + LevelTextBox.Text + "', '" + RarityComboBox.Text + "', '" + TipComboBox.Text + "', '" + DamageTextBox.Text + "', '" + OpicTextBox.Text + "')");

                if (FileName != "")
                {
                    System.IO.File.Copy(FileName, "../../Files/" + NameTextBox.Text + ".png");
                }

                MessageBox.Show("Добавлени Прошло Успешно");
                Close();
            }
            else
            {
                MessageBox.Show("Обязательное поле пустое не заполнены");
                return;
            }



        }


       string FileName = "";
        private void LoadPicButton_Click_1(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                FileName = openFileDialog1.FileName;
                LoadPictureBox.Load(FileName);
            }
        }

        private void DelComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            DelLabel.Text = DelComboBox.Text;
        }

        private void DeletePanel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void DelButton_Click(object sender, EventArgs e)
        {
            var result = MessageBox.Show("Вы Уверены Что Хотите Удалить Выбраный Обьект", "Удаления Обьекта", MessageBoxButtons.YesNo);
            if (result == DialogResult.Yes)
            {
                SQLClass.myUpdate("DELETE FROM mons WHERE name = '" + DelLabel.Text + "'");
                MessageBox.Show("Удалено");
                DelLabel.Text = "";
                DelComboBox.Text = "";
            }
        }
        private void RaretyComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        private void HelpAddButton_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            HelForm help = new HelForm(btn.Name);
            help.Show();
        }

        private void HelpDelButton_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            HelForm help = new HelForm(btn.Name);
            help.Show();
        }
    }
}



    

