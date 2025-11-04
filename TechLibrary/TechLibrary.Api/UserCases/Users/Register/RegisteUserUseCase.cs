using FluentValidation.Results;
using TechLibrary.Api.Domain.Entities;
using TechLibrary.Api.Infraestruture.DataAccess;
using TechLibrary.Api.Infraestruture.Security.Cryptography;
using TechLibrary.Api.Infraestruture.Security.Tokens.Access;
using TechLibrary.Communication.Requests;
using TechLibrary.Communication.Responses;
using TechLibrary.Exception;

namespace TechLibrary.Api.UserCases.Users.Register;

public class RegisteUserUseCase
{
    public ResponseRegisteredUserJson Execute(RequestUserJson request)
    {
        var dbContext = new TechLibraryDBContent();

        Validate(request, dbContext);

        var cryptography = new BCryptAlgorithm();

        var entity = new User
        {
            Email = request.Email,
            Name = request.Name,
            Password = cryptography.HashPassword(request.Password),
        };

        dbContext.Users.Add(entity);
        dbContext.SaveChanges();

        var tokenGenerator = new JwtTokenGenerator();
        return new ResponseRegisteredUserJson
        {
            Name = entity.Name,
            AccessToken = tokenGenerator.Generate(entity)
        };
    }

    private void Validate(RequestUserJson request, TechLibraryDBContent dBContent)
    {
        var validator = new RegisterUserValidator();

        var result = validator.Validate(request);

        var ExistsUserWithEmail = dBContent.Users.Any(user => user.Email.Equals(request.Email));

        if (ExistsUserWithEmail)
            result.Errors.Add(new ValidationFailure("Email","Email já utilizado."));

        if (!result.IsValid)
        {
            var errorMessages = result.Errors.Select(error => error.ErrorMessage).ToList();
            throw new ErrorOnValidateException(errorMessages);

        }
    }
}
