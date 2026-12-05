using Mediator.Core.Requests;

namespace Mediator.Comparison.Tests.TestData;

public sealed record PingRequest(int Value) : IRequest<int>;