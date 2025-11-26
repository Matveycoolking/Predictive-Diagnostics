namespace Predictive_Diagnostics.Interfaces
{
    partial class DashboardControl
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
            equipmentPartControl1 = new Predictive_Diagnostics.View.Controls.EquipmentPartControl();
            panel2 = new Panel();
            parametrDisplayControl1 = new Predictive_Diagnostics.View.Controls.ParametrDisplayControl();
            panel3 = new Panel();
            arimaPartControl1 = new Predictive_Diagnostics.View.Controls.ArimaPartControl();
            panel4 = new Panel();
            graphicPart1 = new Predictive_Diagnostics.View.Controls.GraphicPart();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            panel4.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(equipmentPartControl1);
            panel1.Location = new Point(33, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(575, 484);
            panel1.TabIndex = 2;
            // 
            // equipmentPartControl1
            // 
            equipmentPartControl1.Dock = DockStyle.Fill;
            equipmentPartControl1.Location = new Point(0, 0);
            equipmentPartControl1.Name = "equipmentPartControl1";
            equipmentPartControl1.Size = new Size(575, 484);
            equipmentPartControl1.TabIndex = 0;
            // 
            // panel2
            // 
            panel2.Controls.Add(parametrDisplayControl1);
            panel2.Location = new Point(614, 35);
            panel2.Name = "panel2";
            panel2.Size = new Size(348, 283);
            panel2.TabIndex = 3;
            // 
            // parametrDisplayControl1
            // 
            parametrDisplayControl1.Dock = DockStyle.Fill;
            parametrDisplayControl1.Location = new Point(0, 0);
            parametrDisplayControl1.Name = "parametrDisplayControl1";
            parametrDisplayControl1.Size = new Size(348, 283);
            parametrDisplayControl1.TabIndex = 2;
            // 
            // panel3
            // 
            panel3.Controls.Add(arimaPartControl1);
            panel3.Location = new Point(33, 506);
            panel3.Name = "panel3";
            panel3.Size = new Size(417, 266);
            panel3.TabIndex = 4;
            // 
            // arimaPartControl1
            // 
            arimaPartControl1.Dock = DockStyle.Fill;
            arimaPartControl1.Location = new Point(0, 0);
            arimaPartControl1.Name = "arimaPartControl1";
            arimaPartControl1.Size = new Size(417, 266);
            arimaPartControl1.TabIndex = 0;
            // 
            // panel4
            // 
            panel4.Controls.Add(graphicPart1);
            panel4.Location = new Point(614, 356);
            panel4.Name = "panel4";
            panel4.Size = new Size(698, 585);
            panel4.TabIndex = 5;
            // 
            // graphicPart1
            // 
            graphicPart1.Dock = DockStyle.Fill;
            graphicPart1.Location = new Point(0, 0);
            graphicPart1.Name = "graphicPart1";
            graphicPart1.Size = new Size(698, 585);
            graphicPart1.TabIndex = 0;
            // 
            // DashboardControl
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel4);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "DashboardControl";
            Size = new Size(1315, 1150);
            panel1.ResumeLayout(false);
            panel2.ResumeLayout(false);
            panel3.ResumeLayout(false);
            panel4.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Panel panel2;
        private View.Controls.ParametrDisplayControl parametrDisplayControl1;
        private Panel panel3;
        private View.Controls.ArimaPartControl arimaPartControl1;
        private View.Controls.EquipmentPartControl equipmentPartControl1;
        private Panel panel4;
        private View.Controls.GraphicPart graphicPart1;
    }
}
