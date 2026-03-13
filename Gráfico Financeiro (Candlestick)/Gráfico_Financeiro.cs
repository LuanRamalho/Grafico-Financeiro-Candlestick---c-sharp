using System;
using System.Collections.Generic;
using OxyPlot;
using OxyPlot.Series;
using OxyPlot.Axes;

public class FinancialChartGenerator
{
    public PlotModel CreateCandlestickChart()
    {
        var model = new PlotModel { Title = "Gráfico Candlestick - Exemplo" };

        // Configuração do Eixo X (Tempo/Datas)
        model.Axes.Add(new DateTimeAxis 
        { 
            Position = AxisPosition.Bottom, 
            StringFormat = "dd/MM",
            Title = "Data",
            IntervalType = DateTimeIntervalType.Days 
        });

        // Configuração do Eixo Y (Preço)
        model.Axes.Add(new LinearAxis 
        { 
            Position = AxisPosition.Left, 
            Title = "Preço (R$)",
            MajorGridlineStyle = LineStyle.Solid,
            MinorGridlineStyle = LineStyle.Dot 
        });

        // Criação da série Candlestick
        var candleSeries = new CandleStickSeries
        {
            Color = OxyColors.Black,
            IncreasingColor = OxyColors.DarkGreen,
            DecreasingColor = OxyColors.Red,
            DataFieldX = "Time",
            DataFieldHigh = "High",
            DataFieldLow = "Low",
            DataFieldOpen = "Open",
            DataFieldClose = "Close",
            Title = "Ativo Financeiro"
        };

        // Adicionando dados fictícios
        var startDay = DateTime.Today.AddDays(-5);
        candleSeries.Items.Add(new HighLowItem(DateTimeAxis.ToDouble(startDay), 110, 95, 100, 105)); // Alta
        candleSeries.Items.Add(new HighLowItem(DateTimeAxis.ToDouble(startDay.AddDays(1)), 115, 102, 105, 112)); // Alta
        candleSeries.Items.Add(new HighLowItem(DateTimeAxis.ToDouble(startDay.AddDays(2)), 113, 100, 112, 102)); // Baixa
        candleSeries.Items.Add(new HighLowItem(DateTimeAxis.ToDouble(startDay.AddDays(3)), 108, 98, 102, 106)); // Alta

        model.Series.Add(candleSeries);
        return model;
    }
}