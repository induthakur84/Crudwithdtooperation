using Crudwithdtooperation.DTO;

namespace Crudwithdtooperation.Service.IService
{
    public interface IStudentService
    {

        Task<IEnumerable<StudentReadDto>> GetAll();
        Task<IEnumerable<StudentReadDto>> Get(int id);
        Task<StudentCreateDto> Create(StudentReadDto student);
        Task<StudentUpdateDto> Update(int id, StudentUpdateDto student);
        Task<bool> Delete(int id);
    }
}
