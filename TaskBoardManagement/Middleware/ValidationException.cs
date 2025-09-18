namespace TaskBoardManagement.Middleware
{
    // For 400 Bad Request / validation errors
    public class ValidationException : Exception
    {
        public ValidationException(string message) : base(message) { }
    }
}
