using System.ComponentModel.DataAnnotations;
using Bilet17.Models;

namespace Bilet17.Areas.Admin.ViewModels.Members
{
    public class CreateMemberVM
    {
        [MinLength(3, ErrorMessage = "kiciy qoyan Neymandi")]
        public string FullName { get; set; }
        public string Description { get; set; }
        public IFormFile Image {  get; set; }
        public int PositionId { get; set; }
        public List<Position> Positions { get; set; } = new List<Position>();
    }
}
