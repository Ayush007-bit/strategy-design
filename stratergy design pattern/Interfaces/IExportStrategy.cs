using StrategyDesignPattern.Models;

namespace StrategyDesignPattern.Interfaces
{
    public interface IExportStrategy
    {
        void Export(Drawing drawing);
    }
}