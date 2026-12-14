using GymSystem.ViewModels.Session;

namespace GymSystem.Services.Interfaces
{
    public interface ISessionSercvice
    {
        Task<SessionViewModel> GetAllSessionsAsync(CancellationToken ct = default);
    }
}
