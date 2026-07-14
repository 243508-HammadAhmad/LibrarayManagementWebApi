using System;
using System.Collections.Generic;
using System.Text;
using AutoMapper;
using DAL.Models;
using Shared.DTO.CategoryDTOs;

namespace BAL.Mappings
{
    public class CategoryProfile:Profile
    {

        public CategoryProfile() { 
        CreateMap<Category,CategoryDto>();
            CreateMap<CreateCategoryDTOs, Category>();
            CreateMap<Category, UpdateCategoryDTOs>();

        }


    }
}
