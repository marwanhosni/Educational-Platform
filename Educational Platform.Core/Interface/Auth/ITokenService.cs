using Educational_Platform.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Educational_Platform.Core.Interface;

public interface ITokenService
{
    Task<string> CreateAccessTokenAsync(ApplicationUser user);
    string GenerateRefreshToken();
    string HashToken(string token);
}
