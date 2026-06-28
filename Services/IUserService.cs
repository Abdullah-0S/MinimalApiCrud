
using UserAuth.DTOs;

namespace UserAuth.Services
{
    public interface IUserService
    {
        Task<IResult> GetAll();
        Task<IResult> GetById(int id);
        Task<IResult> Create(RequestUser req);
        Task<IResult> Update(int id, UpdateUser req);
        Task<IResult> Delete(int id);
    }
}