using System.Collections.Concurrent;
using SWE_Task.DataAccess.Interfaces;

namespace SWE_Task.DataAccess.Repositories;

public sealed class InMemoryOrderRepository : IOrderRepository
{
    private readonly ConcurrentQueue<string> _orders = new();

    public void Add(string customer, string item) => _orders.Enqueue($"{customer}:{item}");
}
