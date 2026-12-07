using Mediator.Core.Requests;

namespace Mediator.Comparison.Tests.TestData;

public sealed record OtherRequest(int Value) : IRequest<int>;