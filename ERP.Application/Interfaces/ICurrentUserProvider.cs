namespace ERP.Application.Interfaces;

public interface ICurrentUserProvider
{
    string? UserId { get; }
}
