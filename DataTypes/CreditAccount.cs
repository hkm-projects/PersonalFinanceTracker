using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinanceTrackerV2._1.DataTypes
{
    /// <summary>
    /// This is a child class of the Account class which is for the user's credit account
    /// </summary> 
    public class CreditAccount : Account
    {


        public double CreditLimit;

        /// <summary>
        /// This overrides the retrieve balance method as defined in the Account class  
        /// </summary>
        /// <returns> This returns the calculated balance </returns> 
        public override double RetrieveBalance( DateTime current)
        {
            double creditDebt = 0;
            double balance = 0;

            if (CreationDate <= current)
            {
                foreach (Transaction t in Transactions)
                {
                    if (t.Date <= current)
                    {
                        creditDebt += t.Amount;
                    }
                }

                balance = CreditLimit + creditDebt;
            }
            return balance;
        }


        public override double RetrieveBalance()
        {
            return RetrieveBalance(DateTime.Now);
        }

        public CreditAccount (int accountID,int portfolioID, string name, double creditLimit, DateTime creation)
        {
            AccountID = accountID;
            PortfolioID = portfolioID;
            Name = name;
            CreditLimit = creditLimit;
            CreationDate = creation;
        }

        public CreditAccount()
        { }

         
    }
}
