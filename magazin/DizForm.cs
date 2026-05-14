using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;
using System.Windows.Forms;

namespace magazin
{
    public partial class DizForm : Form
    {
        public static Font LABEL_FONT;
        public static Color LABEL_FONT_COLOR;
        public static Color PANEL_COLOR;
        public static Font TEXTBOX_FONT;
        public static Color TEXTBOX_FONT_COLOR;
        public static Font BUTTON_FONT;
        public static Color BUTTON_FONT_COLOR;
        public static Color BUTTON_COLOR;

        public DizForm()
        {
            InitializeComponent();
        }

        private void Labelbutton_Click(object sender, EventArgs e)
        {
            if (LabelfontDialog.ShowDialog() == DialogResult.OK)
            {
                LABEL_FONT = LabelfontDialog.Font;
                LABEL_FONT_COLOR = LabelfontDialog.Color;
                DizForm_Load(null, null);

                SQLClass.myUpdate("DELETE FROM design WHERE type = '" + PrimerLabel.GetType() + "' AND parametr = 'FONT'");
                SQLClass.myUpdate("DELETE FROM design WHERE type = '" + PrimerLabel.GetType() + "' AND parametr = 'FONT_COLOR'");
                SQLClass.myUpdate("INSERT INTO design(type, parametr, value) VALUE ('" + PrimerLabel.GetType() + "', 'FONT', '" + LABEL_FONT.Name + ";"
                    + LABEL_FONT.Size.ToString() + "')");
                SQLClass.myUpdate("INSERT INTO design (type, parametr, value) VALUE ('" + PrimerLabel.GetType() + "', 'FONT_COLOR', '" + LABEL_FONT_COLOR.ToArgb() + "')");
            }
        }
        private void DizForm_Load(object sender, EventArgs e)
        {
            PrimerLabel.Font = LABEL_FONT;
            PrimerLabel.ForeColor = LABEL_FONT_COLOR;
            PrimerPanel.BackColor = PANEL_COLOR;
            PrimerTextBox.Font = TEXTBOX_FONT;
            PrimerTextBox.ForeColor = TEXTBOX_FONT_COLOR;
            PrimerButton.BackColor = BUTTON_COLOR;
            PrimerButton.Font = BUTTON_FONT;
            PrimerButton.ForeColor = BUTTON_FONT_COLOR;
        }

        public static void ApplyDesign(Control Form)
        {
            foreach (Control control in Form.Controls)
            {
                if (control is Label)
                {
                    control.Font = LABEL_FONT;
                    control.ForeColor = LABEL_FONT_COLOR;
                }
                else
                {
                    ApplyDesign(control);
                }
                if (control is Panel)
                {
                    control.BackColor = PANEL_COLOR;
                }
                else
                {
                    ApplyDesign(control);


                }
                if (control is TextBox)
                {
                    control.Font = TEXTBOX_FONT;
                    control.ForeColor = TEXTBOX_FONT_COLOR;
                }
                else
                {
                    ApplyDesign(control);
                }
                if (control is Button)
                {
                    control.Font = BUTTON_FONT;
                    control.ForeColor = BUTTON_FONT_COLOR;
                    control.BackColor = BUTTON_COLOR;
                }
                else
                {
                    ApplyDesign(control);
                }
            }
        }
        public static void ReadDesign()
        {
            try          
            {
                string font = SQLClass.mySelect("SELECT value FROM design WHERE type = 'System.Windows.Forms.Label' AND parametr = 'FONT'")[0];
                string[] parts = font.Split(new char[] {  ';' });
                LABEL_FONT = new Font(new FontFamily(parts[0]), (float)Convert.ToDouble(parts[1]));
                string color = SQLClass.mySelect("SELECT value FROM design WHERE type = 'System.Windows.Forms.Label' AND parametr = 'FONT_COLOR'")[0];
                LABEL_FONT_COLOR = Color.FromArgb(Convert.ToInt32(color));
            }
            catch(Exception) { }
            try
            {
                string color = SQLClass.mySelect("SELECT value FROM design WHERE type = 'System.Windows.Forms.Panel' AND parametr = 'COLOR'")[0];
                PANEL_COLOR = Color.FromArgb(Convert.ToInt32(color));
            }
            catch(Exception) { }
            try
            {
                string font = SQLClass.mySelect("SELECT value FROM design WHERE type = 'System.Windows.Forms.TextBox' AND parametr = 'FONT'")[0];
                string[] parts = font.Split(new char[] { ';' });
                TEXTBOX_FONT = new Font(new FontFamily(parts[0]), (float)Convert.ToDouble(parts[1]));
                string color = SQLClass.mySelect("SELECT value FROM design WHERE type = 'System.Windows.Forms.TextBox' AND parametr = 'FONT_COLOR'")[0];
                TEXTBOX_FONT_COLOR = Color.FromArgb(Convert.ToInt32(color));
            }
            catch (Exception) { }
            try
            {
                string font = SQLClass.mySelect("SELECT value FROM design WHERE type = 'System.Windows.Forms.Button' AND parametr = 'FONT'")[0];
                string[] parts = font.Split(new char[] { ';' });
                BUTTON_FONT = new Font(new FontFamily(parts[0]), (float)Convert.ToDouble(parts[1]));
                string color = SQLClass.mySelect("SELECT value FROM design WHERE type = 'System.Windows.Forms.Button' AND parametr = 'FONT_COLOR'")[0];
                BUTTON_FONT_COLOR = Color.FromArgb(Convert.ToInt32(color));
                string colorB = SQLClass.mySelect("SELECT value FROM design WHERE type = 'System.Windows.Forms.Button' AND parametr = 'COLOR'")[0];
                BUTTON_COLOR = Color.FromArgb(Convert.ToInt32(colorB));
            }
            catch (Exception) { }



        }

