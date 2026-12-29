
namespace E_Commerce.Persistence.EntitiesConfiguration
{
    public class OrdersConfiguration : IEntityTypeConfiguration<Orders>
    {
        public void Configure(EntityTypeBuilder<Orders> builder)
        {
            builder.HasKey(x => x.Order_id);
            builder.Property(x => x.Status).HasMaxLength(50);
            builder.Property(x => x.Total_amount).HasPrecision(10, 2);
            builder.HasOne(u => u.User)
                .WithMany(o => o.Orders)
                .HasForeignKey(u => u.User_id);
        }
    }


}
