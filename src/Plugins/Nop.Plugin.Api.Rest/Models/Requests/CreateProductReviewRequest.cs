namespace Nop.Plugin.Api.Rest.Models.Requests
{
    public class CreateProductReviewRequest
    {
        public int CustomerId { get; set; }
        public string Title { get; set; }
        public string ReviewText { get; set; }
        public int Rating { get; set; }
    }
}
