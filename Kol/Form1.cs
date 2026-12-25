namespace Kol
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        string[] names = new string[100];
        int[] grades = new int[100];
        int count = 0;

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            string name = textBoxFam.Text.Trim();

            if (name.Length < 2 || name.Length > 40)
            {
                MessageBox.Show("‘амили€ должна быть от 2 до 40 символов.");
                return;
            }

            int grade;

            if (!int.TryParse(textDigits.Text.Trim(), out grade) || grade < 2 || grade > 5)
            {
                MessageBox.Show("ќценка Ч целое число от 2 до 5.");
                return;
            }

            names[count] = name;
            grades[count] = grade;
            count = count + 1;

            textBoxFam.Text = "";
            textDigits.Text = "";

            UpdateList();
        }

        void UpdateList()
        {
            listBoxlstStudents.Items.Clear();

            for (int i = 0; i < count; i++)
            {
                bool show = false;

                if (radioButtonAll.Checked) show = true;
                else if (radioButtonExcellent.Checked && grades[i] == 5) show = true;
                else if (radioButtonGood.Checked && grades[i] == 4) show = true;
                else if (radioButtonFail.Checked && grades[i] <= 3) show = true;

                if (show)
                {
                    listBoxlstStudents.Items.Add(names[i] + " Ч " + grades[i]);
                }
            }

            if (count == 0)
            {
                labelStats.Text = "—тудентов: 0   —редний балл: Ч";
            }
            else
            {
                int sum = 0;
                for (int i = 0; i < count; i++)
                {
                    sum = sum + grades[i];
                }
                double avg = (double)sum / count;
                labelStats.Text = "—тудентов: " + count + "   —редний балл: " + avg.ToString("F2");
            }
        }
        private void RadioChanged(object sender, EventArgs e)
        {
            if (radioButtonAll.Checked || radioButtonExcellent.Checked || radioButtonGood.Checked || radioButtonFail.Checked)
            {
                UpdateList();
            }
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            if (listBoxlstStudents.SelectedIndex == -1)
            {
                MessageBox.Show("—начала выберите студента.");
                return;
            }

            string selected = listBoxlstStudents.SelectedItem.ToString();

            DialogResult answer = MessageBox.Show(
                "”далить запись Ђ" + selected + "ї?",
                "ѕодтверждение",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (answer != DialogResult.Yes)
                return;

            for (int i = 0; i < count; i++)
            {
                string line = names[i] + " Ч " + grades[i];
                if (line == selected)
                {
                    for (int j = i; j < count - 1; j++)
                    {
                        names[j] = names[j + 1];
                        grades[j] = grades[j + 1];
                    }
                    count = count - 1;
                    break;
                }
            }

            UpdateList();
        }
    }
}
