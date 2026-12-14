namespace SWE_Task.Services.Interfaces;
public interface IOrderService { Task<string> PlaceOrderAsync(string customer, string item, CancellationToken cancellationToken = default); }
