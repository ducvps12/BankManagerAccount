namespace ManagerBank.Interfaces
{
    /// <summary>
    /// Interface for accounts that support overdraft (negative balance).
    /// Implemented by SpecialAccount.
    /// </summary>
    public interface IOverdraftable
    {
        double OverdraftLimit { get; }
        double OverdraftFeeRate { get; }
        void ApplyOverdraftFee();
    }
}
