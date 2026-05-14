using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using System.Data.Common;

namespace magazin
{ 
   public struct Mon
   {
        
        public string name;
        public string tip;        
        public PictureBox pic;
        public Label lbl;
        public string level;
        public string Rarity ;
        public string Damage ;
        public Mon(string _name, string _tip,string _rarity, string _damage, string _level)
        {
            name = _name;
            tip = _tip;
            pic = new PictureBox();
            Rarity = _rarity;
            level = _level;
            Damage = _damage;
            try
            {
                pic.Load("../../Files/" + name + ".png");
            }
            catch (Exception) { }
            pic.Tag = name;
            lbl = new Label();
            lbl.Text = name;
        }
   }
    public partial class MainForm : Form
    {
        public static List<Mon> mons = new List<Mon>();
        public static List<Mon> parts = new List<Mon>();
        public static string UserName = "";
        public static string User_id = "";
        public static bool isAdmin = false;
       

        public MainForm()
        { 
            InitializeComponent();
            
            FiltrPanel.Height = button1.Height;
            HelloLabel.Visible = false;
            AdminButton.Visible = false;     
            VKorButton.Visible = false;      

            MonsUC monsUC = new MonsUC();
            monsUC.Dock = DockStyle.Fill;
            CatalPanel.Controls.Clear();
            CatalPanel.Controls.Add(monsUC);
            

            DizForm.ReadDesign();
            DizForm.ApplyDesign(this);
            APIClass.Weather();
            string znak = "";
            if(APIClass.temp > 0)
            {
                znak += "+";
            }
            WeatherLabel.Text = "Температура В Ульяновске Сейчас: " + Math.Round(APIClass.temp) + "°c";
            
            

          
        }
            
        
       
        
        private void FoundButton_Click(object sender, EventArgs e)
        {
            int y = 10;
            int x = 10;
            for (int i = 0; i < mons.Count; i++)
            {
                mons[i].pic.Visible = true;
                mons[i].lbl.Visible = true;

                if (NameTextBox.Text != "" && !mons[i].name.Contains(NameTextBox.Text))
                {
                    mons[i].pic.Visible = false;
                    mons[i].lbl.Visible = false;
                }

                if (RarityComboBox.Text != "" && !mons[i].Rarity.Contains(RarityComboBox.Text))
                {
                    mons[i].pic.Visible = false;
                    mons[i].lbl.Visible = false;           
                }
               
                if (TipComboBox.Text != "" && !mons[i].tip.Contains(TipComboBox.Text))
                {
                    mons[i].pic.Visible = false;
                    mons[i].lbl.Visible = false;
                }
                if (LevelTextBox.Text != "" && !mons[i].level.Contains(LevelTextBox.Text))
                {
                    mons[i].pic.Visible = false;
                    mons[i].lbl.Visible = false;
                }



                if (mons[i].pic.Visible)
                {
                    mons[i].pic.Location = new Point(x, y);
                    mons[i].lbl.Location = new Point(x, y + 345);

                    x += 140;
                    if (x + 140 > CatalPanel.Width)
                    {
                        x = 10;
                        y += 370;
                    }
                }
            } 
        }
        private void CatalPanel_Paint_1(object sender, PaintEventArgs e)
        {
             FoundButton_Click(null, null);
        }
        private void ModelTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode == Keys.Enter)
            {
                FoundButton_Click(null, null);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
           RegForm regForm = new RegForm();
           regForm.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (AuthButton.Text == "Выйти")
            {
                CatalPanel.Controls.Clear();         
                AuthPanel.Controls.Clear();
                AuthPanel.Controls.Add(label3);
                AuthPanel.Controls.Add(PasTextBox);
                AuthPanel.Controls.Add(label4);
                AuthPanel.Controls.Add(LogTextBox);
                AuthPanel.Controls.Add(AuthButton);
                AuthButton.Text = "Войти";
                AuthPanel.Controls.Add(RegButton);
                PasTextBox.Text = "";
                LogTextBox.Text = "";
                UserName = "";
                isAdmin = false;
            }
            else
            {
                List<string> users = SQLClass.mySelect("SELECT id, name, fam, login, parol, admin FROM users");
                for (int i=0; i<users.Count; i+=6)
                {
                    if (LogTextBox.Text == users[i+3] &&  PasTextBox.Text == users[i+4])
                    {
                        User_id = users[i+4];
                        UserName = users[i+2] + " " + users[i+1];
                        isAdmin = (users[i+5] == "1");
                    }
                }

                if (UserName != "")
                {
                    AuthPanel.Controls.Clear();
                    AuthPanel.Controls.Add(HelloLabel);
                    AuthPanel.Controls.Add(VKorButton);
                    HelloLabel.Visible = true;
                    AuthPanel.Controls.Add(AuthButton);
                    AuthButton.Text = "Выйти";
                    HelloLabel.Text = "Вы авторизовались как  " + UserName;
                    VKorButton.Visible = true;
                    AuthPanel.Controls.Add(AdminButton);
                    AdminButton.Visible = isAdmin;
                }
                else
                {
                    MessageBox.Show("Введен неверный логин/пароль или Вы не зарегистрированны");
                    PasTextBox.Text = "";
                    LogTextBox.Text = "";
                }
            }

        }
        private void AdminButton_Click(object sender, EventArgs e)
        {
           ChooseForm form = new ChooseForm();
            form.ShowDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (FiltrPanel.Height == button1.Height)
            {
                FiltrPanel.Height = 140;
                button1.Text = "Cкрыть";
            }
            else
            {

                FiltrPanel.Height = button1.Height;
                button1.Text = "Раскрыть";
            }
        }
        private void MainForm_Load(object sender, EventArgs e)
        {
           List<string> mons_list = SQLClass.mySelect("SELECT id, name FROM mons");
            for (int i = 0; i < mons_list.Count; i+=2)
            {
         
                TreeNode node0 = new TreeNode(mons_list[i+1]);
                node0.Tag = mons_list[i+1];
                treeView1.Nodes[0].Nodes.Add(node0);


                List<string> dop_list = SQLClass.mySelect("SELECT id, name FROM dop WHERE mon_id = '" + mons_list[i] + "'");
                for (int j = 0; j < dop_list.Count; j += 2)
                {
                    TreeNode node1 = new TreeNode(dop_list[j+1]);
                    node1.Tag = dop_list[j];
                    node0.Nodes.Add(node1);

                }
            }
        }
        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void treeView1_AfterSelect(object sender, TreeViewEventArgs e)
        {
            if(e.Node.Level == 0)
            {
                    MonsUC monUC = new MonsUC();
                    monUC.Dock = DockStyle.Fill;
                    CatalPanel.Controls.Clear();
                    CatalPanel.Controls.Add(monUC);
            }
            else if (e.Node.Level == 1)
            {
                for (int i = 0; i < MainForm.mons.Count; i++)
                {
                    if (e.Node.Tag.ToString() == MainForm.mons[i].pic.Tag.ToString())
                    {
                        MonForm MonsUC = new MonForm(MainForm.mons[i]);
                        MonsUC.Dock = DockStyle.Fill;
                        CatalPanel.Controls.Clear();
                        CatalPanel.Controls.Add(MonsUC);

                    }
                }
            }
            else if (e.Node.Level == 2)
            {
                DopUC dopUC = new DopUC(e.Node.Tag.ToString());
                dopUC.Dock = DockStyle.Fill;
                CatalPanel.Controls.Clear();
                CatalPanel.Controls.Add(dopUC);
            }
        }     
        private void VKorButton_Click(object sender, EventArgs e)
        {
            Korzina korzina = new Korzina();
            korzina.Dock = DockStyle.Fill;
            CatalPanel.Controls.Clear();
            CatalPanel.Controls.Add(korzina);
        }

        private void DizButton_Click(object sender, EventArgs e)
        {
            DizForm dizForm = new DizForm();
            dizForm.ShowDialog();
            DizForm.ApplyDesign(this);
        }

        private void panel2_Resize(object sender, EventArgs e)
        {
            FoundButton_Click(null, null);
        }

        private void CatalPanel_Resize(object sender, EventArgs e)
        {
            FoundButton_Click(null, null);
        }

        private void button2_Click_1(object sender, EventArgs e)
        {

            Form1 form = new Form1();
            form.ShowDialog();


        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            Form2 form = new Form2();
            form.ShowDialog();
        }
    }
}
       


