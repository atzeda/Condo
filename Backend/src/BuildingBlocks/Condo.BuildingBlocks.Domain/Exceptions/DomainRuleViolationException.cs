namespace Condo.BuildingBlocks.Domain.Exceptions;

public sealed class DomainRuleViolationException(string message) : Exception(message);
