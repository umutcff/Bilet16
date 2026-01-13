namespace Bilet16.Models
{
    public class Position
    {
        public int Id {  get; set; }
        public string Name { get; set; } = string.Empty;
        public ICollection<Trainer>? Trainers {  get; set; }
    }
}
