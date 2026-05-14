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
    public partial class DopiForm : UserControl
    {
        

        public DopiForm(string mon_id)
        {
        InitializeComponent();
            DopLabel.Text = "Комплектующие для товара: " + SQLClass.mySelect("SELECT id, name FROM mons WHERE id = '" + mon_id + "'")[0];
            List<string> dop = SQLClass.mySelect("SELECT name, image, mon_id FROM dop WHERE mon_id = '" + mon_id + "'");
            int y = 40;
            for (int i = 0; i < dop.Count; i += 2)
            {
                PictureBox pic = new PictureBox();
                pic.Location = new Point(20, y);
                pic.Size = new Size(100, 100);
                pic.BorderStyle = BorderStyle.FixedSingle;
                pic.SizeMode = PictureBoxSizeMode.Zoom;
                try          
                {
                    pic.Load("http://localhost/magazine/image/" + dop[i + 1]);
                }
                catch (Exception) { }
                Controls.Add(pic);

                Label label = new Label();
                label.Location = new Point(140, y + 50);
                label.Size = new Size(500, 20);
                label.Text = dop[i];
                Controls.Add(label);

                y += 125;


            }
        
        }


        
    }
}
