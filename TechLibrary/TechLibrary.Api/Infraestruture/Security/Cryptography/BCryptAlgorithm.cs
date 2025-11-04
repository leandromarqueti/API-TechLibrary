using TechLibrary.Api.Domain.Entities;

namespace TechLibrary.Api.Infraestruture.Security.Cryptography;

public class BCryptAlgorithm
{
    public string HashPassword(string password)
    {
        return BCrypt.Net.BCrypt.HashPassword(password);
    }

    public bool Verify(string password, User user)
    {
        return BCrypt.Net.BCrypt.Verify(password, user.Password);
    }
}
