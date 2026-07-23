using AutoMapper;
using BAL.IServices;
using DAL.Interfaces;
using DAL.Models;
using Shared.DTO.AuthDTOs;
using Shared.Helpers;
using Shared.Results;

namespace BAL.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUnitOfWork _unitOfWork;

        private readonly IJwtTokenGenerator _jwtTokenGenerator;

        public AuthService(
            IUnitOfWork unitOfWork,
            IJwtTokenGenerator jwtTokenGenerator)
        {
            _unitOfWork = unitOfWork;
            _jwtTokenGenerator = jwtTokenGenerator;
        }

        public async Task<Result> Register(RegisterUserDTO dto)
        {
           
            var existingUser = await _unitOfWork.Repository<IUserRepository>().GetByNameAsync(dto.UserName);

            if (existingUser != null)
            {
                return Result.Failure(new Error("User.AlreadyExists","AlreadyExists"));
            }

          
            var existingEmail = await _unitOfWork.Repository<IUserRepository>().GetByEmailAsync(dto.Email);

            if (existingEmail != null)
            {
                return Result.Failure(new Error("User.AlreadyExists", "AlreadyExists"));
            }
            PasswordHasher.CreatePasswordHash(
                dto.Password,
                out byte[] passwordHash,
                out byte[] passwordSalt);

                        User user = User.Create(
                dto.UserName,
                dto.Email,
                passwordHash,
                passwordSalt,
                dto.Role);

            
            await _unitOfWork
                .Repository<IUserRepository>()
                .Add(user);

            await _unitOfWork.SaveChangesAsync();

            return Result.Success();
        }

        public async Task<Result<string>> Login(LoginDTO dto)
        {
            var user = await _unitOfWork
                .Repository<IUserRepository>()
                .GetByNameAsync(dto.Username);

            if (user == null)
            {
                return Result<string>.Failure(
                    new Error("User.InvalidCredentials",
                    "Invalid username or password."));
            }

            bool isPasswordValid = PasswordHasher.VerifyPasswordHash(
                dto.Password,
                user.PasswordHash,
                user.PasswordSalt);

            if (!isPasswordValid)
            {
                return Result<string>.Failure(
                    new Error("User.InvalidCredentials",
                    "Invalid username or password."));
            }

            string token = _jwtTokenGenerator.GenerateToken(user);

            return Result<string>.Success(token);
        }
    }
}