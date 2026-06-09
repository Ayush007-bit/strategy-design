using StrategyDesignPattern.Interfaces;
using StrategyDesignPattern.Models;

namespace StrategyDesignPattern.Context
{
    public class ExportManager
    {
        private IExportStrategy _strategy;

        public ExportManager(IExportStrategy strategy)
        {
            _strategy = strategy;
        }

        public void ChangeStrategy(IExportStrategy strategy)
        {
            _strategy = strategy;
        }

        public void Export(Drawing drawing)
        {
            _strategy.Export(drawing);
        }
    }
}