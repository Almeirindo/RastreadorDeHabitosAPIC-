using HabitTracker.Api.Models;
namespace HabitTracker.Api.Services;

public interface ITokenService
{
    string GenerateToken(User user);
}