using BLL.Response;
using BLL.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace BLL.Services.Implementations
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly SignInManager<IdentityUser> _signInManager;
        private readonly IJWTHandlerService _jwtHandler;

        public AuthService(
            UserManager<IdentityUser> userManager,
            SignInManager<IdentityUser> signInManager,
            IJWTHandlerService jwtHandler)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _jwtHandler = jwtHandler;
        }

        public async Task<Response<string>> Login(LoginRequest model)
        {

            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user == null)
                return new Response<string>(null, "Invalid email or password", true);

            var result = await _signInManager.CheckPasswordSignInAsync(user, model.Password, false);
            if (!result.Succeeded)
                return new Response<string>(null, "Invalid email or password", true);

            var roles = await _userManager.GetRolesAsync(user);
            if(roles.Count > 0)
            {
                var token = _jwtHandler.GenerateToken(roles);
                return new Response<string>(token, null, false);
            }
            return new Response<string>(null, "Unauthorized member", true);


        }
    }
}
