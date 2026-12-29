namespace E_Commerce.Templates
{
    public static partial class OrderEmailTemplate
    {
        public static string GetSubject(int orderId, OrderStatus status)
        {
            return $"Order #{orderId} {status}";
        }

        public static string GetBody(Orders order)
        {
            var productsHtml = string.Join("", order.OrderItem.Select(item => $"""
            <tr>
                <td>{item.Product.Name}</td>
                <td>{item.Quantity}</td>
                <td>{item.Unit_Price:C}</td>
                <td>{item.Subtotal:C}</td>
            </tr>
            """));

            return $"""
            <h2>Order {order.Status}</h2>

            <p>Your order has been created successfully.</p>

            <p>
                <strong>Order ID:</strong> {order.Order_id}
            </p>

            <p>
                <strong>Status:</strong> {order.Status}
            </p>

            <table border="1" cellpadding="8" cellspacing="0">
                <thead>
                    <tr>
                        <th>Product</th>
                        <th>Quantity</th>
                        <th>Unit Price</th>
                        <th>Subtotal</th>
                    </tr>
                </thead>

                <tbody>
                    {productsHtml}
                </tbody>
            </table>

            <br/>

            <h3>Total: {order.Total_amount:C}</h3>
            """;
        }
    }




}
