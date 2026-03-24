using Domain.Model;

namespace Data
{
    public interface IPaisRepository
    {
        IEnumerable<Pais> GetAll();
    }
}
