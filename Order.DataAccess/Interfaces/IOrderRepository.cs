namespace SWE_Task.DataAccess.Interfaces;

public interface IOrderRepository
{
    void Add(string customer, string item);
}
