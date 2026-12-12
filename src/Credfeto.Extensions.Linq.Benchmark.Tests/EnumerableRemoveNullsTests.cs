using System.Threading.Tasks;
using BenchmarkDotNet.Loggers;
using BenchmarkDotNet.Reports;
using Credfeto.Extensions.Linq.Benchmark.Tests.Bench;
using FunFair.Test.Common;
using Xunit;

namespace Credfeto.Extensions.Linq.Benchmark.Tests;

public sealed class EnumerableRemoveNullsTests : LoggingTestBase
{
    public EnumerableRemoveNullsTests(ITestOutputHelper output)
        : base(output) { }

    [Fact]
    public async Task Run_BenchmarksAsync()
    {
        (Summary _, AccumulationLogger logger) = await BenchmarkAsync<EnumerableRemoveNullsBenchmark>(
            this.CancellationToken()
        );

        this.Output.WriteLine(logger.GetLog());
    }
}
