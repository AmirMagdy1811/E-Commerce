
namespace E_Commerce.Persistence.EntitiesConfiguration
{
    public class OrderItemsConfiguration : IEntityTypeConfiguration<OrderItems>
    {
        public void Configure(EntityTypeBuilder<OrderItems> builder)
        {
            builder.HasKey(x => x.Order_item_id);
            builder.Property(x => x.Unit_Price).HasPrecision(10, 2);
            builder.Property(x => x.Subtotal).HasPrecision(10, 2);
            builder.HasOne(o => o.Order)
                .WithMany(ot => ot.OrderItem)
                .HasForeignKey(o => o.Order_id);

            builder.HasOne(P => P.Product)
               .WithMany(ot => ot.OrderItem)
               .HasForeignKey(o => o.Product_id);

        }
    }


}
