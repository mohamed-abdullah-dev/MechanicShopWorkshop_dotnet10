using MechanicShop.Domain.Common.Results;

namespace MechanicShop.Domain.Parts;

public static class PartErrors // the class is static because we don't want to create an instance of it, we just want to use it as a container for the errors
{

    // Q: what is the diffrence between this two ways: answer: https://chatgpt.com/s/t_6aac94c95fc08191b6c8bb563064e46e
    // 1:
    //     public static readonly Error NameRequired =
    //     Error.Validation("Part.Name.Required", "Part name is required.");

    // 2:
    //     public static Error NameRequired => Error.Validation(
    //         "Part.Name.Required",
    //         "Part name is required.");

    public static readonly Error MaxStockExceeded = Error.Validation(
        "Part.Stock.MaxExceeded",
        "Part stock quantity cannot exceed 1000.");
    public static readonly Error NameRequired = Error.Validation(
        "Part.Name.Required",
        "Part name is required.");

    public static readonly Error CostInvalid = Error.Validation(
        "Part.Cost.Invalid",
        "Part cost must be between 1 and 10,000.");

    public static readonly Error StockQuantityInvalid = Error.Validation(
        "Part.StockQuantity.Invalid",
        "Part stock quantity must be greater than or equal to 0.");

    public static readonly Error ReorderThresholdInvalid = Error.Validation(
        "Part.ReorderThreshold.Invalid",
        "Part reorder threshold must be greater than or equal to 0.");

    public static readonly Error InsufficientStock = Error.Conflict(
        "Part.Stock.Insufficient",
        "Not enough stock available for this part.");

    public static readonly Error StockDeductionQuantityInvalid = Error.Validation(
        "Part.StockDeductionQuantity.Invalid",
        "Stock deduction quantity must be greater than 0.");

    public static readonly Error RestockQuantityInvalid = Error.Validation(
        "Part.RestockQuantity.Invalid",
        "Restock quantity must be greater than 0.");
    public static readonly Error IdRequired = Error.Validation(
        "Part.Id.Required",
        "A valid part ID is required.");
    public static readonly Error PartInUse = Error.Conflict(
        "Part.InUse",
        "Cannot delete part because it is used in one or more repair tasks.");
    public static readonly Error NameLengthInvalid = Error.Validation(
        "Part.Name.LengthInvalid",
        "Part name must be between 2 and 100 characters.");

    public static readonly Error ReorderThresholdExceedsCapacity = Error.Validation(
        "Part.ReorderThreshold.ExceedsCapacity",
        "Reorder threshold cannot exceed the maximum stock capacity.");
    public static readonly Error NameAlreadyExists = Error.Conflict(
        "Part.Name.AlreadyExists",
        "A part with this name already exists.");
}