using Mapster;

namespace E_Commerce.Mappping
{
    public class MappingConfigurations : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            TypeAdapterConfig<Orders, OrderResponse>
                .NewConfig()
                .Map(dest => dest.Status, src => src.Status.ToString());
        }
    }
}
