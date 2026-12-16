namespace API.Contracts.Authentication;

public record VerifyResetPasswordOtpRequest(
    string Email,
    string Code
);
