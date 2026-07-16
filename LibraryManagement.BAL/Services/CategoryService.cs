using Shared.DTO.CategoryDTOs;
using DAL.Models;
using DAL.Interfaces;
using BAL.IServices;
using AutoMapper;
using BAL.Exceptions;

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
                throw new NotFoundException("Not Found");

            return _mapper.Map<CategoryDto>(category);
        }

        public async Task Add(CreateCategoryDTOs dto)
        {
            var categories = await _unitOfWork.Repository<ICategoryRepository>().GetAllAsync();

            var exists = categories.Any(c => c.CategoryName.Equals(dto.CategoryName, StringComparison.OrdinalIgnoreCase));

            if (exists)
            {
                throw new ConflictException($"The category '{dto.CategoryName}' already exists.");
            }
            Category category=_mapper.Map<Category>(dto);

            await _unitOfWork.Repository<ICategoryRepository>().Add(category);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task Update(UpdateCategoryDTOs dto)
        {
            var category =await _unitOfWork.Repository<ICategoryRepository>().GetByIdAsync(dto.CategoryId);
            if (category == null)
                throw new NotFoundException("Not Found");

            _mapper.Map(dto, category);

            _unitOfWork.Repository<ICategoryRepository>().Update(category);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task Delete(int id)
        {
            var category =await _unitOfWork.Repository<ICategoryRepository>().GetByIdAsync(id);

            if (category == null)
                throw new NotFoundException("Not Found");

            _unitOfWork.Repository<ICategoryRepository>().Delete(category);
            await _unitOfWork.SaveChangesAsync();
        }
    }
}
