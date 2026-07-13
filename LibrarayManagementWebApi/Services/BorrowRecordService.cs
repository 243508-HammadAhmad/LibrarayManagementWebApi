using LibrarayManagementWebApi.Interfaces.IServices;
using LibrarayManagementWebApi.DTOs.BorrowBooksDTOs;
using LibrarayManagementWebApi.Interfaces;
using LibrarayManagementWebApi.Models;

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
            var records = _unitOfWork.BorrowRecord.GetAll();

            return records.Select(r => new BorrowBook
            {
                BorrowId = r.BorrowId,
                BookId = r.BookId,
                BorrowDate = r.BorrowDate,
                ReturnDate = r.ReturnDate
            });
        }

        public BorrowBook? GetById(int id)
        {
            var record = _unitOfWork.BorrowRecord.GetById(id);

            if (record == null)
                return null;

            return new BorrowBook
            {
                BorrowId = record.BorrowId,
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

            _unitOfWork.BorrowRecord.Add(record);
            _unitOfWork.SaveChanges();
        }

        public void Update(UpdateBorrowBookDTOs dto)
        {
            var record = _unitOfWork.BorrowRecord.GetById(dto.BorrowRecordId);

            if (record == null)
                return;

            record.BookId = dto.BookId;
            record.MemberId = dto.MemberId;
            record.BorrowDate = dto.BorrowDate;
            record.ReturnDate = dto.ReturnDate;

            _unitOfWork.BorrowRecord.Update(record);
            _unitOfWork.SaveChanges();
        }

        public void Delete(int id)
        {
            var record = _unitOfWork.BorrowRecord.GetById(id);

            if (record == null)
                return;

            _unitOfWork.BorrowRecord.Delete(record);
            _unitOfWork.SaveChanges();
        }
    }
}
