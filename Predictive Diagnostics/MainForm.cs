using ScottPlot.WinForms;

namespace Predictive_Diagnostics
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();

            var testPlot = new ScottPlot.WinForms.FormsPlot();
            this.Controls.Add(testPlot);
        }
    }
}
