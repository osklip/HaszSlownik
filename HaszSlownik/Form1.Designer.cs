namespace HaszSlownik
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
            labelKey = new Label();
            textBoxKey = new TextBox();
            labelValue = new Label();
            textBoxValue = new TextBox();
            buttonAdd = new Button();
            buttonSearch = new Button();
            buttonRemove = new Button();
            buttonLoadFile = new Button();
            buttonClear = new Button();
            buttonChart = new Button();
            labelOperation = new Label();
            labelStats = new Label();
            labelBuckets = new Label();
            listBoxBuckets = new ListBox();
            SuspendLayout();
            //
            // labelKey
            //
            labelKey.AutoSize = true;
            labelKey.Location = new Point(12, 19);
            labelKey.Name = "labelKey";
            labelKey.Text = "Klucz:";
            //
            // textBoxKey
            //
            textBoxKey.Location = new Point(70, 15);
            textBoxKey.Name = "textBoxKey";
            textBoxKey.Size = new Size(180, 23);
            textBoxKey.TabIndex = 0;
            //
            // labelValue
            //
            labelValue.AutoSize = true;
            labelValue.Location = new Point(270, 19);
            labelValue.Name = "labelValue";
            labelValue.Text = "Wartość:";
            //
            // textBoxValue
            //
            textBoxValue.Location = new Point(335, 15);
            textBoxValue.Name = "textBoxValue";
            textBoxValue.Size = new Size(180, 23);
            textBoxValue.TabIndex = 1;
            //
            // buttonAdd
            //
            buttonAdd.Location = new Point(535, 10);
            buttonAdd.Name = "buttonAdd";
            buttonAdd.Size = new Size(110, 34);
            buttonAdd.TabIndex = 2;
            buttonAdd.Text = "Dodaj";
            buttonAdd.UseVisualStyleBackColor = true;
            buttonAdd.Click += buttonAdd_Click;
            //
            // buttonSearch
            //
            buttonSearch.Location = new Point(655, 10);
            buttonSearch.Name = "buttonSearch";
            buttonSearch.Size = new Size(110, 34);
            buttonSearch.TabIndex = 3;
            buttonSearch.Text = "Szukaj";
            buttonSearch.UseVisualStyleBackColor = true;
            buttonSearch.Click += buttonSearch_Click;
            //
            // buttonRemove
            //
            buttonRemove.Location = new Point(775, 10);
            buttonRemove.Name = "buttonRemove";
            buttonRemove.Size = new Size(110, 34);
            buttonRemove.TabIndex = 4;
            buttonRemove.Text = "Usuń";
            buttonRemove.UseVisualStyleBackColor = true;
            buttonRemove.Click += buttonRemove_Click;
            //
            // buttonLoadFile
            //
            buttonLoadFile.Location = new Point(12, 54);
            buttonLoadFile.Name = "buttonLoadFile";
            buttonLoadFile.Size = new Size(150, 34);
            buttonLoadFile.TabIndex = 5;
            buttonLoadFile.Text = "Wczytaj plik .txt";
            buttonLoadFile.UseVisualStyleBackColor = true;
            buttonLoadFile.Click += buttonLoadFile_Click;
            //
            // buttonClear
            //
            buttonClear.Location = new Point(172, 54);
            buttonClear.Name = "buttonClear";
            buttonClear.Size = new Size(110, 34);
            buttonClear.TabIndex = 6;
            buttonClear.Text = "Wyczyść";
            buttonClear.UseVisualStyleBackColor = true;
            buttonClear.Click += buttonClear_Click;
            //
            // buttonChart
            //
            buttonChart.Location = new Point(292, 54);
            buttonChart.Name = "buttonChart";
            buttonChart.Size = new Size(130, 34);
            buttonChart.TabIndex = 7;
            buttonChart.Text = "Wykres czasu";
            buttonChart.UseVisualStyleBackColor = true;
            buttonChart.Click += buttonChart_Click;
            //
            // labelOperation
            //
            labelOperation.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            labelOperation.BorderStyle = BorderStyle.FixedSingle;
            labelOperation.Location = new Point(12, 98);
            labelOperation.Name = "labelOperation";
            labelOperation.Padding = new Padding(4);
            labelOperation.Size = new Size(873, 62);
            labelOperation.Text = "Ostatnia operacja: brak";
            //
            // labelStats
            //
            labelStats.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            labelStats.Location = new Point(12, 168);
            labelStats.Name = "labelStats";
            labelStats.Size = new Size(873, 20);
            labelStats.Text = "Statystyki:";
            //
            // labelBuckets
            //
            labelBuckets.AutoSize = true;
            labelBuckets.Location = new Point(12, 194);
            labelBuckets.Name = "labelBuckets";
            labelBuckets.Text = "Kubełki tablicy (numer kubełka: łańcuch klucz = wartość):";
            //
            // listBoxBuckets
            //
            listBoxBuckets.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            listBoxBuckets.Font = new Font("Consolas", 10F);
            listBoxBuckets.HorizontalScrollbar = true;
            listBoxBuckets.IntegralHeight = false;
            listBoxBuckets.Location = new Point(12, 214);
            listBoxBuckets.Name = "listBoxBuckets";
            listBoxBuckets.Size = new Size(873, 374);
            listBoxBuckets.TabIndex = 8;
            //
            // Form1
            //
            AcceptButton = buttonAdd;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(900, 600);
            Controls.Add(listBoxBuckets);
            Controls.Add(labelBuckets);
            Controls.Add(labelStats);
            Controls.Add(labelOperation);
            Controls.Add(buttonChart);
            Controls.Add(buttonClear);
            Controls.Add(buttonLoadFile);
            Controls.Add(buttonRemove);
            Controls.Add(buttonSearch);
            Controls.Add(buttonAdd);
            Controls.Add(textBoxValue);
            Controls.Add(labelValue);
            Controls.Add(textBoxKey);
            Controls.Add(labelKey);
            MinimumSize = new Size(916, 500);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Słownik - tablica haszująca z metodą łańcuchową";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelKey;
        private TextBox textBoxKey;
        private Label labelValue;
        private TextBox textBoxValue;
        private Button buttonAdd;
        private Button buttonSearch;
        private Button buttonRemove;
        private Button buttonLoadFile;
        private Button buttonClear;
        private Button buttonChart;
        private Label labelOperation;
        private Label labelStats;
        private Label labelBuckets;
        private ListBox listBoxBuckets;
    }
}
