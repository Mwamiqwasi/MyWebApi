using MyWebApi.DTOs;

namespace MyWebApi.Services.Interfaces
{
    public interface IUserService
    {
        Task<List<UserDto>> GetAll();
    }
}
