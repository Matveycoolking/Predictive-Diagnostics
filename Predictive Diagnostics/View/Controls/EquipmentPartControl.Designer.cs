namespace Predictive_Diagnostics.View.Controls
{
    partial class EquipmentPartControl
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
            listViewEquipment = new ListView();
            textBoxEquipmentSearch = new TextBox();
            comboBoxEquipmentFilter = new ComboBox();
            labelEquipmentSellection = new Label();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(listViewEquipment);
            panel1.Location = new Point(17, 82);
            panel1.Name = "panel1";
            panel1.Size = new Size(392, 375);
            panel1.TabIndex = 3;
            // 
            // listViewEquipment
            // 
            listViewEquipment.Dock = DockStyle.Fill;
            listViewEquipment.Location = new Point(0, 0);
            listViewEquipment.Name = "listViewEquipment";
            listViewEquipment.Size = new Size(392, 375);
            listViewEquipment.TabIndex = 3;
            listViewEquipment.UseCompatibleStateImageBehavior = false;
            // 
            // textBoxEquipmentSearch
            // 
            textBoxEquipmentSearch.Location = new Point(196, 43);
            textBoxEquipmentSearch.Name = "textBoxEquipmentSearch";
            textBoxEquipmentSearch.Size = new Size(213, 31);
            textBoxEquipmentSearch.TabIndex = 2;
            // 
            // comboBoxEquipmentFilter
            // 
            comboBoxEquipmentFilter.FormattingEnabled = true;
            comboBoxEquipmentFilter.Location = new Point(17, 43);
            comboBoxEquipmentFilter.Name = "comboBoxEquipmentFilter";
            comboBoxEquipmentFilter.Size = new Size(155, 33);
            comboBoxEquipmentFilter.TabIndex = 1;
            // 
            // labelEquipmentSellection
            // 
            labelEquipmentSellection.AutoSize = true;
            labelEquipmentSellection.Location = new Point(3, 15);
            labelEquipmentSellection.Name = "labelEquipmentSellection";
            labelEquipmentSellection.Size = new Size(183, 25);
            labelEquipmentSellection.TabIndex = 0;
            labelEquipmentSellection.Text = "📊 ОБОРУДОВАНИЕ";
            // 
            // EquipmentPartControl
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel1);
            Controls.Add(textBoxEquipmentSearch);
            Controls.Add(labelEquipmentSellection);
            Controls.Add(comboBoxEquipmentFilter);
            Name = "EquipmentPartControl";
            Size = new Size(521, 511);
            panel1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private ListView listViewEquipment;
        private TextBox textBoxEquipmentSearch;
        private ComboBox comboBoxEquipmentFilter;
        private Label labelEquipmentSellection;
    }
}
