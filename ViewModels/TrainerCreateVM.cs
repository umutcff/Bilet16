using System.ComponentModel.DataAnnotations;

namespace Bilet16.ViewModels
{
    public class TrainerCreateVM
    {
        public int Id { get; set; }
        [Required, MaxLength(256)]
        public string Name { get; set; } = string.Empty;
        public string Description {  get; set; } = string.Empty;
        [Required]
        public int PositionId { get; set; }
        [Required]
        public IFormFile? ImagePath { get; set; } = null;

    }
}
