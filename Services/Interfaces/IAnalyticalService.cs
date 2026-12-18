using GymSystem.ViewModels;

namespace GymSystem.Services.Interfaces
{
    public interface IAnalyticalService
    {
        Task<AnalyticsViewModel> GetAnalyticalDataAsync(CancellationToken ct = default);
    }
}
