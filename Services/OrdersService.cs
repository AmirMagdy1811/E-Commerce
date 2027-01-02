

using E_Commerce.Contracts.Orders;
using E_Commerce.Contracts.User;
using E_Commerce.Errors;
using E_Commerce.Templates;
using MailKit.Search;
using Mapster;
using Microsoft.AspNetCore.Identity;
using System.Security.Cryptography;

namespace E_Commerce.Services
{
    public class OrdersService(
        IOrderRepository orderRepository,
        UserManager<Users> userManager,
        IEmailService emailService) : IOrdersService
    {
        private readonly IOrderRepository _orderRepository = orderRepository;
        private readonly UserManager<Users> _userManager = userManager;
        private readonly IEmailService _emailService = emailService;

        public async Task<IEnumerable<OrderResponse>> GetAllAsync(CancellationToken cancellation = default)
        {
            var result = await _orderRepository.GetAllAsync(cancellation);

            return result.Adapt<IEnumerable<OrderResponse>>();
        }


        public async Task<Result<OrderResponse>> GetAsync(int orderId, CancellationToken cancellation = default)
        {
            var order = await _orderRepository.GetAsync(orderId, cancellation);
            if (order.IsFailure)
                return Result.Failure<OrderResponse>(order.Error);
            return Result.Success(order.Value.Adapt<OrderResponse>());

        }

        public async Task<Result<UserResponse>> GetByUserIdAsync(string userId, CancellationToken cancellation = default)
        {
            var user = await _orderRepository.GetByUserIdAsync(userId, cancellation);
            if (user.IsFailure)
                return Result.Failure<UserResponse>(user.Error);
            return Result.Success(user.Value.Adapt<UserResponse>());
        }

        public async Task<Result<OrderResponse>> AddAsync(string userId, CancellationToken cancellation = default)
        {

            await using var transaction = await _orderRepository.BeginTransactionAsync(cancellation);
            try
            {
                var result = await _orderRepository.AddAsync(userId, cancellation);
                if (result.IsFailure)
                {
                    await transaction.RollbackAsync(cancellation);
                    return Result.Failure<OrderResponse>(result.Error);
                }
                var order = result.Value;

                await transaction.CommitAsync(cancellation);

               
               

                var sendEmail = await SendEmailAsync(order.Order_id, userId,order.Status, order);
                if (sendEmail.IsFailure)
                    return Result.Failure<OrderResponse>(sendEmail.Error);

                return Result.Success(order.Adapt<OrderResponse>());

            }
            catch(Exception )
            {
                await transaction.RollbackAsync(cancellation);

                return Result.Failure<OrderResponse>(OrdersError.OrderCreationFailed);
            }
        }

        public async Task<Result<OrderResponse>> UpdateAsync(int id, OrderRequest request, CancellationToken cancellation = default)
        {
            var currentOrder = await _orderRepository.UpdateAsync(id, request, cancellation);
            if (currentOrder.IsFailure)
                return Result.Failure<OrderResponse>(currentOrder.Error);

            var order = currentOrder.Value;

            var sendEmail = await SendEmailAsync(order.Order_id, order.User_id , order.Status, order);
            if (sendEmail.IsFailure)
                return Result.Failure<OrderResponse>(sendEmail.Error);

            return Result.Success(currentOrder.Value.Adapt<OrderResponse>());
        }

        public async Task<Result> SendEmailAsync(int orderid ,string userId ,OrderStatus status, Orders order)
        {
            var user = await _userManager.FindByIdAsync(userId);

            if (user is null || string.IsNullOrEmpty(user.Email))
                return Result.Failure<OrderResponse>(
                    OrdersError.BadOrderRequest);


            var subject = OrderEmailTemplate.GetSubject(order.Order_id , order.Status);
            var body = OrderEmailTemplate.GetBody(order);
            await _emailService.SendEmailAsync(
                user.Email,
                subject,
                body
                );

            return Result.Success();
        }
    }


    //var user = await _userManager.FindByIdAsync(userId);

    //if (user is null || string.IsNullOrEmpty(user.Email))
    //    return Result.Failure<OrderResponse>(
    //        OrdersError.BadOrderRequest);

    // Create Email
    //    var productsHtml = string.Join("", order.OrderItem.Select(item => $"""
    //<tr>
    //    <td>{item.Product.Name}</td>
    //    <td>{item.Quantity}</td>
    //    <td>{item.Unit_Price:C}</td>
    //    <td>{item.Subtotal:C}</td>
    //</tr>
    //"""));

    //    var subject = $"Order #{order.Order_id} Confirmation";

    //    var body = $"""
    //<h2>Order Confirmation</h2>

    //<p>Your order has been created successfully.</p>

    //<p>
    //    <strong>Order ID:</strong> {order.Order_id}
    //</p>

    //<p>
    //    <strong>Status:</strong> {order.Status}
    //</p>

    //<table border="1" cellpadding="8" cellspacing="0">
    //    <thead>
    //        <tr>
    //            <th>Product</th>
    //            <th>Quantity</th>
    //            <th>Unit Price</th>
    //            <th>Subtotal</th>
    //        </tr>
    //    </thead>

    //    <tbody>
    //        {productsHtml}
    //    </tbody>
    //</table>

    //<br/>

    //<h3>Total: {order.Total_amount:C}</h3>
    //""";
    //var subject = OrderEmailTemplate.GetSubject(order.Order_id);
    //var body = OrderEmailTemplate.GetBody(order);
    //await _emailService.SendEmailAsync(
    //    user.Email,
    //    subject,
    //    body,
    //    cancellation);
}
