using Mediator.Core.Requests;

namespace Mediator.Comparison.Tests.TestData;

public sealed record NoHandlerRequest : IRequest<int>;