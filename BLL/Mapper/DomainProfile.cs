using AutoMapper;
using BLL.DTO.Courses;
using BLL.DTO.Students;
using BLL.Model_VM;
using BLL.Model_VM.Students;
using DAL.Entities;


namespace Sempa.BLL.Mapper
{
    public class DomainProfile:Profile
    {
        public DomainProfile()
        {
            CreateMap<Student, AddStudentVM>().ReverseMap();
            CreateMap<Student, EditStudentVM>().ReverseMap();
            CreateMap<ViewStudentVM, Student>().ReverseMap().ForMember(des => des.CourseName, opt => opt.MapFrom(src => src.Course.Name));
            CreateMap<Course, AddCoursetVM>().ReverseMap();
            CreateMap<Course,  EditCoursetVM>().ReverseMap();
            CreateMap<Course, ViewCoursetVM>().ReverseMap();
        }
    }
}
