using Shared.DTO.CategoryDTOs;
using DAL.Models;
using DAL.Interfaces;
using BAL.IServices;
using AutoMapper;

namespace BAL.Services
{
    public class CategoriesService : IcategoryService
    {
        protected readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public CategoriesService(IUnitOfWork unitOfWork,IMapper mapper)
        {
            _mapper = mapper;
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<CategoryDto>> GetAllAsync()
        {
            var categories =await  _unitOfWork.Repository<ICategoryRepository>().GetAllAsync();

            return _mapper.Map<IEnumerable<CategoryDto>>(categories);
        }

        public async Task<CategoryDto?> GetByIdAsync(int id)
        {
            var category =await _unitOfWork.Repository<ICategoryRepository>().GetByIdAsync(id);

            if (category == null)
                return null;

            return _mapper.Map<CategoryDto>(category);
        }

        public async Task Add(CreateCategoryDTOs dto)
        {
            Category category=_mapper.Map<Category>(dto);

            await _unitOfWork.Repository<ICategoryRepository>().Add(category);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task Update(UpdateCategoryDTOs dto)
        {
            var category =await _unitOfWork.Repository<ICategoryRepository>().GetByIdAsync(dto.CategoryId);
            if (category == null)
                return;

            _mapper.Map(dto, category);

            _unitOfWork.Repository<ICategoryRepository>().Update(category);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task Delete(int id)
        {
            var category =await _unitOfWork.Repository<ICategoryRepository>().GetByIdAsync(id);

            if (category == null)
                return;

            _unitOfWork.Repository<ICategoryRepository>().Delete(category);
            await _unitOfWork.SaveChangesAsync();
        }
    }
}
