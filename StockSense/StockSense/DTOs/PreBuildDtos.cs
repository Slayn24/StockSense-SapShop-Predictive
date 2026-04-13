namespace StockSense.DTOs
{
    public class CreatePreBuildDto
    {
        public string Name { get; set; } = "";
        public string Description { get; set; } = "";
        public string CompatibleBrand { get; set; } = "";
        public string CompatibleModel { get; set; } = "";
        public string TargetCC { get; set; } = "";
        public int EstimatedAddedCC { get; set; }
        public List<int> ProductIds { get; set; } = new();
    }
}