using Microsoft.AspNetCore.Mvc;
using Microsoft.ML;
using Microsoft.ML.Transforms.TimeSeries;
using YapayZekaEntegrasyonu.Context;
using YapayZekaEntegrasyonu.Models;

namespace YapayZekaEntegrasyonu.ViewComponents.DashboaardViewComponents
{
    public class _DashboardForecastingPoliciesSalesComponentPartial : ViewComponent
    {
        private readonly AIContext _context;

        public _DashboardForecastingPoliciesSalesComponentPartial(AIContext context)
        {
            _context = context;
        }

        public IViewComponentResult Invoke()
        {
            DateTime endDate = new DateTime(2026, 5, 31);
            DateTime startDate = new DateTime(2025, 12, 1);

            var dbPolicies = _context.Policies
                .Where(x => x.CreatedDate >= startDate && x.CreatedDate <= endDate)
                .ToList();

            var targetTypes = new List<string>
    {
        "Araç Sigortası",
        "Hayat ve Güvence Sigortası",
        "Konut ve Mülk Sigortası",
        "Kurumsal ve Finansal Sigorta",
        "Sağlık Sigortası",

    };

            var mlContext = new MLContext(); 
            List<PolicyForecastViewModel> result = new();

            foreach (var policyType in targetTypes)
            {
                List<PolicyMonthlyData> monthlyList = new();
                int index = 1;

                
                for (DateTime date = startDate; date <= endDate; date = date.AddMonths(1))
                {
                    int count = dbPolicies
                        .Count(x => x.PolicyType == policyType &&
                                    x.CreatedDate.Year == date.Year &&
                                    x.CreatedDate.Month == date.Month);

                    monthlyList.Add(new PolicyMonthlyData
                    {
                        MonthIndex = index, 
                        Value = count       
                    });
                    index++;
                }

                var dataView = mlContext.Data.LoadFromEnumerable(monthlyList);

                var pipeline = mlContext.Forecasting.ForecastBySsa(
                    outputColumnName: "Forecast",
                    inputColumnName: "Value",
                    windowSize: 2,       
                    seriesLength: 6,
                    trainSize: 6,
                    horizon: 1,          
                    confidenceLevel: 0.95f);

                var model = pipeline.Fit(dataView);
                var forecastEngine = model.CreateTimeSeriesEngine<PolicyMonthlyData, PolicyForecastOutput>(mlContext);
                var prediction = forecastEngine.Predict();

                int predicted = (int)Math.Max(0, Math.Round(prediction.Forecast[0]));

                result.Add(new PolicyForecastViewModel
                {
                    PolicyType = policyType,
                    ForecastCount = predicted
                });
            }

            int total = result.Sum(x => x.ForecastCount);
            foreach (var item in result)
            {
                item.Percentage = total > 0 ? (item.ForecastCount * 100 / total) : 0;
            }

            return View(result);
        }
    }


    public class PolicyMonthlyData
    {
        public float MonthIndex { get; set; }
        public float Value { get; set; }
    }

    public class PolicyForecastOutput
    {
        public float[] Forecast { get; set; }
    }
}

