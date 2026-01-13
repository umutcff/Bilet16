using System.ComponentModel.DataAnnotations;

namespace Bilet16.ViewModels
{
    public class TrainerGetVM
    {
        public int Id { get; set; }

        [Required,MaxLength(256)]
        public string Name { get; set; } = string.Empty;
        [Required]
        public string Description { get; set; }= string.Empty;
        public int PositionId { get; set; }
        [Required]
        public string ImagePath { get; set; } = string.Empty;

    }
}
