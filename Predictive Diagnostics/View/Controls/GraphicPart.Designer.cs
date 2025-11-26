namespace Predictive_Diagnostics.View.Controls
{
    partial class GraphicPart
    {
        /// <summary> 
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором компонентов

        /// <summary> 
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            comboBoxTimeRange = new ComboBox();
            label2 = new Label();
            buttonPauseCharts = new Button();
            buttonClearCharts = new Button();
            buttonRefreshCharts = new Button();
            label1 = new Label();
            tabControlCharts = new TabControl();
            tabPagePressure = new TabPage();
            tabPageTemperature = new TabPage();
            panel1.SuspendLayout();
            tabControlCharts.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(comboBoxTimeRange);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(buttonPauseCharts);
            panel1.Controls.Add(buttonClearCharts);
            panel1.Controls.Add(buttonRefreshCharts);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(tabControlCharts);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(691, 536);
            panel1.TabIndex = 0;
            // 
            // comboBoxTimeRange
            // 
            comboBoxTimeRange.FormattingEnabled = true;
            comboBoxTimeRange.Location = new Point(511, 481);
            comboBoxTimeRange.Name = "comboBoxTimeRange";
            comboBoxTimeRange.Size = new Size(142, 33);
            comboBoxTimeRange.TabIndex = 6;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(425, 481);
            label2.Name = "label2";
            label2.Size = new Size(80, 25);
            label2.TabIndex = 5;
            label2.Text = "Период:";
            // 
            // buttonPauseCharts
            // 
            buttonPauseCharts.Location = new Point(290, 476);
            buttonPauseCharts.Name = "buttonPauseCharts";
            buttonPauseCharts.Size = new Size(129, 34);
            buttonPauseCharts.TabIndex = 4;
            buttonPauseCharts.Text = "⏸️ Пауза";
            buttonPauseCharts.UseVisualStyleBackColor = true;
            // 
            // buttonClearCharts
            // 
            buttonClearCharts.Location = new Point(158, 476);
            buttonClearCharts.Name = "buttonClearCharts";
            buttonClearCharts.Size = new Size(126, 34);
            buttonClearCharts.TabIndex = 3;
            buttonClearCharts.Text = "🗑️ Очистить";
            buttonClearCharts.UseVisualStyleBackColor = true;
            // 
            // buttonRefreshCharts
            // 
            buttonRefreshCharts.Location = new Point(19, 476);
            buttonRefreshCharts.Name = "buttonRefreshCharts";
            buttonRefreshCharts.Size = new Size(133, 34);
            buttonRefreshCharts.TabIndex = 2;
            buttonRefreshCharts.Text = "🔄 Обновить";
            buttonRefreshCharts.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(17, 18);
            label1.Name = "label1";
            label1.Size = new Size(251, 25);
            label1.TabIndex = 1;
            label1.Text = " 📉 ГРАФИКИ ПАРАМЕТРОВ ";
            // 
            // tabControlCharts
            // 
            tabControlCharts.Controls.Add(tabPagePressure);
            tabControlCharts.Controls.Add(tabPageTemperature);
            tabControlCharts.Location = new Point(13, 55);
            tabControlCharts.Name = "tabControlCharts";
            tabControlCharts.SelectedIndex = 0;
            tabControlCharts.Size = new Size(606, 402);
            tabControlCharts.TabIndex = 0;
            // 
            // tabPagePressure
            // 
            tabPagePressure.Location = new Point(4, 34);
            tabPagePressure.Name = "tabPagePressure";
            tabPagePressure.Padding = new Padding(3);
            tabPagePressure.Size = new Size(598, 364);
            tabPagePressure.TabIndex = 0;
            tabPagePressure.Text = "💨 Давлени";
            tabPagePressure.UseVisualStyleBackColor = true;
            // 
            // tabPageTemperature
            // 
            tabPageTemperature.Location = new Point(4, 34);
            tabPageTemperature.Name = "tabPageTemperature";
            tabPageTemperature.Padding = new Padding(3);
            tabPageTemperature.Size = new Size(598, 364);
            tabPageTemperature.TabIndex = 1;
            tabPageTemperature.Text = "🌡️ Температура";
            tabPageTemperature.UseVisualStyleBackColor = true;
            // 
            // GraphicPart
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel1);
            Name = "GraphicPart";
            Size = new Size(691, 536);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            tabControlCharts.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private TabControl tabControlCharts;
        private TabPage tabPagePressure;
        private TabPage tabPageTemperature;
        private Label label2;
        private Button buttonPauseCharts;
        private Button buttonClearCharts;
        private Button buttonRefreshCharts;
        private ComboBox comboBoxTimeRange;
    }
}
