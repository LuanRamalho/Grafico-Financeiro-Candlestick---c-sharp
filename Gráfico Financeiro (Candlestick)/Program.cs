using System;
using System.Windows.Forms;
using OxyPlot.WindowsForms;

namespace GraficoFinanceiroApp
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // Criamos um formulário simples via código
            Form mainForm = new Form
            {
                Text = "Visualizador de Candlestick",
                Width = 800,
                Height = 600
            };

            // Criamos o controle que exibirá o gráfico
            PlotView plotView = new PlotView
            {
                Dock = DockStyle.Fill
            };

            // Instanciamos sua classe geradora e atribuímos o modelo
            var generator = new FinancialChartGenerator();
            plotView.Model = generator.CreateCandlestickChart();

            // Adicionamos o gráfico ao formulário e rodamos
            mainForm.Controls.Add(plotView);
            Application.Run(mainForm);
        }
    }
}