using Mediator.Core.Requests;

namespace Mediator.TypedEntry.Tests.TestData;

public sealed record NoHandlerRequest : IRequest<int>;