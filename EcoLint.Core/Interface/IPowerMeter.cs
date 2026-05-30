namespace EcoLint.Core.Interface
{
    public interface IPowerMeter : IDisposable
    {
        void StartListening();
        double GetCurrentPowerWatts();
    }
}
