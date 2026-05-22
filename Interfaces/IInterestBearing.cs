namespace ManagerBank.Interfaces
{
    /// <summary>
    /// Interface for accounts that earn monthly interest.
    /// Implemented by VipAccount.
    /// </summary>
    public interface IInterestBearing
    {
        double InterestRate { get; }
        void ApplyMonthlyInterest();
    }
}
