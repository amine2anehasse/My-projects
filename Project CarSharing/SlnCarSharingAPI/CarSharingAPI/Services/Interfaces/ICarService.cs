using CarSharingAPI.Common;
using CarSharingAPI.Dto.Car;

namespace CarSharingAPI.Interfaces
{
    public interface ICarService
    {
        IEnumerable<CarListDto> GetAll();
        Result<CarListDto> GetById(int id);
        Result<CarListDto> Create(CreateCar dto, string ownerId);
    }
}
