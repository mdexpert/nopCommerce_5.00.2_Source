using System;

namespace Nop.Plugin.Api.Rest.Models
{
    public class ReturnRequestDto
    {
        public int Id { get; set; }
        public int OrderItemId { get; set; }
        public int CustomerId { get; set; }
        public int StatusId { get; set; }
        public DateTime CreatedOnUtc { get; set; }
    }
}
