using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lab4_Part3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // =========================================
        // ЗАГРУЗКА ФОРМЫ
        // =========================================
        private void Form1_Load(object sender, EventArgs e)
        {
           
            listBoxUnion.Items.Clear();
            listBoxUnion.Items.AddRange(new string[]
            {
                "и", "или", "а также", "но", "либо"
            });
            listBoxUnion.SelectedIndex = 0;

            
            comboBoxNoun1.Items.Clear();
            comboBoxNoun1.BeginUpdate();
            comboBoxNoun1.Items.Add("Студент");
            comboBoxNoun1.Items.Add("Школьник");
            comboBoxNoun1.Items.Add("Аспирант");
            comboBoxNoun1.Items.Add("Ученик");
            comboBoxNoun1.Items.Add("Слушатель");
            comboBoxNoun1.EndUpdate();
            comboBoxNoun1.SelectedIndex = 0;

            
            comboBoxNoun1.DropDownStyle = ComboBoxStyle.DropDown;
            comboBoxNoun1.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            comboBoxNoun1.AutoCompleteSource = AutoCompleteSource.ListItems;

            
            buttonBuild.Click += new EventHandler(buttonBuild_Click);
            buttonAddList.Click += new EventHandler(buttonAddList_Click);
            buttonChangeList.Click += new EventHandler(buttonChangeList_Click);
            buttonRemoveList.Click += new EventHandler(buttonRemoveList_Click);
            buttonAddRB.Click += new EventHandler(buttonAddRB_Click);
        }

        // =========================================
        // ПОСТРОИТЬ ПРЕДЛОЖЕНИЕ
        // =========================================
        private void buttonBuild_Click(object sender, EventArgs e)
        {
            if (comboBoxNoun1.SelectedIndex == -1 && string.IsNullOrWhiteSpace(comboBoxNoun1.Text))
            {
                MessageBox.Show("Выберите существительное в ComboBox!");
                return;
            }
            if (listBoxUnion.SelectedIndex == -1)
            {
                MessageBox.Show("Выберите союз в ListBox!");
                return;
            }

            // Обход RadioButton циклом foreach (Часть III.1)
            string noun2 = null;
            foreach (Control ctrl in groupBoxNoun2.Controls)
            {
                if (ctrl is RadioButton)
                {
                    RadioButton rb = (RadioButton)ctrl;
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

      
        // Вариант I: в конец группы
        // =========================================
        private void buttonAddRB_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxNewRB.Text))
            {
                MessageBox.Show("Введите слово для нового RadioButton!");
                return;
            }

            RadioButton rb = new RadioButton();
            rb.Text = textBoxNewRB.Text;

            int y = 25;
            foreach (Control ctrl in groupBoxNoun2.Controls)
            {
                if (ctrl is RadioButton)
                    y = Math.Max(y, ctrl.Bottom + 5);
            }

            rb.SetBounds(15, y, 220, 20);
            groupBoxNoun2.Controls.Add(rb);
            groupBoxNoun2.Height = Math.Max(groupBoxNoun2.Height, y + 35);

            textBoxNewRB.Clear();
        }
    }
}
