using MechanicShop.Domain.Parts;
using MechanicShop.Domain.RepairTasks;
using MechanicShop.Domain.RepairTasks.Enums;
using MechanicShop.Domain.RepairTasks.Parts;
using MechanicShop.Tests.Common.RepaireTasks;
using Xunit;

namespace MechanicShop.Domain.UnitTests.RepairTasks;

public class RepairTaskTests
{
    [Fact]
    public void Create_WithValidData_ShouldSucceed()
    {
        var id = Guid.NewGuid();
        const string name = "SomeTask";
        const decimal laborCost = 100m;
        const decimal partCost = 50m;
        const int partQuantity = 1;
        const RepairDurationInMinutes estimatedDurationInMin = RepairDurationInMinutes.Min30;

        var part = PartFactory.CreatePart(cost: partCost).Value;
        var rtp = RepairTaskPart.Create(id, part, partQuantity).Value;
        List<RepairTaskPart> repairTaskParts = [rtp];

        const decimal totalCost = (partCost * partQuantity) + laborCost;

        var result = RepairTask.Create(
            id: id,
            name: name,
            laborCost: laborCost,
            estimatedDurationInMins: estimatedDurationInMin,
            repairTaskParts: repairTaskParts);

        Assert.True(result.IsSuccess);

        var task = result.Value;

        Assert.Equal(id, task.Id);
        Assert.Equal(name, task.Name);
        Assert.Equal(laborCost, task.LaborCost);
        Assert.Equal(estimatedDurationInMin, task.EstimatedDurationInMins);
        Assert.Single(task.RepairTaskParts);
        Assert.Equal(totalCost, task.TotalCost);
    }

    [Fact]
    public void Create_WithEmptyName_ShouldFail()
    {
        const string name = " ";
        var taskId = Guid.NewGuid();
        var part = PartFactory.CreatePart().Value;
        var rtp = RepairTaskPart.Create(taskId, part, 1).Value;

        var result = RepairTask.Create(
            id: taskId,
            name: name,
            laborCost: 100,
            estimatedDurationInMins: RepairDurationInMinutes.Min30,
            repairTaskParts: [rtp]);

        Assert.True(result.IsError);
        Assert.Equal(RepairTaskErrors.NameRequired.Code, result.TopError.Code);
    }

    [Fact]
    public void Create_WithInvalidLaborCost_ShouldFail()
    {
        const int laborCost = 0;
        var taskId = Guid.NewGuid();
        var part = PartFactory.CreatePart().Value;
        var rtp = RepairTaskPart.Create(taskId, part, 1).Value;

        var result = RepairTask.Create(
            id: taskId,
            name: "Brake Inspection",
            laborCost: laborCost,
            estimatedDurationInMins: RepairDurationInMinutes.Min30,
            repairTaskParts: [rtp]);

        Assert.True(result.IsError);
        Assert.Equal(RepairTaskErrors.LaborCostInvalid.Code, result.TopError.Code);
    }

    [Fact]
    public void Create_WithInvalidDuration_ShouldFail()
    {
        const RepairDurationInMinutes invalidDurationValue = (RepairDurationInMinutes)999;
        var taskId = Guid.NewGuid();
        var part = PartFactory.CreatePart().Value;
        var rtp = RepairTaskPart.Create(taskId, part, 1).Value;

        var result = RepairTask.Create(
            id: taskId,
            name: "Brake Inspection",
            laborCost: 100,
            estimatedDurationInMins: invalidDurationValue,
            repairTaskParts: [rtp]);

        Assert.True(result.IsError);
        Assert.Equal(RepairTaskErrors.DurationInvalid.Code, result.TopError.Code);
    }

    [Fact]
    public void UpsertParts_AddsNewPart_WhenNotExisting()
    {
        var task = RepairTaskFactory.CreateRepairTask().Value;
        var newPart = PartFactory.CreatePart().Value;
        var incoming = RepairTaskPart.Create(task.Id, newPart, 2).Value;

        var result = task.UpsertParts([.. task.RepairTaskParts, incoming]);

        Assert.True(result.IsSuccess);
        Assert.Contains(task.RepairTaskParts, p => p.PartId == newPart.Id);
    }

    [Fact]
    public void UpsertParts_UpdatesExistingPart_WhenExisting()
    {
        var taskId = Guid.NewGuid();
        var part = PartFactory.CreatePart(cost: 10).Value;
        var original = RepairTaskPart.Create(taskId, part, 2).Value;
        var task = RepairTaskFactory.CreateRepairTask(id: taskId, parts: [original]).Value;

        var incoming = RepairTaskPart.Create(taskId, part, 5).Value;

        var result = task.UpsertParts([incoming]);

        Assert.True(result.IsSuccess);
        var updated = task.RepairTaskParts.First(p => p.PartId == part.Id);
        Assert.Equal(5, updated.QuantityRequired);
    }

    [Fact]
    public void UpsertParts_RemovesMissingParts()
    {
        var taskId = Guid.NewGuid();
        var part1 = PartFactory.CreatePart().Value;
        var part2 = PartFactory.CreatePart().Value;
        var keep = RepairTaskPart.Create(taskId, part1, 1).Value;
        var remove = RepairTaskPart.Create(taskId, part2, 1).Value;
        var task = RepairTaskFactory.CreateRepairTask(id: taskId, parts: [keep, remove]).Value;

        var result = task.UpsertParts([keep]);

        Assert.True(result.IsSuccess);
        Assert.Single(task.RepairTaskParts);
        Assert.Equal(part1.Id, task.RepairTaskParts.First().PartId);
    }

    [Fact]
    public void Update_ShouldReturnSuccess_WithValidValues()
    {
        var task = RepairTaskFactory.CreateRepairTask().Value;

        var result = task.Update("Valid", 123m, RepairDurationInMinutes.Min30);

        Assert.True(result.IsSuccess);
        Assert.Equal("Valid", task.Name);
        Assert.Equal(123m, task.LaborCost);
        Assert.Equal(RepairDurationInMinutes.Min30, task.EstimatedDurationInMins);
    }

    [Theory]
    [InlineData("", 1, RepairDurationInMinutes.Min30, false)]
    [InlineData("  ", 1, RepairDurationInMinutes.Min30, false)]
    [InlineData("Name", 0, RepairDurationInMinutes.Min30, false)]
    [InlineData("Name", 10001, RepairDurationInMinutes.Min30, false)]
    public void Update_ShouldReturnError_ForInvalidNameOrCost(string name, decimal cost, RepairDurationInMinutes dur, bool expected)
    {
        var task = RepairTaskFactory.CreateRepairTask().Value;

        var result = task.Update(name, cost, dur);

        Assert.Equal(expected, result.IsSuccess);
    }

    [Fact]
    public void Update_ShouldReturnError_ForInvalidDuration()
    {
        var task = RepairTaskFactory.CreateRepairTask().Value;
        const RepairDurationInMinutes invalid = (RepairDurationInMinutes)999;

        var result = task.Update("Name", 1m, invalid);

        Assert.False(result.IsSuccess);
        Assert.Equal(RepairTaskErrors.DurationInvalid.Code, result.TopError.Code);
    }
}