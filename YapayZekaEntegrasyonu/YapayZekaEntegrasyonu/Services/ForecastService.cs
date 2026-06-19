using Microsoft.ML;
using Microsoft.ML.Transforms.TimeSeries;

namespace YapayZekaEntegrasyonu.Services
{
    public class PolicySalesData
    {
        public DateTime Date { get; set; }
        public float SatisAdedi { get; set; }
    }

    public class PolicySalesForecast
    {
        public float[] ForecastedValues { get; set; }
        public float[] LowerBoundValues { get; set; }
        public float[] UpperBoundValues { get; set; }
    }


    public class ForecastService
    {
        private readonly MLContext _mLContext;

        public ForecastService()
        {
            _mLContext = new MLContext();
        }

        public PolicySalesForecast GetForecast(List<PolicySalesData> salesData, int horizon = 3) //tahminleme - 5gunluk tahmin
        {                                                                                       //Singular Spectrum Analysis / ssa
            var dataView = _mLContext.Data.LoadFromEnumerable(salesData);                       //ML kutuphanesin giris,makine ogernimi
            var foracastingPipeLine = _mLContext.Forecasting.ForecastBySsa(                     //zaman serisi tahmini / ssa tahmin modeli
                outputColumnName: "ForecastedValues",                                           //tahmin degerinim saklanacagi sutunu
                inputColumnName: "SatisAdedi",                                                  //tahmin icin kullanılacak veri sutunu
                windowSize: 6,                                                                  //ssa veri dongu tespiti
                seriesLength: salesData.Count,                                                  // veri serisi toplam uzunlugu
                trainSize: salesData.Count,                                                     // modelin egitilecegi veri kumesi
                horizon: horizon,                                                               // tahmini kac adıım ileri
                confidenceLevel: 0.95f,                                                         // tahminlerin guven aralıgi %95 saglama
                confidenceLowerBoundColumn: "LowerBoundValues",                                 //\\ 
                confidenceUpperBoundColumn: "UpperBoundValues"                                  //|| alt,ust sınıfların saklanacagı sutunlar 

                );

            var model = foracastingPipeLine.Fit(dataView);                                      //gecmis verileri egitir, model olusur
            var forecastingEngine = model.CreateTimeSeriesEngine<PolicySalesData, PolicySalesForecast>(_mLContext); // modelden zaman serisi motoru


            return forecastingEngine.Predict();                                                 //tahmin motoru calisir 

        }


    }
}
