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

        public IEnumerable<CategoryDto> GetAll()
        {
            var categories = _unitOfWork.Repository<ICategoryRepository>().GetAll();

            return _mapper.Map<IEnumerable<CategoryDto>>(categories);
        }

        public CategoryDto? GetById(int id)
        {
            var category = _unitOfWork.Repository<ICategoryRepository>().GetById(id);

            if (category == null)
                return null;

            return _mapper.Map<CategoryDto>(category);
        }

        public void Add(CreateCategoryDTOs dto)
        {
            Category category=_mapper.Map<Category>(dto);

            _unitOfWork.Repository<ICategoryRepository>().Add(category);
            _unitOfWork.SaveChanges();
        }

        public void Update(UpdateCategoryDTOs dto)
        {
            var category = _unitOfWork.Repository<ICategoryRepository>().GetById(dto.CategoryId);
            if (category == null)
                return;

            _mapper.Map(dto, category);

            _unitOfWork.Repository<ICategoryRepository>().Update(category);
            _unitOfWork.SaveChanges();
        }

        public void Delete(int id)
        {
            var category = _unitOfWork.Repository<ICategoryRepository>().GetById(id);

            if (category == null)
                return;

            _unitOfWork.Repository<ICategoryRepository>().Delete(category);
            _unitOfWork.SaveChanges();
        }
    }
}
