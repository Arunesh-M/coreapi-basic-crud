using AutoMapper;
using EmployeeAdminPortal.Models.Dto;
using EmployeeAdminPortal.Models.Entities;

namespace EmployeeAdminPortal.Common
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Employee, AddEmployeeDto>().ReverseMap();
            CreateMap<Employee, UpdateEmployeeDto>().ReverseMap();
        }
        //Source,Dest
    }
}
