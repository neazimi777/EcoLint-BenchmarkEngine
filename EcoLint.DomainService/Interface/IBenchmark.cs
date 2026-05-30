using EcoLint.Domain;

namespace EcoLint.DomainService.Interface
{
    public interface IBenchmark
    {
        int InputSize { get; }
        string Name { get; }
        void Setup();
        void Execute();
        void Cleanup();
    }
}