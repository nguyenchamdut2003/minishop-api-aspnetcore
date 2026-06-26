using System.ComponentModel.DataAnnotations;

namespace MiniShop.Api.DTOs
{
    public class CreateOrderDto
    {
        [Range(1, int.MaxValue)]
        public int CustomerId { get; set; }

        [MinLength(1)]
        public List<CreateOrderItemDto> Items { get; set; } = new();
    }
}
