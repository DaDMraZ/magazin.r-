using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Input;
using System.Xml;

namespace magazin
{
    public partial class MonForm : UserControl
    {
        string mon_id;
        Mon mon_;
        public MonForm(Mon mon)
        {
            InitializeComponent();
            ChangeButton.Visible = false;
             mon_ = mon;
            KorButton.Visible = false;
            Text = mon_.name;
            NameLabel.Text = mon_.name;
            LevelLabel.Text = mon_.level;
            pictureBox1.Image = mon_.pic.Image;
            DamageLabel.Text = mon_.Damage;
            TipLabel.Text = mon_.tip;
            RarityLabel.Text = mon_.Rarity;
            
           
            
            List<string> mon_list = SQLClass.mySelect("SELECT id, name, rarity, damage, tip, opic FROM mons WHERE name = '" + mon_.name + "'");
            textBox1.Text = mon_list[5];
            mon_id = mon_list[0];
            try
            {                    


                pictureBox1.Load("../../Files/" + mon_list[1]);
            }
            catch (Exception) { }
            AddSelectedButton.Visible = false;         

            if (MainForm.UserName != "")
            {
                AddSelectedButton.Visible = true;
                KorButton.Visible = true;
                ChangeButton.Visible = MainForm.isAdmin;
                textBox1.ReadOnly = !MainForm.isAdmin;
            }
            else
            {
                KorButton.Visible = false;
                AddSelectedButton.Visible = false;               
            }
            
      
        
        
        }
       
        
      
        
        private void KorButton_Click(object sender, EventArgs e)
        {
            //Korzina.kor_list.Add(mons.Key);
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void ChangeButton_Click(object sender, EventArgs e)
        { 
            SQLClass.myUpdate("UPDATE mons SET opic =  '" + textBox1.Text + "' WHERE id = '" + mon_id + "'");
            MessageBox.Show("Изменения Произошло Успешно");
        }

        private void AddSelectedButton_Click_1(object sender, EventArgs e)
        {

            for (int i = 0; i < MainForm.mons.Count; i++)
            {

                //if (((PictureBox)sender).Tag != MainForm.mons[i].pic.Tag)
               // {
                    MonForm DopUC = new MonForm(MainForm.mons[i]);
                    DopUC.Dock = DockStyle.Fill;
                    Controls.Clear();
                    Controls.Add(DopUC);

               // }
            }
        }
    }
}


       
             


             
           
