using Mediator.Core.Requests;

namespace Mediator.TypedEntry.Tests.TestData;

public sealed record PingRequest(int Value) : IRequest<int>;