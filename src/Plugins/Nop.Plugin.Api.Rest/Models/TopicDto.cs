namespace Nop.Plugin.Api.Rest.Models
{
    public class TopicDto
    {
        public int Id { get; set; }
        public string SystemName { get; set; }
        public string Title { get; set; }
        public string Body { get; set; }
        public bool Published { get; set; }
    }
}
