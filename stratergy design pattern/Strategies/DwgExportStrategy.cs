using StrategyDesignPattern.Interfaces;
using StrategyDesignPattern.Models;

namespace StrategyDesignPattern.Strategies
{
    public class DwgExportStrategy : IExportStrategy
    {
        public void Export(Drawing drawing)
        {
            Console.WriteLine(
                $"Exporting {drawing.Name} to DWG.");
        }
    }
}