using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_Net_40_EF04.Enums
{
    
        public enum CustomerType
    {
        Individual,
        Business
    }

    public enum AccountType
    {
        Savings,
        Current,
        Business,
        FixedDeposit
    }

    public enum OwnershipType
    {
        PrimaryHolder,
        CoHolder
    }

    public enum AccountStatus
    {
        Active,
        Closed
    }

    public enum TransactionType
    {
        Deposit,
        Withdrawal,
        Transfer,
        Payment
    }
}

