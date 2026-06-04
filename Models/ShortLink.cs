using Newtonsoft.Json.Linq;

namespace LnkMaker.Models
{
    public class ShortLink
    {
        public long Id { get; set; }

        public JObject Token { get; set; } = new JObject();

        public LinkType LinkType { get; set; } = LinkType.None;

        public DateTime Expire { get; set; } = DateTime.UtcNow.AddDays(1);

        public bool Unlimited { get; set; } = true;
    }
}
