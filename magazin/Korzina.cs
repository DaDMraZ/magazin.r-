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
    public partial class Korzina : UserControl
    {
        public static Dictionary<Mon, int> kor_list = new Dictionary<Mon, int>();

        
        public Korzina()
        {
            InitializeComponent();


            ReDraw();
        }   
            
            
            void ReDraw()
            {
               
                
                Controls.Clear();
                Controls.Add(TitulLabel);
                Controls.Add(SaveButton);
                TitulLabel.Text = "Заказ Пользователя " + MainForm.UserName;
                int y = 80;
                foreach (KeyValuePair<Mon, int> mon_ in kor_list)
                {
                    Mon mon = mon_.Key;

                    PictureBox Pic = new PictureBox();
                    Pic.Location = new Point(50, y);
                    Pic.Size = new Size(60, 160);
                    Pic.SizeMode = PictureBoxSizeMode.Zoom;
                    Pic.Image = mon.pic.Image;
                    Controls.Add(Pic);

                    Label lbl_name = new Label();
                    lbl_name.Text = mon.name;
                    lbl_name.Location = new Point(170, y);
                    lbl_name.Size = new Size(150, 15);
                    Controls.Add(lbl_name);

                    Label lbl_count = new Label();
                    lbl_count.Text = "Количество " ;
                    lbl_count.Location = new Point(340, y);
                    lbl_count.Size = new Size(100, 15);
                    Controls.Add(lbl_count);

                    NumericUpDown lbl_ypral = new NumericUpDown();
                    lbl_ypral.Location = new Point(450, y);
                    lbl_ypral.Size = new Size(150, 15);
                    lbl_ypral.Value = mon_.Value;
                    Controls.Add(lbl_ypral);

                    Button but_del = new Button();
                    but_del.Text = "Удалить";
                    but_del.Location = new Point(650, y);
                    but_del.Size = new Size(150, 50);
                    but_del.Click += new EventHandler(Delete);
                    Controls.Add(but_del);

                    y += 170;

                }

            }

         
            private void Delete(object sender, EventArgs e)
            {
                  Button b = (Button)sender;
                 Dictionary<Mon, int> kor_list_ = new Dictionary<Mon, int>();
                 int i = 0;
                 foreach (KeyValuePair<Mon, int> mon_ in kor_list)
                 {
                     Mon mon = mon_.Key;
                       if (b.Location == new Point(650, 170 * i + 80))
                       {
        
                       }
                       else
                       {
                          kor_list_[mon_.Key] = mon_.Value;
                
                        }
                     i++;
                     kor_list = kor_list_;
                 }
          
                 kor_list = kor_list_;
                 ReDraw();
            }

        private void SaveButton_Click(object sender, EventArgs e)
        {
              foreach(KeyValuePair<Mon, int> mon_ in kor_list)
              {
                SQLClass.myUpdate("DELETE user_id, name, count FROM korzina WHERE user_id, name, count = '" + MainForm.User_id + "', '" + mon_.Key.name + "', '" + mon_.Value + "')");
                SQLClass.myUpdate("INSERT INTO korzina (user_id, name, count) VALUE ('" + MainForm.User_id + "', '" + mon_.Key.name + "', '" + mon_.Value + "')");
                 
              }
              
        
        
        
        
        }

        private void TitulLabel_Click(object sender, EventArgs e)
        {

        }
    }  


} 