using System;
using System.Windows.Forms;

namespace Lab4_Part4
{
    public partial class Form1 : Form
    {
        
        private int savedIndex = -1;

        public Form1()
        {
            InitializeComponent();
        }

      
        private void Form1_Load(object sender, EventArgs e)
        {
            // ---------- ListBox — союзы (Часть I) ----------
            listBoxUnion.Items.Clear();
            listBoxUnion.Items.AddRange(new string[]
            {
                "и", "или", "а также", "но", "либо"
            });
            listBoxUnion.SelectedIndex = 0;

            // ---------- ComboBox — существительное (Часть I, Вариант А) ----------
            comboBoxNoun1.Items.Clear();
            comboBoxNoun1.BeginUpdate();
            comboBoxNoun1.Items.Add("Студент");
            comboBoxNoun1.Items.Add("Школьник");
            comboBoxNoun1.Items.Add("Аспирант");
            comboBoxNoun1.Items.Add("Ученик");
            comboBoxNoun1.Items.Add("Слушатель");
            comboBoxNoun1.EndUpdate();
            comboBoxNoun1.SelectedIndex = 0;
            savedIndex = 0;

            // ---------- Часть III.3 — автозавершение ComboBox ----------
            comboBoxNoun1.DropDownStyle = ComboBoxStyle.DropDown;
            comboBoxNoun1.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            comboBoxNoun1.AutoCompleteSource = AutoCompleteSource.ListItems;

            // ---------- Часть IV.2 — DropDown и запоминание индекса ----------
            comboBoxNoun1.DropDown += new EventHandler(comboBoxNoun1_DropDown);
            comboBoxNoun1.SelectedIndexChanged += new EventHandler(comboBoxNoun1_SelectedIndexChanged);

            buttonBuild.Click += new EventHandler(buttonBuild_Click);
            buttonAddList.Click += new EventHandler(buttonAddList_Click);
            buttonChangeList.Click += new EventHandler(buttonChangeList_Click);
            buttonRemoveList.Click += new EventHandler(buttonRemoveList_Click);
            buttonAddRB.Click += new EventHandler(buttonAddRB_Click);

            labelDropInfo.Text = "Элементов: " + comboBoxNoun1.Items.Count;
        }

      
        private void buttonBuild_Click(object sender, EventArgs e)
        {
            if (comboBoxNoun1.SelectedIndex == -1 &&
                string.IsNullOrWhiteSpace(comboBoxNoun1.Text))
            {
                MessageBox.Show("Выберите существительное в ComboBox!");
                return;
            }
            if (listBoxUnion.SelectedIndex == -1)
            {
                MessageBox.Show("Выберите союз в ListBox!");
                return;
            }

            // цикл foreach 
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

            // CheckBox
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

        
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == (Keys.Control | Keys.S))
            {
                // 1. УДАЛИТЬ: поле пустое, индекс сохранён
                if (string.IsNullOrWhiteSpace(comboBoxNoun1.Text) && savedIndex != -1)
                {
                    if (savedIndex < comboBoxNoun1.Items.Count)
                        comboBoxNoun1.Items.RemoveAt(savedIndex);
                    savedIndex = -1;
                    labelDropInfo.Text = "Удалено. Элементов: " + comboBoxNoun1.Items.Count;
                    return true;
                }

                // 2. ИЗМЕНИТЬ: индекс сохранён, текст есть
                if (savedIndex != -1 && savedIndex < comboBoxNoun1.Items.Count &&
                    !string.IsNullOrWhiteSpace(comboBoxNoun1.Text))
                {
                    comboBoxNoun1.Items[savedIndex] = comboBoxNoun1.Text;
                    labelDropInfo.Text = "Изменено. Элементов: " + comboBoxNoun1.Items.Count;
                    return true;
                }

                // 3. ДОБАВИТЬ: текст есть, индекс не сохранён
                if (!string.IsNullOrWhiteSpace(comboBoxNoun1.Text) && savedIndex == -1)
                {
                    comboBoxNoun1.Items.Add(comboBoxNoun1.Text);
                    comboBoxNoun1.SelectedIndex = comboBoxNoun1.Items.Count - 1;
                    savedIndex = comboBoxNoun1.SelectedIndex;
                    labelDropInfo.Text = "Добавлено. Элементов: " + comboBoxNoun1.Items.Count;
                    return true;
                }

                return true;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

    
        private void comboBoxNoun1_DropDown(object sender, EventArgs e)
        {
            labelDropInfo.Text = "Список раскрыт. Элементов: " + comboBoxNoun1.Items.Count;
        }

       
        private void comboBoxNoun1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBoxNoun1.SelectedIndex != -1)
                savedIndex = comboBoxNoun1.SelectedIndex;
        }
    }
}