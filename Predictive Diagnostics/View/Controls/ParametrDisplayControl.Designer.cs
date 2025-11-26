namespace Predictive_Diagnostics.View.Controls
{
    partial class ParametrDisplayControl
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
            lableTemputure = new Label();
            labelPressure = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            labelPressureValue = new Label();
            labelTemputureValue = new Label();
            label9 = new Label();
            label10 = new Label();
            labelPressureStatus = new Label();
            labelTemputureStatus = new Label();
            labelSelectedEquipment = new Label();
            label1 = new Label();
            SuspendLayout();
            // 
            // lableTemputure
            // 
            lableTemputure.AutoSize = true;
            lableTemputure.Location = new Point(15, 52);
            lableTemputure.Name = "lableTemputure";
            lableTemputure.Size = new Size(152, 25);
            lableTemputure.TabIndex = 0;
            lableTemputure.Text = "🌡️ Температура:";
            // 
            // labelPressure
            // 
            labelPressure.AutoSize = true;
            labelPressure.Location = new Point(15, 99);
            labelPressure.Name = "labelPressure";
            labelPressure.Size = new Size(124, 25);
            labelPressure.TabIndex = 1;
            labelPressure.Text = "💨 Давление:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(15, 159);
            label3.Name = "label3";
            label3.Size = new Size(212, 25);
            label3.TabIndex = 2;
            label3.Text = "И остальные параметры";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(15, 217);
            label4.Name = "label4";
            label4.Size = new Size(59, 25);
            label4.TabIndex = 3;
            label4.Text = "label4";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(170, 217);
            label5.Name = "label5";
            label5.Size = new Size(59, 25);
            label5.TabIndex = 7;
            label5.Text = "label5";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(170, 159);
            label6.Name = "label6";
            label6.Size = new Size(59, 25);
            label6.TabIndex = 6;
            label6.Text = "label6";
            // 
            // labelPressureValue
            // 
            labelPressureValue.AutoSize = true;
            labelPressureValue.Location = new Point(170, 99);
            labelPressureValue.Name = "labelPressureValue";
            labelPressureValue.Size = new Size(77, 25);
            labelPressureValue.TabIndex = 5;
            labelPressureValue.Text = "100 бар";
            // 
            // labelTemputureValue
            // 
            labelTemputureValue.AutoSize = true;
            labelTemputureValue.Location = new Point(170, 52);
            labelTemputureValue.Name = "labelTemputureValue";
            labelTemputureValue.Size = new Size(30, 25);
            labelTemputureValue.TabIndex = 4;
            labelTemputureValue.Text = "0c";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(252, 217);
            label9.Name = "label9";
            label9.Size = new Size(59, 25);
            label9.TabIndex = 11;
            label9.Text = "label9";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(252, 159);
            label10.Name = "label10";
            label10.Size = new Size(69, 25);
            label10.TabIndex = 10;
            label10.Text = "label10";
            // 
            // labelPressureStatus
            // 
            labelPressureStatus.AutoSize = true;
            labelPressureStatus.Location = new Point(252, 99);
            labelPressureStatus.Name = "labelPressureStatus";
            labelPressureStatus.Size = new Size(37, 25);
            labelPressureStatus.TabIndex = 9;
            labelPressureStatus.Text = "✅";
            // 
            // labelTemputureStatus
            // 
            labelTemputureStatus.AutoSize = true;
            labelTemputureStatus.Location = new Point(252, 52);
            labelTemputureStatus.Name = "labelTemputureStatus";
            labelTemputureStatus.Size = new Size(37, 25);
            labelTemputureStatus.TabIndex = 8;
            labelTemputureStatus.Text = "⚠️";
            // 
            // labelSelectedEquipment
            // 
            labelSelectedEquipment.AutoSize = true;
            labelSelectedEquipment.Location = new Point(221, 14);
            labelSelectedEquipment.Name = "labelSelectedEquipment";
            labelSelectedEquipment.Size = new Size(100, 25);
            labelSelectedEquipment.TabIndex = 13;
            labelSelectedEquipment.Text = "PUMP0101";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(15, 14);
            label1.Name = "label1";
            label1.Size = new Size(196, 25);
            label1.TabIndex = 12;
            label1.Text = "📈 РЕАЛЬНОЕ ВРЕМЯ:";
            // 
            // ParametrDisplayControl
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(labelSelectedEquipment);
            Controls.Add(label1);
            Controls.Add(label9);
            Controls.Add(label10);
            Controls.Add(labelPressureStatus);
            Controls.Add(labelTemputureStatus);
            Controls.Add(label5);
            Controls.Add(label6);
            Controls.Add(labelPressureValue);
            Controls.Add(labelTemputureValue);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(labelPressure);
            Controls.Add(lableTemputure);
            Name = "ParametrDisplayControl";
            Size = new Size(396, 389);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lableTemputure;
        private Label labelPressure;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label labelPressureValue;
        private Label labelTemputureValue;
        private Label label9;
        private Label label10;
        private Label labelPressureStatus;
        private Label labelTemputureStatus;
        private Label labelSelectedEquipment;
        private Label label1;
    }
}
