using System.ComponentModel.DataAnnotations;
using Bilet17.Models.Base;

namespace Bilet17.Models
{
    public class Member:BaseEntity
    {
        [MaxLength(4,ErrorMessage = "boyuy qoyan Neymandi")]
        public string FullName { get; set; }    
        public string Image { get; set; }    
        public string Description { get; set; }       
        public int PositionId { get; set; }
        public Position Position { get; set; }
    }
}
