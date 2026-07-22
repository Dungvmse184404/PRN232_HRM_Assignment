namespace HRM.Assignment.Prediction.Application.Common.Abstractions;

public interface ICurrentUser
{
    Guid? UserId { get; }
    bool IsInRole(string role);
}
