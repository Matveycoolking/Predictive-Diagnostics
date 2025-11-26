namespace Predictive_Diagnostics
{
    partial class MainForm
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
            tableLayoutPanel1 = new TableLayoutPanel();
            panelNavigation = new Panel();
            ButtonSettings = new Button();
            ButtonReports = new Button();
            ButtonAllerts = new Button();
            ButtonEquipment = new Button();
            ButtonDashboard = new Button();
            labelNavigation = new Label();
            panelMain = new Panel();
            dashboardControl1 = new Predictive_Diagnostics.Interfaces.DashboardControl();
            tableLayoutPanel1.SuspendLayout();
            panelNavigation.SuspendLayout();
            panelMain.SuspendLayout();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 2;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20.24048F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 79.75952F));
            tableLayoutPanel1.Controls.Add(panelNavigation, 0, 0);
            tableLayoutPanel1.Controls.Add(panelMain, 1, 0);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Size = new Size(1155, 1170);
            tableLayoutPanel1.TabIndex = 2;
            // 
            // panelNavigation
            // 
            panelNavigation.Controls.Add(ButtonSettings);
            panelNavigation.Controls.Add(ButtonReports);
            panelNavigation.Controls.Add(ButtonAllerts);
            panelNavigation.Controls.Add(ButtonEquipment);
            panelNavigation.Controls.Add(ButtonDashboard);
            panelNavigation.Controls.Add(labelNavigation);
            panelNavigation.Dock = DockStyle.Fill;
            panelNavigation.Location = new Point(3, 3);
            panelNavigation.Name = "panelNavigation";
            panelNavigation.Size = new Size(227, 1164);
            panelNavigation.TabIndex = 0;
            // 
            // ButtonSettings
            // 
            ButtonSettings.Location = new Point(3, 266);
            ButtonSettings.Name = "ButtonSettings";
            ButtonSettings.Size = new Size(184, 34);
            ButtonSettings.TabIndex = 5;
            ButtonSettings.Text = "⚙️  Настройки";
            ButtonSettings.UseVisualStyleBackColor = true;
            // 
            // ButtonReports
            // 
            ButtonReports.Location = new Point(3, 226);
            ButtonReports.Name = "ButtonReports";
            ButtonReports.Size = new Size(184, 34);
            ButtonReports.TabIndex = 4;
            ButtonReports.Text = "📋 Отчеты";
            ButtonReports.UseVisualStyleBackColor = true;
            // 
            // ButtonAllerts
            // 
            ButtonAllerts.Location = new Point(3, 186);
            ButtonAllerts.Name = "ButtonAllerts";
            ButtonAllerts.Size = new Size(184, 34);
            ButtonAllerts.TabIndex = 3;
            ButtonAllerts.Text = "⚠️  Тревоги";
            ButtonAllerts.UseVisualStyleBackColor = true;
            // 
            // ButtonEquipment
            // 
            ButtonEquipment.Location = new Point(3, 146);
            ButtonEquipment.Name = "ButtonEquipment";
            ButtonEquipment.Size = new Size(184, 34);
            ButtonEquipment.TabIndex = 2;
            ButtonEquipment.Text = "🔧 Оборудование";
            ButtonEquipment.UseVisualStyleBackColor = true;
            // 
            // ButtonDashboard
            // 
            ButtonDashboard.Location = new Point(6, 106);
            ButtonDashboard.Name = "ButtonDashboard";
            ButtonDashboard.Size = new Size(178, 34);
            ButtonDashboard.TabIndex = 1;
            ButtonDashboard.Text = "📈 Дашборд ";
            ButtonDashboard.UseVisualStyleBackColor = true;
            // 
            // labelNavigation
            // 
            labelNavigation.AutoSize = true;
            labelNavigation.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            labelNavigation.Location = new Point(3, 30);
            labelNavigation.Name = "labelNavigation";
            labelNavigation.Size = new Size(106, 25);
            labelNavigation.TabIndex = 0;
            labelNavigation.Text = "Navigation";
            // 
            // panelMain
            // 
            panelMain.Controls.Add(dashboardControl1);
            panelMain.Dock = DockStyle.Fill;
            panelMain.Location = new Point(236, 3);
            panelMain.Name = "panelMain";
            panelMain.Size = new Size(916, 1164);
            panelMain.TabIndex = 1;
            // 
            // dashboardControl1
            // 
            dashboardControl1.Dock = DockStyle.Fill;
            dashboardControl1.Location = new Point(0, 0);
            dashboardControl1.Name = "dashboardControl1";
            dashboardControl1.Size = new Size(916, 1164);
            dashboardControl1.TabIndex = 0;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1155, 1170);
            Controls.Add(tableLayoutPanel1);
            Name = "MainForm";
            Text = " Predictive Diagnostics";
            tableLayoutPanel1.ResumeLayout(false);
            panelNavigation.ResumeLayout(false);
            panelNavigation.PerformLayout();
            panelMain.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;
        private Panel panelNavigation;
        private Panel panelMain;
        private Label labelNavigation;
        private Button ButtonSettings;
        private Button ButtonReports;
        private Button ButtonAllerts;
        private Button ButtonEquipment;
        private Button ButtonDashboard;
        private Interfaces.DashboardControl dashboardControl1;
    }
}
