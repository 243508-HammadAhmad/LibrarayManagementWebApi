using Shared.DTO.AuthDTOs;

using Shared.Results;

namespace BAL.IServices
{
    public interface IAuthService
    {
        Task<Result> Register(RegisterUserDTO dto);

        Task<Result<string>> Login(LoginDTO dto);
    }
}