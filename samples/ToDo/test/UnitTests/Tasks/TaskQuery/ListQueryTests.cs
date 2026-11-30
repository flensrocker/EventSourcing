using Flensrocker.EventSourcing.Abstractions;
using Flensrocker.ToDo.Abstractions.Tasks;

namespace Flensrocker.ToDo.UnitTests.Tasks.TaskQuery;

[TestClass]
public sealed class ListQueryTests
{
  [TestMethod]
  [DataRow(null)]
  [DataRow("6baf2b4c-ae0a-415b-83fe-0b8b055e041c")]
  public void GivenValidInputsThenReturnSuccess(string? tenantId)
  {
    var validTenantId = string.IsNullOrWhiteSpace(tenantId) ? (Guid?)null : Guid.Parse(tenantId);
    var testResult = TaskQueryRequest.List.Create(tenantId: validTenantId);

    var result = Assert.IsInstanceOfType<DomainResult<TaskQueryRequest.List>.Success>(testResult);
    Assert.AreEqual(validTenantId, result.Value.TenantId);
  }

  [TestMethod]
  public void GivenNoInputsThenReturnEmptyResponse()
  {
    var testResponse = new TaskQueryResponse.List { ItemList = [] };

    Assert.IsEmpty(testResponse.ItemList);
  }

  [TestMethod]
  public void IsJsonSerializable()
  {
    ToDoTestUtilities.AssertJsonSerializable(TaskQueryRequest.List.Create(tenantId: Guid.CreateVersion7()));

    ToDoTestUtilities.AssertJsonSerializable<TaskQueryResponse.List>(
      new TaskQueryResponse.List
      {
        ItemList =
        [
          new()
          {
            TaskId = Guid.CreateVersion7(),
            Version = 2,
            CreatedAt = DateTimeOffset.UtcNow,
            Title = "Some Title",
            Status = Abstractions.Tasks.TaskStatus.Dismissed,
          },
        ],
      }
    );
  }
}
