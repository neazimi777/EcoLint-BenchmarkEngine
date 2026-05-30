namespace EcoLint.Domain.Interface
{
    public interface IPowerMeter : IDisposable
    {
        void StartListening();
        double GetCurrentPowerWatts();
    }
}
