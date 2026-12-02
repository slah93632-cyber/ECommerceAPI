using E.Commerce.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E.Commerce.Domain.Entities.Orders
{
    public class Order : BaseEntity<Guid>
    {
        public Order()
        {

        }
        public Order(string userEmail, OrderAddress shipToAddress, ICollection<OrderItem> orderItems, DeliveryMethod deliveryMethod, decimal subTotle)
        {
            UserEmail = userEmail;
            ShipToAddress = shipToAddress;
            OrderItems = orderItems;
            DeliveryMethod = deliveryMethod;
            SubTotle = subTotle;
        }

        public string UserEmail { get; set; } = default!;
        public OrderAddress ShipToAddress { get; set; } = default!;
        public ICollection<OrderItem> OrderItems { get; set; } = [];
        public DeliveryMethod DeliveryMethod { get; set; } = default!;
        public decimal SubTotle { get; set; }
        public int DeliveryMethodId { get; set; }
        public DateTimeOffset OrderDate { get; set; } = DateTimeOffset.UtcNow;
        public OrderStatus Status { get; set; } = OrderStatus.Pending;
        public decimal GetTotle () => SubTotle + (DeliveryMethod?.Cost ?? 0);


    }
}
