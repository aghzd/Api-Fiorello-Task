using AutoMapper;
using Domain.Entities;
using Repository.Repositories.Interfaces;
using Service.DTOs.SliderInfo;
using Service.Services.Interfaces;

namespace Service.Services
{
    public class SliderInfoService : ISliderInfoService
    {
        private readonly ISliderInfoRepository _sliderInfoRepository;
        private readonly IMapper _mapper;
        public SliderInfoService(ISliderInfoRepository sliderInfoRepository, IMapper mapper)
        {
            _sliderInfoRepository = sliderInfoRepository;
            _mapper = mapper;
        }
        public async Task CreateAsync(SliderInfoCreateDto model)
        {
            await _sliderInfoRepository.CreateAsync(_mapper.Map<SliderInfo>(model));
        }

        public async Task DeleteAsync(int id)
        {
            var sliderInfo = await _sliderInfoRepository.GetByIdAsync(id);
            await _mapper.Map<Task>(_sliderInfoRepository.DeleteAsync(sliderInfo));
        }

        public async Task<IEnumerable<SliderInfoDto>> GetAllAsync()
        {
            var sliderInfos = await _sliderInfoRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<SliderInfoDto>>(sliderInfos);
        }
    }
}