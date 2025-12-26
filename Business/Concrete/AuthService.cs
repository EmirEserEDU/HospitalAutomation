using Azure;
using Business.Abstract;
using Core.Utilities.Mapping;
using DataAccess.Abstract;
using Entities.Data;
using Entities.Dtos.Auth;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Concrete
{
    public class AuthService : IAuthService
    {
        private readonly IUserDal _userDal;
        private readonly IMappingService _mapperService;

        public AuthService(
            IUserDal userDal,
            IMappingService mapperService
            )
        {
            _userDal = userDal;
            _mapperService = mapperService;
        }

        public async Task<LoginResponseDto> LoginAsync(LoginRequestDto loginRequest)
        {
            var user = await _userDal.GetAsync(
                    u => u.Username == loginRequest.UserName && u.Password == loginRequest.Password
                );

            var responseDto = CreateLoginResponseDto(user);

            return responseDto;
        }

        public async Task<RegisterResponseDto> RegisterAsync(User user)
        {
            var addedUser = await _userDal.AddAsync(user);

            bool success = addedUser != null;

            var responseDto = new RegisterResponseDto
            {
                Success = success
            };

            if (success)
            {
                responseDto.Message = "Kayıt başarılı";
            }
            else
            {
                responseDto.Message = "Kayıt başarısız";
            }

            return responseDto;
        }

        private LoginResponseDto CreateLoginResponseDto(User user)
        {
            bool success = user != null;

            var responseDto = new LoginResponseDto
            {
                Success = success
            };

            if(success)
            {
                var userInfoDto = _mapperService.Map<User, UserInfoDto>(user);
                responseDto.User = userInfoDto;
                responseDto.Message = "Giriş başarılı";
            }

            else {
                responseDto.Message = "Kullanıcı adı veya şifre hatalı";
            }

            return responseDto;
        }
    }
}
