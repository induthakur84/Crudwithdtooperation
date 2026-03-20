using AutoMapper;
using Crudwithdtooperation.DTO;
using Crudwithdtooperation.Model;
using Crudwithdtooperation.Service.IService;
using Microsoft.EntityFrameworkCore;

namespace Crudwithdtooperation.Service
{

    // here we can implement encapsulation
    public class StudentService : IStudentService
    {

        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;


        public StudentService(ApplicationDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        //StudentCreateDto this is our request that we get from the swagger ui

        //StudentReadDto response we can get adding new student


        public async Task<StudentReadDto> Create(StudentCreateDto studentCreateDto)
        {
            var student = _mapper.Map<Student>(studentCreateDto);
            await _context.Students.AddAsync(student);
            await _context.SaveChangesAsync();
            return _mapper.Map<StudentReadDto>(student);
        }

        public async Task<bool> Delete(int id)
        {
            var student= await _context.Students.FindAsync(id);
            //ProductDescription

            //productDescription

            if (student == null)
            {
                return false;

            }
             _context.Students.Remove(student);
            await _context.SaveChangesAsync();
            return true;
        }

        //Encapsulation means wrapping data and method together signle unit.


        //here we can all the business logic

        public async Task<StudentReadDto> GetById(int id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student == null)
            {
                return null;
            }
            return _mapper.Map<StudentReadDto>(student);
        }

        public async Task<IEnumerable<StudentReadDto>> GetAll()
        {
            var students = await _context.Students.ToListAsync();
            return _mapper.Map<IEnumerable<StudentReadDto>>(students);

        }

        public async Task<StudentReadDto> Update(int id, StudentUpdateDto studentUpdateDto)
        {
            var student = await _context.Students.FindAsync(id);
            if (student == null)
            {
                return null;
            }
            _mapper.Map(studentUpdateDto, student);
            _context.Students.Update(student);
            await _context.SaveChangesAsync();
           return _mapper.Map<StudentReadDto>(student);
        }
    }
}
