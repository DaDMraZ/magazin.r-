using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Media;
using System.Xml;
using System.Xml.Linq;

namespace magazin
{
    public partial class DopUC : UserControl
    {
        string dop_id;
        Mon part;
        public DopUC(string id)
        {
            InitializeComponent();
            ChangeButton.Visible = false;
            ZakButton.Visible = false; 
            List<string> Doplist = SQLClass.mySelect("SELECT id, name, opic, image FROM dop WHERE id = '" + id + "'");
            NameLabel.Text = Doplist[1];
            OpicTextBox.Text = Doplist[2];
            dop_id = Doplist[0];
            //part[0] = Doplist[0];
            try
            {
                //pictureBox1.Load("http://localhost/magazine/image/" + Doplist[0]);
                //name_image_part = Doplist[1];
                pictureBox1.Load("../../Files/" + Doplist[1]);
            }
            catch (Exception) { }
            part = new Mon(Doplist[0], "", "", "", "");
            try
            {
                pictureBox1.Load("http://localhost/magazine/image/" + Doplist[0]);
            }
            catch (Exception) { }

            if(MainForm.UserName != "")
            {
                ChangeButton.Visible = MainForm.isAdmin;
                OpicTextBox.ReadOnly = !MainForm.isAdmin;
                ZakButton.Visible = true;
            }
            else
            {
                ZakButton.Visible = false;
               
            }
        }
            private void ZakButton_Click(object sender, EventArgs e)
            {
                if(Korzina.kor_list.ContainsKey(part))
                {

                    Korzina.kor_list[part]++;
                    
            }
                else
                {
                     Korzina.kor_list.Add(part, 1);
                }
              
                

            }
        private void ChangeButton_Click(object sender, EventArgs e)
        {
            SQLClass.myUpdate("UPDATE dop SET opic =  '" + OpicTextBox.Text + "' WHERE id = '" + dop_id + "'");
            MessageBox.Show("Изменения Произошло Успешно");
        }

       
    }
}
