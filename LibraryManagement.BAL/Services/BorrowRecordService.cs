using AutoMapper;
using BAL.IServices;
using DAL.Interfaces;
using DAL.Models;
using DAL.Repositories;
using Shared.DTO.BorrowBooksDTOs;

namespace BAL.Services
{
    public class BorrowRecordService : IBorrowBookService
    {private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        public BorrowRecordService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _mapper = mapper;
            _unitOfWork = unitOfWork;
        }

        public IEnumerable<BorrowBook> GetAll()
        {
            var records = _unitOfWork.Repository<IBorrowRecordRepository>().GetAll();

            return _mapper.Map<IEnumerable<BorrowBook>>(records);
        }

        public BorrowBook? GetById(int id)
        {
            var record = _unitOfWork.Repository<IBorrowRecordRepository>().GetById(id);

            if (record == null)
                return null;

            return _mapper.Map<BorrowBook>(record);
        }

        public void Add(CreateBorrowBookDTOs dto)
        {
            BorrowRecord record=_mapper.Map<BorrowRecord>(dto);

            _unitOfWork.Repository<IBorrowRecordRepository>().Add(record);
            _unitOfWork.SaveChanges();
        }

        public void Update(UpdateBorrowBookDTOs dto)
        {
            var record = _unitOfWork.Repository<IBorrowRecordRepository>().GetById(dto.BorrowRecordId);

            if (record == null)
                return;
            _mapper.Map(dto, record);

            _unitOfWork.Repository<IBorrowRecordRepository>().Update(record);
            _unitOfWork.SaveChanges();
        }

        public void Delete(int id)
        {
            var record = _unitOfWork.Repository<IBorrowRecordRepository>()  .GetById(id);

            if (record == null)
                return;

            _unitOfWork.Repository<IBorrowRecordRepository>().Delete(record);
            _unitOfWork.SaveChanges();
        }
    }
}
