using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ladWork4_variant5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            listBoxUnion.Items.AddRange(new string[]
            {
    "и", "или", "а также", "но", "либо"
            });
            listBoxUnion.SelectedIndex = 0;

            comboBoxNoun1.Items.AddRange(new string[]
            {
    "Студент", "Школьник", "Аспирант", "Ученик", "Слушатель"
            });
            comboBoxNoun1.SelectedIndex = 0;
        }

        private void buttonBuild_Click(object sender, EventArgs e)
        {
            if (comboBoxNoun1.SelectedIndex == -1)
            {
                MessageBox.Show("Выберите существительное в ComboBox!");
                return;
            }

            if (listBoxUnion.SelectedIndex == -1)
            {
                MessageBox.Show("Выберите союз в ListBox!");
                return;
            }

            string noun2 = null;
            for (int i = 0; i < groupBoxNoun2.Controls.Count; i++)
            {
                if (groupBoxNoun2.Controls[i].GetType() == typeof(RadioButton))
                {
                    RadioButton rb = (RadioButton)groupBoxNoun2.Controls[i];
                    if (rb.Checked)
                    {
                        noun2 = rb.Text;
                        break;
                    }
                }
            }

            if (noun2 == null)
            {
                MessageBox.Show("Выберите существительное в GroupBox!");
                return;
            }

            labelResult.Text = comboBoxNoun1.Text + " " + listBoxUnion.Text
                             + " преподаватель изучают " + noun2 + ".";
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
}
