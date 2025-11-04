using System.Net;

namespace TechLibrary.Exception
{
    public class ErrorOnValidateException : TechLibraryException
    {
        private readonly List<string> _errors;
        public ErrorOnValidateException(List<string> errorMessages) : base(string.Empty)
        {
            _errors = errorMessages;
        }
        public override List<string> GetErrorMessages()
        {
            return _errors;
        }

        public override HttpStatusCode GetStatusCode()
        {
            return HttpStatusCode.BadRequest;
        }
    }
}
