using MechanicShop.Domain.Common.Results;

namespace MechanicShop.Domain.RepairTasks.Parts;

public static class RepairTaskPartErrors
{
    public static readonly Error PartRequired = Error.Validation(
        "RepairTaskPart.Part.Required",
        "A valid part is required.");

    public static readonly Error RepairTaskIdRequired = Error.Validation(
        "RepairTaskPart.RepairTaskId.Required",
        "A valid repair task ID is required.");

    public static readonly Error QuantityInvalid = Error.Validation(
        "RepairTaskPart.Quantity.Invalid",
        "Quantity must be between 1 and 100.");
}