using BenchmarkDotNet.Running;

namespace Izi.FluentData.Transformer.Benchmarks;

public static class Program
{
    public static void Main(string[] args) => BenchmarkSwitcher.FromAssembly(typeof(Program).Assembly).Run(args);
}
