using DevSecOpsDashboard.API.DTOs;
using DevSecOpsDashboard.API.Models;

namespace DevSecOpsDashboard.API.Services
{
    public interface IAuthService
    {
        Task<AuthResponse> RegisterAsync(RegisterRequest request);
        Task<AuthResponse> LoginAsync(LoginRequest request);
        string GenerateJwtToken(User user);
    }
}