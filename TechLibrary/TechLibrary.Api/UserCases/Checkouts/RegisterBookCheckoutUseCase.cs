using System.ComponentModel.DataAnnotations;
using TechLibrary.Api.Domain.Entities;
using TechLibrary.Api.Infraestruture.DataAccess;
using TechLibrary.Api.Services.LoggedUser;
using TechLibrary.Exception;

namespace TechLibrary.Api.UserCases.Checkouts;

public class RegisterBookCheckoutUseCase
{
    private const int MAX_DAYS = 7;
    private readonly LoggedUserService _loggedUser;
    public RegisterBookCheckoutUseCase(LoggedUserService loggedUser)
    {
        _loggedUser = loggedUser;
    }
    public void Execute(Guid bookId)
    {
        var dbContext = new TechLibraryDBContent();

        Validate(dbContext, bookId);

        var user = _loggedUser.UserLogged(dbContext);

        var entity = new Domain.Entities.Checkout
        {
            UserId = user.Id,
            BookId = bookId,
            ExpectedReturnDate = DateTime.UtcNow.AddDays(MAX_DAYS),
        };

        dbContext.Checkouts.Add(entity);

        dbContext.SaveChanges();
    }

    private void Validate(TechLibraryDBContent dbContext, Guid bookId)
    {
        var book = dbContext.Books.FirstOrDefault(book => book.Id == bookId);

        if (book is null)
            throw new NotFoundException("Livro não encontrado.");

        var amountBookNotReturned = dbContext
            .Checkouts
            .Count(checkout => checkout.BookId == bookId && checkout.ReturnedDate == null);

        if (amountBookNotReturned == book.Amouth)
            throw new ConflictException("O livro não está disponível para empréstimo.");
    }
}
