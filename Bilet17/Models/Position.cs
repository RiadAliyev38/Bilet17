using Bilet17.Models.Base;

namespace Bilet17.Models
{
    public class Position:BaseEntity
    {
        public string Name { get; set; }

        public List<Member> Members { get; set; }
    }
}
