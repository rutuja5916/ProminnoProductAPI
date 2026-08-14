using ProminnoProductAPI.Business.DTOs.Auth;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProminnoProductAPI.Business.Interfaces
{
    public interface IAuthService
    {
        Task<LoginResponseDto> AdminLoginAsync(LoginRequestDto request);

        Task<LoginResponseDto> SellerLoginAsync(LoginRequestDto request);
    }
}
