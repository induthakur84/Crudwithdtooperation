using Crudwithdtooperation.DTO;

namespace Crudwithdtooperation.Service.IService
{
    public interface IStudentService
    {

        Task<IEnumerable<StudentReadDto>> GetAll();
        Task<StudentReadDto> GetById(int id);
        Task<StudentReadDto> Create(StudentCreateDto studentCreateDto);
        Task<StudentReadDto> Update(int id, StudentUpdateDto studentUpdateDto);
        Task<bool> Delete(int id);
    }
}
