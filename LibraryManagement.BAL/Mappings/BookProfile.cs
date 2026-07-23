using System;
using System.Collections.Generic;
using System.Text;
using AutoMapper;
using DAL.Models;
using Shared.DTO.BookDTOs;
using DAL.Models; // Your domain models namespace


namespace BAL.Mappings
{
    public class Bookprofile:Profile
    {

        public Bookprofile()
        {
            CreateMap<Book, BookDto>();
            CreateMap<CreateBookDTOs, Book>();
            CreateMap<Book, UpdateBookDTOs>().ReverseMap();



        }


    }
}
