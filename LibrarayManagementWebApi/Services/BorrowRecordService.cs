using LibrarayManagementWebApi.DTOs.BorrowBooksDTOs;
using LibrarayManagementWebApi.Interfaces;
using LibrarayManagementWebApi.Models;
using LibrarayManagementWebApi.Interfaces.IServices;

namespace LibrarayManagementWebApi.Services
{
    public class BorrowRecordService : IBorrowBookService
    {
        protected readonly IUnitOfWork _unitOfWork;

        public BorrowRecordService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public IEnumerable<BorrowBook> GetAll()
        {
            var records = _unitOfWork.Repository<IBorrowRecordRepository>().GetAll();

            return records.Select(r => new BorrowBook
            {
                
                BookId = r.BookId,
                memberId = r.MemberId,
                BorrowDate = r.BorrowDate,
                ReturnDate = r.ReturnDate
            });
        }

        public BorrowBook? GetById(int id)
        {
            var record = _unitOfWork.Repository<IBorrowRecordRepository>().GetById(id);

            if (record == null)
                return null;

            return new BorrowBook
            {
               
                BookId = record.BookId,
                BorrowDate = record.BorrowDate,
                ReturnDate = record.ReturnDate
            };
        }

        public void Add(CreateBorrowBookDTOs dto)
        {
            var record = new BorrowRecord
            {
                BookId = dto.BookId,
                MemberId = dto.MemberId,
                BorrowDate = dto.BorrowDate,
                ReturnDate = dto.ReturnDate
            };

            _unitOfWork.Repository<IBorrowRecordRepository>().Add(record);
            _unitOfWork.SaveChanges();
        }

        public void Update(UpdateBorrowBookDTOs dto)
        {
            var record = _unitOfWork.Repository<IBorrowRecordRepository>().GetById(dto.BorrowRecordId);

            if (record == null)
                return;

            record.BookId = dto.BookId;
            record.MemberId = dto.MemberId;
            record.BorrowDate = dto.BorrowDate;
            record.ReturnDate = dto.ReturnDate;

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
