using System.ComponentModel.DataAnnotations;

namespace HomeSimulation3.Areas.Admin.ViewModels.Employee
{
    public record UpdateEmployeeVM
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Name is required...")]
        [StringLength(25, ErrorMessage = "Name  can't be exceed 25 characters")]
        [MinLength(3, ErrorMessage = "Name should contain at least 3 characters")]
        public string Name { get; set; }
        [Required(ErrorMessage = "FullAdress is required...")]
        [StringLength(50, ErrorMessage = "FullAdress  can't be exceed 50 characters")]
        [MinLength(3, ErrorMessage = "FullAdress should contain at least 3 characters")]
        public string FullAdress { get; set; }
        public string? ImageUrl { get; set; }
        [Required(ErrorMessage = "PositionId is required...")]
        public int PositionId { get; set; }
        public IFormFile ImageFile { get; set; }
    }
}
