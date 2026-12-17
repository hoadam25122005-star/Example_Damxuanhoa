using Syncfusion.Maui.Toolkit.Charts;

namespace Example_Damxuanhoa.Pages.Controls
{
    public class LegendExt : ChartLegend
    {
        protected override double GetMaximumSizeCoefficient()
        {
            return 0.5;
        }
    }
}
