using Condo.BuildingBlocks.Domain.Abstractions;
using Condo.BuildingBlocks.Domain.Exceptions;

namespace Condo.Modules.Property.Domain.Buildings;

public sealed class Building : AggregateRoot
{
    private readonly List<PropertyUnits.PropertyUnit> _units = [];
    private Building() { }
    private Building(Guid id, string name, string buildingCode, string? addressLine)
    {
        Id = id; Name = name; BuildingCode = buildingCode; AddressLine = addressLine; SetupState = BuildingSetupState.Draft; CreatedAtUtc = DateTime.UtcNow;
    }
    public string Name { get; private set; } = string.Empty;
    public string BuildingCode { get; private set; } = string.Empty;
    public string? AddressLine { get; private set; }
    public BuildingSetupState SetupState { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }
    public IReadOnlyCollection<PropertyUnits.PropertyUnit> Units => _units.AsReadOnly();
    public static Building Create(string name, string buildingCode, string? addressLine = null)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new DomainRuleViolationException("Building name is required.");
        if (string.IsNullOrWhiteSpace(buildingCode)) throw new DomainRuleViolationException("Building code is required.");
        return new Building(Guid.NewGuid(), name.Trim(), buildingCode.Trim().ToUpperInvariant(), addressLine?.Trim());
    }
    public void Rename(string name)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new DomainRuleViolationException("Building name is required.");
        Name = name.Trim();
    }

    public void ChangeBuildingCode(string buildingCode)
    {
        if (string.IsNullOrWhiteSpace(buildingCode)) throw new DomainRuleViolationException("Building code is required.");
        BuildingCode = buildingCode.Trim().ToUpperInvariant();
    }

    public void SetAddress(string? addressLine) => AddressLine = addressLine?.Trim();
    public void MarkSetupInProgress() => SetupState = BuildingSetupState.InProgress;
    public void MarkSetupCompleted() => SetupState = BuildingSetupState.Completed;

    public void Update(string name, string buildingCode, string? addressLine, string? setupState)
    {
        Rename(name);
        ChangeBuildingCode(buildingCode);
        SetAddress(addressLine);

        if (!string.IsNullOrWhiteSpace(setupState) && Enum.TryParse<BuildingSetupState>(setupState, true, out var parsedState))
        {
            SetupState = parsedState;
        }
    }
}
