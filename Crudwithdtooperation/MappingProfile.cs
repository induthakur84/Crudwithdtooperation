using AutoMapper;
using Crudwithdtooperation.DTO;
using Crudwithdtooperation.Model;

namespace Crudwithdtooperation
{
    public class MappingProfile :Profile
    {

        public MappingProfile() {


            ///we can get data from domain model(Student)   --- in the response to swagger ui we StudentReadDto



            //Student mapping

            //Getall domain - studentreaddto


           // CreateMap<Student, StudentReadDto>().ReverseMap();

            CreateMap<Student, StudentReadDto>()
                 .ForMember(dest => dest.StudentName,
                           opt => opt.MapFrom(src => src.Name))
                   .ForMember(dest => dest.StudentEmail,
                           opt => opt.MapFrom(src => src.Email))
 ;


            ///Create Student
            ///
            /// that time we can get data from StudentCreateDto --- we can save in domain student table
            /// 
            /// 
            ///


            CreateMap<StudentCreateDto, Student>();


            //update student we can get studentupdate dto -- save in our domain table that is student
            CreateMap<StudentUpdateDto, Student>();

        
        }
    }
}
