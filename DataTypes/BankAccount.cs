using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace FinanceTrackerV2._1.DataTypes
{
    public class BankAccount : Account
    {

        public double InterestRate;

        public double BankBalance;

       

        public BankAccount(int accountID, int portfolioID, string name,  double interestRate, double bankBalance, DateTime creation)
        {
            AccountID = accountID;
            PortfolioID = portfolioID;
            Name = name;
            InterestRate = interestRate;
            BankBalance = bankBalance;
            CreationDate = creation;
        }

        public BankAccount()
        {

        }

        public double CalculateInterest(DateTime current)
        {
            

            double Interest = 0;

            if (current > CreationDate)
            {
                int months = (current.Year - CreationDate.Year) * 12 + (current.Month - CreationDate.Month);
                Interest = BankBalance * Math.Pow(1 + (InterestRate/100), months);
                Interest = Interest - BankBalance;
            }

            return Interest;
        }

        public double CalculateInterest()
        {
            return CalculateInterest(DateTime.Now);
        }
        

        /// <summary>
        /// This overrides the retrieve balance method as defined in the Account class  
        /// </summary>
        /// <returns> This returns the calculated balance </returns>

        public override double RetrieveBalance(DateTime current)
        {
            double transactionLoss = 0;
            double balance = 0;
            if (CreationDate <= current)
            {
                foreach (Transaction t in Transactions)
                {
                    if(t.Date <= current)
                    {
                        transactionLoss += t.Amount;

                    }
                }

               balance = BankBalance + transactionLoss + CalculateInterest(current);

            }

            return balance;
        }

        public override double RetrieveBalance()
        {
            return RetrieveBalance(DateTime.Now);
        }


    }
}
