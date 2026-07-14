using AutoMapper;
using DAL.Models;
using Shared.DTO.BorrowBooksDTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace BAL.Mappings
{
    public class BorrowBookProfile:Profile
    {
        public BorrowBookProfile()
        {
            CreateMap<BorrowRecord, BorrowBook>();
            CreateMap<CreateBorrowBookDTOs, BorrowRecord>();
            CreateMap<BorrowRecord, UpdateBorrowBookDTOs>();


        }
    }
}
