using Crudwithdtooperation.DTO;
using Crudwithdtooperation.Service.IService;

namespace Crudwithdtooperation.Service
{
    public class StudentService : IStudentService
    {
        public Task<StudentCreateDto> Create(StudentReadDto student)
        {
            throw new NotImplementedException();
        }

        public Task<bool> Delete(int id)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<StudentReadDto>> Get(int id)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<StudentReadDto>> GetAll()
        {
            throw new NotImplementedException();
        }

        public Task<StudentUpdateDto> Update(int id, StudentUpdateDto student)
        {
            throw new NotImplementedException();
        }
    }
}
