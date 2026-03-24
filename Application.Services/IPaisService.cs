using DTOs;

namespace Application.Services
{
    public interface IPaisService
    {
        IEnumerable<PaisDTO> GetAll();
    }
}
