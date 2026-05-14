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
    public partial class InfoPanel : Form
    {
        public InfoPanel()
        {
            InitializeComponent();

        }

       private void TabComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (TabComboBox.Text == "mons")
            {
                List<string> list = SQLClass.mySelect("SELECT id, name, level, rarity, tip, damage FROM mons");
                int y = 50;
                for (int i = 0; i < list.Count; i+=1)
                {
                    Label lbl_id = new Label();
                    lbl_id.Location = new Point(10, y);
                    lbl_id.Size = new Size(150, 20);
                    lbl_id.Text = list[i];
                    Controls.Add(lbl_id);

                    Label lbl_name = new Label();
                    lbl_name.Location = new Point(20, y);
                    lbl_name.Size = new Size(150, 20);
                    lbl_name.Text = list[i + 1];
                    Controls.Add(lbl_id);

                    Button btn_delete = new Button();
                    btn_delete.Location = new Point(400, y);
                    btn_delete.Size = new Size(120, 120);
                    btn_delete.Font = new Font("Microsoft Sans Serif", 10);
                    btn_delete.Text = "Удалить";
                    btn_delete.Click += new EventHandler(DeleteMons);
                    Controls.Add(btn_delete);
                    
                    
                    List<string> mon = SQLClass.mySelect("SELECT name FROM mons WHERE id = '" + list[i] + "'");

                    Label lbl_mon = new Label();
                    lbl_mon.Location = new Point(30, y);
                    lbl_mon.Size = new Size(150, 20);
                    lbl_mon.Text = list[i];
                    Controls.Add(lbl_id);

                    y += 25;
               
                }
                

                y += 50;
            }
        }
        private void DeleteMons(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            int y = btn.Location.Y;

            foreach (Control ctrl in Controls)
            {
                if (ctrl.Location == new Point(10, y))
                {
                    SQLClass.myUpdate("DELETE FROM mons WHERE id = '" + ctrl.Tag + "'");
                    MessageBox.Show("Успешно УДАЛЁН");
                    TabComboBox_SelectedIndexChanged(sender, e);
                }
            }
        }    
    }        
}      


