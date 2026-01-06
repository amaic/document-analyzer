using De.Amaic.Shared.Interfaces;

namespace De.Amaic.Shared.Services
{
    public class GuidProvider : IGuidProvider
    {
        public Guid NewGuid()
        => Guid.NewGuid();
    }
}