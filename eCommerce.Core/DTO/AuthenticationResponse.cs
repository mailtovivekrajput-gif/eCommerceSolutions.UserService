namespace eCommerce.Core.DTO;

public record AuthenticationResponse
    (Guid? userID, string? userName, string? firstName, string? lastName, string? email, string? gender, string? token, bool? isSuccess)
{
    public AuthenticationResponse() : this(default, default, default, default, default, default, default, default)
    {
    }
}

