using Bilet17.Models;

namespace Bilet17.Areas.Admin.ViewModels.Members
{
    public class UpdateMemberVM
    {
        public string FullName { get; set; }
        public string Description { get; set; }
        public IFormFile? Image { get; set; }
        public int PositionId { get; set; }
        public List<Position> Positions { get; set; } = new List<Position>();
    }
}