        private void PanelButton_Click(object sender, EventArgs e)
        {
            if (colorDialogPanel.ShowDialog() == DialogResult.OK)
            {
                PANEL_COLOR = colorDialogPanel.Color;
                DizForm_Load(null, null);
                SQLClass.myUpdate("DELETE FROM design WHERE type = '" + PrimerPanel.GetType() + "' AND parametr = 'COLOR'");
                SQLClass.myUpdate("INSERT INTO design (type, parametr, value) VALUE ('" + PrimerPanel.GetType() + "', 'COLOR', '" + PANEL_COLOR.ToArgb() + "')");
            }
        }

        private void TextBoxButton_Click(object sender, EventArgs e)
        {
            if (TextBoxfontDialog.ShowDialog() == DialogResult.OK)
            {
                TEXTBOX_FONT = TextBoxfontDialog.Font;
                TEXTBOX_FONT_COLOR = TextBoxfontDialog.Color;
                DizForm_Load(null, null);
                SQLClass.myUpdate("DELETE FROM design WHERE type = '" + PrimerTextBox.GetType() + "' AND parametr = 'FONT'");
                SQLClass.myUpdate("DELETE FROM design WHERE type = '" + PrimerTextBox.GetType() + "' AND parametr = 'FONT_COLOR'");
                SQLClass.myUpdate("INSERT INTO design(type, parametr, value) VALUE ('" + PrimerTextBox.GetType() + "', 'FONT', '" + TEXTBOX_FONT.Name + ";"
                       + TEXTBOX_FONT.Size.ToString() + "')");
                SQLClass.myUpdate("INSERT INTO design (type, parametr, value) VALUE ('" + PrimerTextBox.GetType() + "', 'FONT_COLOR', '" + TEXTBOX_FONT_COLOR.ToArgb() + "')");
            }
        
        }

        private void ButtonButton_Click(object sender, EventArgs e)
        {
            if (ButtonfontDialog.ShowDialog() == DialogResult.OK)
            {
                BUTTON_FONT = ButtonfontDialog.Font;
                BUTTON_FONT_COLOR = ButtonfontDialog.Color;
                
                DizForm_Load(null, null);
                SQLClass.myUpdate("DELETE FROM design WHERE type = '" + PrimerButton.GetType() + "' AND parametr = 'FONT'");
                SQLClass.myUpdate("DELETE FROM design WHERE type = '" + PrimerButton.GetType() + "' AND parametr = 'FONT_COLOR'");
                SQLClass.myUpdate("INSERT INTO design(type, parametr, value) VALUE ('" + PrimerButton.GetType() + "', 'FONT', '" + BUTTON_FONT.Name + ";"
                       + BUTTON_FONT.Size.ToString() + "')");
                SQLClass.myUpdate("INSERT INTO design (type, parametr, value) VALUE ('" + PrimerButton.GetType() + "', 'FONT_COLOR', '" + BUTTON_FONT_COLOR.ToArgb() + "')");
               
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (ButtonColorBackDialog.ShowDialog() == DialogResult.OK)
            {
                BUTTON_COLOR = ButtonColorBackDialog.Color;
                SQLClass.myUpdate("DELETE FROM design WHERE type = '" + PrimerButton.GetType() + "' AND parametr = 'COLOR'");
                SQLClass.myUpdate("INSERT INTO design (type, parametr, value) VALUE ('" + PrimerButton.GetType() + "', 'COLOR', '" + BUTTON_COLOR.ToArgb() + "')");
            }
        }
    }
}
