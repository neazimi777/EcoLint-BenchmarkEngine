using EcoLint.Domain.Interface;
using EcoLint.DomainService.Interface;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EcoLint.DomainService.Benchmarks
{
    public class LinqBenchmark : IBenchmark
    {
        private List<int> _data;
        public string Name => "LINQ Pipeline (Where + Sum)";
        public int InputSize => 10000000; 

        public void Setup()
        {
            var rand = new Random(42);
            _data = Enumerable.Range(1, InputSize).Select(_ => rand.Next(1, 100)).ToList();
        }

        public void Execute()
        {
            long sum = _data.Where(x => x % 2 == 0).Sum(x => (long)x);
        }

        public void Cleanup()
        {
            _data?.Clear();
            _data = null;
        }
    }
}