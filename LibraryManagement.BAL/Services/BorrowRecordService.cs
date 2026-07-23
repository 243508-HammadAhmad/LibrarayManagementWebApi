using AutoMapper;
using BAL.Exceptions;
using BAL.IServices;
using DAL.Interfaces;
using DAL.Models;
using DAL.Repositories;
using Microsoft.Extensions.Logging;
using Shared.DTO.BorrowBooksDTOs;

namespace BAL.Services
{
    public class BorrowRecordService : IBorrowBookService
    {private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger logger;
        public BorrowRecordService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _mapper = mapper;
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<BorrowBook>> GetAllAsync()
        {
            var records = await _unitOfWork.Repository<IBorrowRecordRepository>().GetAllAsync();

            return _mapper.Map<IEnumerable<BorrowBook>>(records);
        }

        public async Task<BorrowBook?> GetByIdAsync(int id)
        {
            var record = await _unitOfWork.Repository<IBorrowRecordRepository>().GetByIdAsync(id);

            if (record == null)
                throw new NotFoundException("Not Found");

            return _mapper.Map<BorrowBook>(record);
        }

        public async Task Add(CreateBorrowBookDTOs dto)
        {
            BorrowRecord record=_mapper.Map<BorrowRecord>(dto);

            await _unitOfWork.Repository<IBorrowRecordRepository>().Add(record);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task Update(UpdateBorrowBookDTOs dto)
        {
            var record =await _unitOfWork.Repository<IBorrowRecordRepository>().GetByIdAsync(dto.BorrowRecordId);

            if (record == null)
                throw new NotFoundException("Not Found");
            _mapper.Map(dto, record);

            _unitOfWork.Repository<IBorrowRecordRepository>().Update(record);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task Delete(int id)
        {
            var record =await _unitOfWork.Repository<IBorrowRecordRepository>()  .GetByIdAsync(id);

            if (record == null)
                throw new NotFoundException("Not Found");

            _unitOfWork.Repository<IBorrowRecordRepository>().Delete(record);
            await _unitOfWork.SaveChangesAsync();
        }
    }
}
