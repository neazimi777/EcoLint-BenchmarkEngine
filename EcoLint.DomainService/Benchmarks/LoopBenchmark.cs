using EcoLint.Domain.Interface;
using EcoLint.DomainService.Interface;
using System;
using System.Collections.Generic;

namespace EcoLint.DomainService.Benchmarks
{
    public class LoopBenchmark : IBenchmark
    {
        private List<int> _data;
        public string Name => "Imperative For-Loop";
        public int InputSize => 10000000; 

        public void Setup()
        {
            var rand = new Random(42);
            _data = new List<int>(InputSize);
            for (int i = 0; i < InputSize; i++)
            {
                _data.Add(rand.Next(1, 100));
            }
        }

        public void Execute()
        {
            long sum = 0;
            int count = _data.Count;
            for (int i = 0; i < count; i++)
            {
                int item = _data[i];
                if (item % 2 == 0)
                {
                    sum += item;
                }
            }
        }

        public void Cleanup()
        {
            _data?.Clear();
            _data = null;
        }
    }
}