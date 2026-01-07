using Model;

namespace BusinessLogic.Interfaces
{
    public interface IPayment
    {
        Invoice ProcessPayment(Order order, Money paidAmount);
    }
}
