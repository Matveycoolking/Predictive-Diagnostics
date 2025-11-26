using ScottPlot;
using ScottPlot.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

// Псевдонимы для устранения конфликта имен
using SColor = ScottPlot.Color;
using DColor = System.Drawing.Color;

namespace Predictive_Diagnostics.View.Controls
{
    public partial class GraphicPart : UserControl
    {
        // Графики для каждой вкладки
        private FormsPlot formsPlotPressure;
        private FormsPlot formsPlotTemperature;

        // Данные для графиков
        private List<DataPoint> pressureData = new List<DataPoint>();
        private List<DataPoint> temperatureData = new List<DataPoint>();

        // Таймер для обновления данных
        private System.Windows.Forms.Timer dataUpdateTimer;
        private bool isPaused = false;
        private DateTime startTime;
        private Random random = new Random();

        public GraphicPart()
        {
            InitializeComponent();
            InitializeCharts();
            InitializeTimer();
            InitializeComboBox();
            WireUpEvents();
        }

        private void InitializeCharts()
        {
            startTime = DateTime.Now;

            // Создаем графики для каждой вкладки
            formsPlotPressure = CreateChart("Давление (бар)", Colors.Blue);
            formsPlotTemperature = CreateChart("Температура (°C)", Colors.Red);

            // Добавляем графики на соответствующие вкладки
            tabPagePressure.Controls.Add(formsPlotPressure);
            tabPageTemperature.Controls.Add(formsPlotTemperature);

            // Настраиваем layout графиков
            SetChartLayout(formsPlotPressure);
            SetChartLayout(formsPlotTemperature);
        }

        private FormsPlot CreateChart(string title, SColor color)
        {
            var plot = new FormsPlot();
            plot.Dock = DockStyle.Fill;

            // Настройка внешнего вида графика
            plot.Plot.Title(title, size: 16, color: color);
            plot.Plot.XLabel("Время");
            plot.Plot.YLabel(title.Split(' ')[0]);

            // Установка стиля и сетки
            plot.Plot.Axes.Color(Colors.LightGray);
            plot.Plot.Axes.Title.LabelStyle.Bold = true;

            // Настройка сетки
            plot.Plot.Grid.MajorLineColor = DColor.FromArgb(40, 0, 0, 0);
            plot.Plot.Grid.MinorLineColor = DColor.FromArgb(20, 0, 0, 0);

            return plot;
        }

        private void SetChartLayout(FormsPlot plot)
        {
            // Настройка отступов через Margins
            plot.Plot.Margins(50, 50, 100, 50); // left, right, bottom, top
        }

        private void InitializeTimer()
        {
            dataUpdateTimer = new System.Windows.Forms.Timer();
            dataUpdateTimer.Interval = 1000; // 1 секунда
            dataUpdateTimer.Tick += DataUpdateTimer_Tick;
            dataUpdateTimer.Start();
        }

        private void InitializeComboBox()
        {
            comboBoxTimeRange.Items.AddRange(new object[] { "1 час", "6 часов", "24 часа", "7 дней" });
            comboBoxTimeRange.SelectedIndex = 0;
        }

        private void WireUpEvents()
        {
            buttonRefreshCharts.Click += ButtonRefreshCharts_Click;
            buttonClearCharts.Click += ButtonClearCharts_Click;
            buttonPauseCharts.Click += ButtonPauseCharts_Click;
            comboBoxTimeRange.SelectedIndexChanged += ComboBoxTimeRange_SelectedIndexChanged;
        }

        private void DataUpdateTimer_Tick(object sender, EventArgs e)
        {
            if (isPaused) return;

            // Генерация тестовых данных
            GenerateTestData();

            // Обновление графиков
            UpdateCharts();
        }

        private void GenerateTestData()
        {
            var currentTime = DateTime.Now;
            var elapsedSeconds = (currentTime - startTime).TotalSeconds;

            // Давление: синусоида с небольшим шумом
            double pressure = 100 + 50 * Math.Sin(elapsedSeconds * 0.1) + random.NextDouble() * 10 - 5;
            pressureData.Add(new DataPoint { Time = currentTime, Value = pressure });

            // Температура: медленно растущая с шумом
            double temperature = 20 + elapsedSeconds * 0.01 + random.NextDouble() * 2 - 1;
            temperatureData.Add(new DataPoint { Time = currentTime, Value = temperature });

            // Ограничиваем количество точек данных для производительности
            const int maxPoints = 1000;
            if (pressureData.Count > maxPoints)
            {
                pressureData.RemoveAt(0);
                temperatureData.RemoveAt(0);
            }
        }

        private void UpdateCharts()
        {
            // Обновляем график давления
            UpdateSingleChart(formsPlotPressure, pressureData, "Давление", Colors.Blue);

            // Обновляем график температуры
            UpdateSingleChart(formsPlotTemperature, temperatureData, "Температура", Colors.Red);

            // Принудительное обновление отображения
            formsPlotPressure.Refresh();
            formsPlotTemperature.Refresh();
        }

        private void UpdateSingleChart(FormsPlot plot, List<DataPoint> data, string label, SColor color)
        {
            if (data.Count == 0) return;

            plot.Plot.Clear();

            var xs = data.Select(d => d.Time.ToOADate()).ToArray();
            var ys = data.Select(d => d.Value).ToArray();

            var scatter = plot.Plot.Add.Scatter(xs, ys);
            scatter.Label = label;
            scatter.Color = color;
            scatter.LineWidth = 2;
            scatter.MarkerSize = 0;

            // Настраиваем оси времени
            plot.Plot.Axes.Bottom.Label.Text = "Время";
            plot.Plot.Axes.Left.Label.Text = label;
            plot.Plot.Title($"{label} ({GetCurrentUnit(label)})");

            // Автоматическое масштабирование
            plot.Plot.Axes.AutoScale();
        }

        private string GetCurrentUnit(string parameter)
        {
            return parameter switch
            {
                "Давление" => "бар",
                "Температура" => "°C",
                _ => ""
            };
        }

        // Обработчики событий
        private void ButtonRefreshCharts_Click(object sender, EventArgs e)
        {
            UpdateCharts();
        }

        private void ButtonClearCharts_Click(object sender, EventArgs e)
        {
            pressureData.Clear();
            temperatureData.Clear();
            UpdateCharts();
        }

        private void ButtonPauseCharts_Click(object sender, EventArgs e)
        {
            isPaused = !isPaused;
            buttonPauseCharts.Text = isPaused ? "▶️ Возобновить" : "⏸️ Пауза";
        }

        private void ComboBoxTimeRange_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Здесь можно реализовать фильтрацию данных по выбранному периоду
            var selectedRange = comboBoxTimeRange.SelectedItem?.ToString();
            if (selectedRange != null)
            {
                // MessageBox.Show($"Выбран период: {selectedRange}", "Период обновлен",
                //               MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // Структура для хранения данных
        private struct DataPoint
        {
            public DateTime Time { get; set; }
            public double Value { get; set; }
        }
    }
}