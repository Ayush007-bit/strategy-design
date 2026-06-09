using StrategyDesignPattern.Context;
using StrategyDesignPattern.Models;
using StrategyDesignPattern.Strategies;

namespace StrategyDesignPattern
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Drawing drawing =
                new Drawing("BuildingPlan", 500);

            ExportManager manager =
                new ExportManager(new PdfExportStrategy());

            manager.Export(drawing);

            manager.ChangeStrategy(
                new DwgExportStrategy());

            manager.Export(drawing);

            manager.ChangeStrategy(
                new IfcExportStrategy());

            manager.Export(drawing);
        }
    }
}