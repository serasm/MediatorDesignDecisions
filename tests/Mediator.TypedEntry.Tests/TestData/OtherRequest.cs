using Mediator.Core.Requests;

namespace Mediator.TypedEntry.Tests.TestData;

public sealed record OtherRequest(int Value) : IRequest<int>;