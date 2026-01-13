namespace Bilet16.Models
{
    public class Trainer
    {
        public int Id {  get; set; }
        public string Name { get; set; }=string.Empty;
        public string Description { get; set; } = string.Empty;
        public Position? Position { get; set; }
        public int PositionId { get; set; }
        public string ImagePath { get; set; } = string.Empty;
    }
}
