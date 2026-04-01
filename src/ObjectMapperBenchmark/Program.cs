using BenchmarkDotNet.Running;
using ObjectMapperBenchmark.Benchmarks;

BenchmarkRunner.Run<SimpleMapBenchmark>();
BenchmarkRunner.Run<CollectionMapBenchmark>();
BenchmarkRunner.Run<NestedMapBenchmark>();
