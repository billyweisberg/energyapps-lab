using System;

namespace EnergyApps.Lab.Shared
{
  public static class TestDataFactory
  {
    public static TestDTO CreateTest()
    {
      return new TestDTO
      {
        PartitionKey = "energyappscom",
        RowKey = Guid.NewGuid().ToString().ToUpper(),
        Timestamp = DateTimeOffset.Now,
        Test = "Test " + DateTime.Now.ToString(),
        TestBool = false,
        TestBytes = new byte[] {0},
        TestDate = DateTime.Now,
        TestDouble = 0d,
        TestInt = 0,
        TestLong = 0L,
        IsActive = true,
        CreatedBy = string.Empty,
        CreatedDate = DateTime.Now,
        EditedBy = string.Empty,
        EditedDate = new DateTime(1900, 1, 1)
      };
    }
  }
}
