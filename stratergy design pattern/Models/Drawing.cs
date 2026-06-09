namespace StrategyDesignPattern.Models
{
    public class Drawing
    {
        public string Name { get; set; }
        public int ObjectCount { get; set; }

        public Drawing(string name, int objectCount)
        {
            Name = name;
            ObjectCount = objectCount;
        }
    }
}