namespace EcoLint.Core.Interface
{
    public interface IBenchmark
    {
        string Name { get; }
        void Setup();   // کارهایی مثل ساختن لیست اولیه
        void Execute(); // کدی که باید اندازه گرفته شود (LINQ یا Loop)
        void Cleanup(); // پاکسازی رم
    }
}
