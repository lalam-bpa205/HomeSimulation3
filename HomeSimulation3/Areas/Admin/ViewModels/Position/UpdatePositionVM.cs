using System.ComponentModel.DataAnnotations;

namespace HomeSimulation3.Areas.Admin.ViewModels.Position
{
    public record UpdatePositionVM
    {
        [Required(ErrorMessage = "Name is required...")]
        [StringLength(30, ErrorMessage = "Name can't be exceed 30 characters")]
        [MinLength(3, ErrorMessage = "Name should contain at least 3 characters")]
        public string Name { get; set; }
        public int Id {  get; set; }
    }
}
