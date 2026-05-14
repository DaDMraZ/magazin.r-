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
    public partial class MonsUC : UserControl
    {
        public MonsUC()
        {
            InitializeComponent();
            ReRead_SQL();
            
        }
        void ReRead_SQL()
        {
            MainForm.mons.Clear();
            List<string> mons_sql = SQLClass.mySelect("SELECT id, name, level, rarity, tip, damage FROM mons");
            for (int i = 0; i < mons_sql.Count; i += 6)
            {
                Mon mon = new Mon(mons_sql[i+1], mons_sql[i+2], mons_sql[i+3], mons_sql[i+4], mons_sql[i+5]);
                MainForm.mons.Add(mon);
            }
           
            int x = 10;
            int y = 10;
            for (int i = 0; i < MainForm.mons.Count; i++)
            {
                MainForm.mons[i].pic.Location = new Point(x, y);
                MainForm.mons[i].pic.Size = new Size( 130, 340);
                MainForm.mons[i].pic.SizeMode = PictureBoxSizeMode.StretchImage;
                MainForm.mons[i].pic.Click += new EventHandler(pictureBox1_Click);
                Controls.Add(MainForm.mons[i].pic);

                MainForm.mons[i].lbl.Location = new Point(x, y + 10);
                MainForm.mons[i].lbl.Size = new Size(120, 20);
                MainForm.mons[i].lbl.TextAlign = ContentAlignment.MiddleCenter;
                Controls.Add(MainForm.mons[i].lbl);

                x += 140;
                if (x + 140 > Width)
                {
                    x = 10;
                    y += 360;
                }
            }


        }
        private void pictureBox1_Click(object sender, EventArgs e)
        {

            for (int i = 0; i < MainForm.mons.Count; i++)
            {

                if (((PictureBox)sender).Tag == MainForm.mons[i].pic.Tag)
                {
                    MonForm MonUC = new MonForm(MainForm.mons[i]);
                    MonUC.Dock = DockStyle.Fill;
                    Controls.Clear();
                    Controls.Add(MonUC);

                }
            }
        }


    }
}
