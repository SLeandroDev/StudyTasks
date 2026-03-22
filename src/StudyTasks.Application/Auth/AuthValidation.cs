namespace StudyTasks.Application.Auth;

public static class AuthValidation
{
    public static void ValidateRegister(RegisterRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            throw new Common.AppValidationException("Name is required.");

        if (string.IsNullOrWhiteSpace(request.Email))
            throw new Common.AppValidationException("Email is required.");

        if (string.IsNullOrWhiteSpace(request.Password))
            throw new Common.AppValidationException("Password is required.");
    }

    public static void ValidateLogin(LoginRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Email))
            throw new Common.AppValidationException("Email is required.");

        if (string.IsNullOrWhiteSpace(request.Password))
            throw new Common.AppValidationException("Password is required.");
    }
}
