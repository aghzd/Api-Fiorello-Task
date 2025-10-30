using Service.DTOs.SliderInfo;
namespace Service.Services.Interfaces
{
    public interface ISliderInfoService
    {
        Task CreateAsync(SliderInfoCreateDto model);
        Task<IEnumerable<SliderInfoDto>> GetAllAsync();
        Task DeleteAsync(int id);
    }
}
