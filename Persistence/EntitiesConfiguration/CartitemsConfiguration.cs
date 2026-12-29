
namespace E_Commerce.Persistence.EntitiesConfiguration
{
    public class CartitemsConfiguration : IEntityTypeConfiguration<Cartitems>
    {
        public void Configure(EntityTypeBuilder<Cartitems> builder)
        {
            builder.HasKey(x => x.Cart_item_id);
            builder.HasOne(u => u.User)
                .WithMany(c => c.CartItem)
                .HasForeignKey(u => u.User_id);
            builder.HasOne(P => P.Product)
                .WithMany(c => c.CartItem)
                .HasForeignKey(p => p.Product_id);
        }
    }


}
