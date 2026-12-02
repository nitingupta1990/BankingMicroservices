using System.Collections.Concurrent;
using Banking.Shared;

namespace CustomerService.API.Storage;

public sealed class InMemoryCustomerStore
{
    public ConcurrentDictionary<Guid, CustomerRecord> Customers { get; } = new()
    {
        [MockData.CustomerId] = new CustomerRecord(
            MockData.CustomerId,
            "Alex Morgan",
            "alex.morgan@example.com",
            "+1-555-0100")
    };
}
