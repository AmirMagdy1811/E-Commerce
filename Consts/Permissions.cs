namespace E_Commerce.Abstractions.Consts
{
    public static class Permissions

    {
        public static string Type { get; } = "permissions";
                                           

        public const string GetCategories = "categories:read";
        public const string AddCategories = "categories:add";
        public const string UpdateCategories = "categories:update";
        public const string DeleteCategories = "categories:delete";

        public const string GetProducts = "products:read";
        public const string AddProducts = "products:add";
        public const string UpdateProducts = "products:update";
        public const string DeleteProducts = "products:delete";

        public const string GetOrders = "orders:read";
        public const string AddOrders = "orders:add";
        public const string UpdateOrders = "orders:update";
        public const string DeleteOrders = "orders:delete";

        public const string GetCartItems = "cartItems:read";
        public const string AddCartItems = "cartItems:add";
        public const string UpdateCartItems = "cartItems:update";
        public const string DeleteCartItems = "cartItems:delete";

        public const string GetOrderItems = "orderItems:read";
        public const string AddOrderItems = "orderItems:add";
        public const string UpdateOrderItems = "orderItems:update";
        public const string DeleteOrderItems = "orderItems:delete";

        public const string GetUsers = "users:read";
        public const string AddUsers = "users:add";
        public const string UpdateUsers = "users:update";
        public const string DeleteUsers = "users:delete";

        public const string GetRoles = "roles:read";
        public const string AddRoles = "roles:add";
        public const string UpdateRoles = "roles:update";
        public const string DeleteRoles = "roles:delete";

       

        public static IList<string?> GetAllPermissions()
            => typeof(Permissions).GetFields().Select(x => x.GetValue(x) as string).ToList();


    }
}
