using MyWebApi.DTOs;

namespace MyWebApi.Services.Interfaces
{
    public interface IUserService
    {
        Task<PagedResultDto<UserDto>> GetAll(int page, int pageSize);
    }
}
