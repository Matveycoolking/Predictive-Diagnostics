namespace Predictive_Diagnostics.View.Controls
{
    partial class ArimaPartControl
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
            labelName = new Label();
            labelFailureProb = new Label();
            labelFailureTime = new Label();
            labelRecommendation = new Label();
            labelFailureProbValue = new Label();
            labelFailureTimeValue = new Label();
            labelRecommendationValue = new Label();
            SuspendLayout();
            // 
            // labelName
            // 
            labelName.AutoSize = true;
            labelName.Location = new Point(25, 44);
            labelName.Name = "labelName";
            labelName.Size = new Size(168, 25);
            labelName.TabIndex = 0;
            labelName.Text = "🔮Прогноз Арима";
            // 
            // labelFailureProb
            // 
            labelFailureProb.AutoSize = true;
            labelFailureProb.Location = new Point(25, 107);
            labelFailureProb.Name = "labelFailureProb";
            labelFailureProb.Size = new Size(184, 25);
            labelFailureProb.TabIndex = 1;
            labelFailureProb.Text = "Вероятность Отказа: ";
            // 
            // labelFailureTime
            // 
            labelFailureTime.AutoSize = true;
            labelFailureTime.Location = new Point(25, 155);
            labelFailureTime.Name = "labelFailureTime";
            labelFailureTime.Size = new Size(145, 25);
            labelFailureTime.TabIndex = 2;
            labelFailureTime.Text = "Прогноз отказа:";
            // 
            // labelRecommendation
            // 
            labelRecommendation.AutoSize = true;
            labelRecommendation.Location = new Point(25, 194);
            labelRecommendation.Name = "labelRecommendation";
            labelRecommendation.Size = new Size(141, 25);
            labelRecommendation.TabIndex = 3;
            labelRecommendation.Text = "Рекомендация: ";
            // 
            // labelFailureProbValue
            // 
            labelFailureProbValue.AutoSize = true;
            labelFailureProbValue.Location = new Point(215, 107);
            labelFailureProbValue.Name = "labelFailureProbValue";
            labelFailureProbValue.Size = new Size(61, 25);
            labelFailureProbValue.TabIndex = 4;
            labelFailureProbValue.Text = "45.3%";
            // 
            // labelFailureTimeValue
            // 
            labelFailureTimeValue.AutoSize = true;
            labelFailureTimeValue.Location = new Point(215, 155);
            labelFailureTimeValue.Name = "labelFailureTimeValue";
            labelFailureTimeValue.Size = new Size(149, 25);
            labelFailureTimeValue.TabIndex = 5;
            labelFailureTimeValue.Text = "25.12.2024 08:15";
            // 
            // labelRecommendationValue
            // 
            labelRecommendationValue.AutoSize = true;
            labelRecommendationValue.Location = new Point(215, 194);
            labelRecommendationValue.Name = "labelRecommendationValue";
            labelRecommendationValue.Size = new Size(189, 25);
            labelRecommendationValue.TabIndex = 6;
            labelRecommendationValue.Text = "Проверить клапаны...";
            // 
            // ArimaPartControl
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(labelRecommendationValue);
            Controls.Add(labelFailureTimeValue);
            Controls.Add(labelFailureProbValue);
            Controls.Add(labelRecommendation);
            Controls.Add(labelFailureTime);
            Controls.Add(labelFailureProb);
            Controls.Add(labelName);
            Name = "ArimaPartControl";
            Size = new Size(488, 278);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelName;
        private Label labelFailureProb;
        private Label labelFailureTime;
        private Label labelRecommendation;
        private Label labelFailureProbValue;
        private Label labelFailureTimeValue;
        private Label labelRecommendationValue;
    }
}
