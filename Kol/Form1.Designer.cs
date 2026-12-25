namespace Kol
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            textBoxFam = new TextBox();
            textDigits = new TextBox();
            buttonAdd = new Button();
            labelFam = new Label();
            labelDigits = new Label();
            buttonSort = new Button();
            buttonDelete = new Button();
            listBoxlstStudents = new ListBox();
            radioButtonAll = new RadioButton();
            radioButtonExcellent = new RadioButton();
            radioButtonGood = new RadioButton();
            radioButtonFail = new RadioButton();
            menuStrip1 = new MenuStrip();
            ведомостьToolStripMenuItem = new ToolStripMenuItem();
            справкаToolStripMenuItem = new ToolStripMenuItem();
            labelStats = new Label();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // textBoxFam
            // 
            textBoxFam.Location = new Point(12, 56);
            textBoxFam.Name = "textBoxFam";
            textBoxFam.PlaceholderText = "Например: Иванов";
            textBoxFam.Size = new Size(148, 27);
            textBoxFam.TabIndex = 0;
            // 
            // textDigits
            // 
            textDigits.Location = new Point(222, 56);
            textDigits.Name = "textDigits";
            textDigits.PlaceholderText = "2-5";
            textDigits.Size = new Size(125, 27);
            textDigits.TabIndex = 1;
            // 
            // buttonAdd
            // 
            buttonAdd.Location = new Point(380, 54);
            buttonAdd.Name = "buttonAdd";
            buttonAdd.Size = new Size(94, 29);
            buttonAdd.TabIndex = 2;
            buttonAdd.Text = "Добавить";
            buttonAdd.UseVisualStyleBackColor = true;
            buttonAdd.Click += buttonAdd_Click;
            // 
            // labelFam
            // 
            labelFam.AutoSize = true;
            labelFam.Location = new Point(12, 28);
            labelFam.Name = "labelFam";
            labelFam.Size = new Size(136, 20);
            labelFam.TabIndex = 3;
            labelFam.Text = "Фамилия студента";
            // 
            // labelDigits
            // 
            labelDigits.AutoSize = true;
            labelDigits.Location = new Point(222, 28);
            labelDigits.Name = "labelDigits";
            labelDigits.Size = new Size(64, 20);
            labelDigits.TabIndex = 4;
            labelDigits.Text = "Оценка:";
            // 
            // buttonSort
            // 
            buttonSort.Location = new Point(570, 93);
            buttonSort.Name = "buttonSort";
            buttonSort.Size = new Size(148, 29);
            buttonSort.TabIndex = 5;
            buttonSort.Text = "Сортировать по";
            buttonSort.UseVisualStyleBackColor = true;
            // 
            // buttonDelete
            // 
            buttonDelete.Location = new Point(589, 229);
            buttonDelete.Name = "buttonDelete";
            buttonDelete.Size = new Size(148, 29);
            buttonDelete.TabIndex = 6;
            buttonDelete.Text = "Удалить";
            buttonDelete.UseVisualStyleBackColor = true;
            buttonDelete.Click += buttonDelete_Click;
            // 
            // listBoxlstStudents
            // 
            listBoxlstStudents.FormattingEnabled = true;
            listBoxlstStudents.Location = new Point(12, 120);
            listBoxlstStudents.Name = "listBoxlstStudents";
            listBoxlstStudents.Size = new Size(534, 324);
            listBoxlstStudents.TabIndex = 7;
            // 
            // radioButtonAll
            // 
            radioButtonAll.AutoSize = true;
            radioButtonAll.Checked = true;
            radioButtonAll.Location = new Point(22, 89);
            radioButtonAll.Name = "radioButtonAll";
            radioButtonAll.Size = new Size(54, 24);
            radioButtonAll.TabIndex = 8;
            radioButtonAll.TabStop = true;
            radioButtonAll.Text = "Все";
            radioButtonAll.UseVisualStyleBackColor = true;
            radioButtonAll.CheckedChanged += RadioChanged;
            // 
            // radioButtonExcellent
            // 
            radioButtonExcellent.AutoSize = true;
            radioButtonExcellent.Location = new Point(95, 89);
            radioButtonExcellent.Name = "radioButtonExcellent";
            radioButtonExcellent.Size = new Size(128, 24);
            radioButtonExcellent.TabIndex = 9;
            radioButtonExcellent.TabStop = true;
            radioButtonExcellent.Text = "Отличники (5)";
            radioButtonExcellent.UseVisualStyleBackColor = true;
            radioButtonExcellent.CheckedChanged += RadioChanged;
            // 
            // radioButtonGood
            // 
            radioButtonGood.AutoSize = true;
            radioButtonGood.Location = new Point(230, 89);
            radioButtonGood.Name = "radioButtonGood";
            radioButtonGood.Size = new Size(133, 24);
            radioButtonGood.TabIndex = 10;
            radioButtonGood.TabStop = true;
            radioButtonGood.Text = "Хорошисты (4)";
            radioButtonGood.UseVisualStyleBackColor = true;
            radioButtonGood.CheckedChanged += RadioChanged;
            // 
            // radioButtonFail
            // 
            radioButtonFail.AutoSize = true;
            radioButtonFail.Location = new Point(369, 89);
            radioButtonFail.Name = "radioButtonFail";
            radioButtonFail.Size = new Size(175, 24);
            radioButtonFail.TabIndex = 11;
            radioButtonFail.TabStop = true;
            radioButtonFail.Text = "Неуспевающие (2–3)\r\n";
            radioButtonFail.UseVisualStyleBackColor = true;
            radioButtonFail.CheckedChanged += RadioChanged;
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { ведомостьToolStripMenuItem, справкаToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 28);
            menuStrip1.TabIndex = 12;
            menuStrip1.Text = "menuStrip1";
            // 
            // ведомостьToolStripMenuItem
            // 
            ведомостьToolStripMenuItem.Name = "ведомостьToolStripMenuItem";
            ведомостьToolStripMenuItem.Size = new Size(98, 24);
            ведомостьToolStripMenuItem.Text = "Ведомость";
            // 
            // справкаToolStripMenuItem
            // 
            справкаToolStripMenuItem.Name = "справкаToolStripMenuItem";
            справкаToolStripMenuItem.Size = new Size(81, 24);
            справкаToolStripMenuItem.Text = "Справка";
            // 
            // labelStats
            // 
            labelStats.AutoSize = true;
            labelStats.Location = new Point(22, 460);
            labelStats.Name = "labelStats";
            labelStats.Size = new Size(203, 20);
            labelStats.TabIndex = 13;
            labelStats.Text = "Студентов: 0 Средний балл: ";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 489);
            Controls.Add(labelStats);
            Controls.Add(radioButtonFail);
            Controls.Add(radioButtonGood);
            Controls.Add(radioButtonExcellent);
            Controls.Add(radioButtonAll);
            Controls.Add(listBoxlstStudents);
            Controls.Add(buttonDelete);
            Controls.Add(buttonSort);
            Controls.Add(labelDigits);
            Controls.Add(labelFam);
            Controls.Add(buttonAdd);
            Controls.Add(textDigits);
            Controls.Add(textBoxFam);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            Text = "Ведомость оценок";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBoxFam;
        private TextBox textDigits;
        private Button buttonAdd;
        private Label labelFam;
        private Label labelDigits;
        private Button buttonSort;
        private Button buttonDelete;
        private ListBox listBoxlstStudents;
        private RadioButton radioButtonAll;
        private RadioButton radioButtonExcellent;
        private RadioButton radioButtonGood;
        private RadioButton radioButtonFail;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem ведомостьToolStripMenuItem;
        private ToolStripMenuItem справкаToolStripMenuItem;
        private Label labelStats;
    }
}
