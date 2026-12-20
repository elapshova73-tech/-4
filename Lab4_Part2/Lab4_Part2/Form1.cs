using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab4_Part2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // ListBox — союзы
            listBoxUnion.Items.AddRange(new string[]
            {
    "и", "или", "а также", "но", "либо"
            });
            listBoxUnion.SelectedIndex = 0;

            // ComboBox — существительное (подлежащее)
            comboBoxNoun1.BeginUpdate();
            comboBoxNoun1.Items.Add("Студент");
            comboBoxNoun1.Items.Add("Школьник");
            comboBoxNoun1.Items.Add("Аспирант");
            comboBoxNoun1.Items.Add("Ученик");
            comboBoxNoun1.Items.Add("Слушатель");
            comboBoxNoun1.EndUpdate();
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
                MessageBox.Show("Выберите существительное (объект) в GroupBox!");
                return;
            }

            string noun1 = comboBoxNoun1.Text;
            string union = listBoxUnion.Text;
            string verb = "изучает";

            string result = $"{noun1} {verb} {noun2} {union} галактику";

            if (checkBoxExclamation.Checked)
                result += "!";
            else
                result += ".";

            labelResult.Text = result;
        }

        private void buttonAddList_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(textBoxListInput.Text))
            {
                listBoxUnion.Items.Add(textBoxListInput.Text);
                textBoxListInput.Clear();
            }
        }

        private void buttonChangeList_Click(object sender, EventArgs e)
        {
            if (listBoxUnion.SelectedIndex != -1 &&
    !string.IsNullOrWhiteSpace(textBoxListInput.Text))
            {
                listBoxUnion.Items[listBoxUnion.SelectedIndex] = textBoxListInput.Text;
                textBoxListInput.Clear();
            }

        }

        private void buttonRemoveList_Click(object sender, EventArgs e)
        {
            if (listBoxUnion.SelectedIndex != -1)
            {
                listBoxUnion.Items.RemoveAt(listBoxUnion.SelectedIndex);
            }
        }
    }
}
