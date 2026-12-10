namespace HaszSlownik
{
    partial class FormPomiar
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            panelTop = new Panel();
            labelFixedSize = new Label();
            numericUpDownFixedSize = new NumericUpDown();
            labelRepetitions = new Label();
            numericUpDownRepetitions = new NumericUpDown();
            buttonMeasure = new Button();
            labelInfo = new Label();
            tableLayoutPanelMain = new TableLayoutPanel();
            chartTime = new Wykres();
            chartComparisons = new Wykres();
            dataGridViewResults = new DataGridView();
            columnN = new DataGridViewTextBoxColumn();
            columnSizeAuto = new DataGridViewTextBoxColumn();
            columnAlphaAuto = new DataGridViewTextBoxColumn();
            columnTimeAuto = new DataGridViewTextBoxColumn();
            columnComparisonsAuto = new DataGridViewTextBoxColumn();
            columnAlphaFixed = new DataGridViewTextBoxColumn();
            columnTimeFixed = new DataGridViewTextBoxColumn();
            columnComparisonsFixed = new DataGridViewTextBoxColumn();
            panelTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDownFixedSize).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownRepetitions).BeginInit();
            tableLayoutPanelMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewResults).BeginInit();
            SuspendLayout();
            //
            // panelTop
            //
            panelTop.Controls.Add(labelFixedSize);
            panelTop.Controls.Add(numericUpDownFixedSize);
            panelTop.Controls.Add(labelRepetitions);
            panelTop.Controls.Add(numericUpDownRepetitions);
            panelTop.Controls.Add(buttonMeasure);
            panelTop.Controls.Add(labelInfo);
            panelTop.Dock = DockStyle.Top;
            panelTop.Name = "panelTop";
            panelTop.Size = new Size(1100, 56);
            //
            // labelFixedSize
            //
            labelFixedSize.AutoSize = true;
            labelFixedSize.Location = new Point(12, 20);
            labelFixedSize.Name = "labelFixedSize";
            labelFixedSize.Text = "Stały rozmiar m:";
            //
            // numericUpDownFixedSize
            //
            numericUpDownFixedSize.Location = new Point(115, 17);
            numericUpDownFixedSize.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            numericUpDownFixedSize.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numericUpDownFixedSize.Name = "numericUpDownFixedSize";
            numericUpDownFixedSize.Size = new Size(80, 23);
            numericUpDownFixedSize.TabIndex = 0;
            numericUpDownFixedSize.Value = new decimal(new int[] { 101, 0, 0, 0 });
            //
            // labelRepetitions
            //
            labelRepetitions.AutoSize = true;
            labelRepetitions.Location = new Point(215, 20);
            labelRepetitions.Name = "labelRepetitions";
            labelRepetitions.Text = "Powtórzeń:";
            //
            // numericUpDownRepetitions
            //
            numericUpDownRepetitions.Location = new Point(290, 17);
            numericUpDownRepetitions.Maximum = new decimal(new int[] { 100, 0, 0, 0 });
            numericUpDownRepetitions.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numericUpDownRepetitions.Name = "numericUpDownRepetitions";
            numericUpDownRepetitions.Size = new Size(60, 23);
            numericUpDownRepetitions.TabIndex = 1;
            numericUpDownRepetitions.Value = new decimal(new int[] { 20, 0, 0, 0 });
            //
            // buttonMeasure
            //
            buttonMeasure.Location = new Point(370, 9);
            buttonMeasure.Name = "buttonMeasure";
            buttonMeasure.Size = new Size(140, 38);
            buttonMeasure.TabIndex = 2;
            buttonMeasure.Text = "Wykonaj pomiar";
            buttonMeasure.UseVisualStyleBackColor = true;
            buttonMeasure.Click += buttonMeasure_Click;
            //
            // labelInfo
            //
            labelInfo.AutoSize = true;
            labelInfo.Location = new Point(530, 20);
            labelInfo.Name = "labelInfo";
            labelInfo.Text = "Kliknij \"Wykonaj pomiar\".";
            //
            // tableLayoutPanelMain
            //
            tableLayoutPanelMain.ColumnCount = 2;
            tableLayoutPanelMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanelMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanelMain.Controls.Add(chartTime, 0, 0);
            tableLayoutPanelMain.Controls.Add(chartComparisons, 1, 0);
            tableLayoutPanelMain.Controls.Add(dataGridViewResults, 0, 1);
            tableLayoutPanelMain.SetColumnSpan(dataGridViewResults, 2);
            tableLayoutPanelMain.Dock = DockStyle.Fill;
            tableLayoutPanelMain.Name = "tableLayoutPanelMain";
            tableLayoutPanelMain.RowCount = 2;
            tableLayoutPanelMain.RowStyles.Add(new RowStyle(SizeType.Percent, 60F));
            tableLayoutPanelMain.RowStyles.Add(new RowStyle(SizeType.Percent, 40F));
            //
            // chartTime
            //
            chartTime.Dock = DockStyle.Fill;
            chartTime.Name = "chartTime";
            chartTime.Tytul = "Średni czas wyszukiwania jednego klucza";
            chartTime.OpisOsiX = "Liczba elementów n";
            chartTime.OpisOsiY = "Czas [µs]";
            //
            // chartComparisons
            //
            chartComparisons.Dock = DockStyle.Fill;
            chartComparisons.Name = "chartComparisons";
            chartComparisons.Tytul = "Średnia liczba porównań kluczy przy wyszukiwaniu";
            chartComparisons.OpisOsiX = "Liczba elementów n";
            chartComparisons.OpisOsiY = "Liczba porównań";
            //
            // dataGridViewResults
            //
            dataGridViewResults.AllowUserToAddRows = false;
            dataGridViewResults.AllowUserToDeleteRows = false;
            dataGridViewResults.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewResults.BackgroundColor = Color.White;
            dataGridViewResults.Columns.AddRange(new DataGridViewColumn[] { columnN, columnSizeAuto, columnAlphaAuto, columnTimeAuto, columnComparisonsAuto, columnAlphaFixed, columnTimeFixed, columnComparisonsFixed });
            dataGridViewResults.Dock = DockStyle.Fill;
            dataGridViewResults.Name = "dataGridViewResults";
            dataGridViewResults.ReadOnly = true;
            dataGridViewResults.RowHeadersVisible = false;
            //
            // kolumny tabeli
            //
            columnN.HeaderText = "n";
            columnN.Name = "columnN";
            columnSizeAuto.HeaderText = "m (z powiększaniem)";
            columnSizeAuto.Name = "columnSizeAuto";
            columnAlphaAuto.HeaderText = "α (z powiększaniem)";
            columnAlphaAuto.Name = "columnAlphaAuto";
            columnTimeAuto.HeaderText = "Czas [µs] (z powiększaniem)";
            columnTimeAuto.Name = "columnTimeAuto";
            columnComparisonsAuto.HeaderText = "Porównania (z powiększaniem)";
            columnComparisonsAuto.Name = "columnComparisonsAuto";
            columnAlphaFixed.HeaderText = "α (stałe m)";
            columnAlphaFixed.Name = "columnAlphaFixed";
            columnTimeFixed.HeaderText = "Czas [µs] (stałe m)";
            columnTimeFixed.Name = "columnTimeFixed";
            columnComparisonsFixed.HeaderText = "Porównania (stałe m)";
            columnComparisonsFixed.Name = "columnComparisonsFixed";
            //
            // FormPomiar
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1100, 700);
            Controls.Add(tableLayoutPanelMain);
            Controls.Add(panelTop);
            MinimumSize = new Size(900, 550);
            Name = "FormPomiar";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Tablica haszująca - czas wyszukiwania w zależności od liczby elementów";
            panelTop.ResumeLayout(false);
            panelTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDownFixedSize).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownRepetitions).EndInit();
            tableLayoutPanelMain.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewResults).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelTop;
        private Label labelFixedSize;
        private NumericUpDown numericUpDownFixedSize;
        private Label labelRepetitions;
        private NumericUpDown numericUpDownRepetitions;
        private Button buttonMeasure;
        private Label labelInfo;
        private TableLayoutPanel tableLayoutPanelMain;
        private Wykres chartTime;
        private Wykres chartComparisons;
        private DataGridView dataGridViewResults;
        private DataGridViewTextBoxColumn columnN;
        private DataGridViewTextBoxColumn columnSizeAuto;
        private DataGridViewTextBoxColumn columnAlphaAuto;
        private DataGridViewTextBoxColumn columnTimeAuto;
        private DataGridViewTextBoxColumn columnComparisonsAuto;
        private DataGridViewTextBoxColumn columnAlphaFixed;
        private DataGridViewTextBoxColumn columnTimeFixed;
        private DataGridViewTextBoxColumn columnComparisonsFixed;
    }
}
