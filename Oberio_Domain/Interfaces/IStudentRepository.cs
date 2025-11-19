using Oberio.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Oberio.Domain.Interfaces
{
    public interface IStudentRepository
    {
        Task<List<StudentId>> GetAllAsync();
        Task AddOrUpdateAsync(StudentId student);
        Task DeleteAsync(string studentId);
    }

}
