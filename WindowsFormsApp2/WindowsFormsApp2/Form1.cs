using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void buttonStart_Click(object sender, EventArgs e)
        {
            string res = "";
            res+= listBox1.SelectedItem.ToString() + " " + comboBox1.SelectedItem.ToString() + " ";
           
            int i = 0;
            /*while (i < groupBox1.Controls.Count)
            {
                RadioButton rb= groupBox1.Controls[i] as RadioButton;
                if (rb.Checked)
                {
                   res+= rb.Text;

                }
                i++; 
            }*/
            foreach(var item in groupBox1.Controls)
            {
                RadioButton rb = item as RadioButton;
                if (rb.Checked)
                {
                    res += rb.Text;

                }
                i++;
            }
            label1.Text = res;

        }

        private void buttonLb_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex == -1)
            {
                listBox1.Items.Add(textBoxLb.Text);

            }
            else
            {
                listBox1.Items[listBox1.SelectedIndex]= textBoxLb.Text;
                
            }

        }

        private void buttonDelet_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedIndex != -1)
            {
                listBox1.Items.RemoveAt(listBox1.SelectedIndex);
            }
        }

        private void textBox1_TextChange(object sender, EventArgs e)
        {
          

        }

        private void buttonRadb_Click(object sender, EventArgs e)
        {
            RadioButton rb = new RadioButton();
            rb.Text = textBox1.Text;

            int shift = rb.Height + 5; 

            foreach (Control c in groupBox1.Controls)
            {
                if (c is RadioButton)
                {
                    c.Top += shift;
                }
            }

            rb.Location = new Point(4, 20);
            groupBox1.Controls.Add(rb);
        }
        private void comboBox1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control)
            {
                // Удаление
                if (comboBox1.SelectedIndex != -1 && textBoxCb.Text == "")
                {
                        comboBox1.Items.RemoveAt(comboBox1.SelectedIndex);
                }
                // Изменение
                else if (comboBox1.SelectedIndex != -1)
                {
                    comboBox1.Items[
                        comboBox1.SelectedIndex] =
                        textBoxCb.Text;
                }
                // Добавление
                else if (textBoxCb.Text != "")
                {
                    comboBox1.Items.Add(
                        textBoxCb.Text);
                }

                comboBox1.Text = "";
                e.SuppressKeyPress = true; // чтобы F4 не закрывал форму
            }
        }
    }
}
