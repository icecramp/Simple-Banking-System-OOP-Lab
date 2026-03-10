using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOPLabWeek9
{
    class BankAccount
    {
        int accountNumber;
        string accountHolderName;
        string accountType;
        double balance;

        // Constructor
        public BankAccount(int accountNumber, string accountHolderName, string accountType, double balance)
        {
            this.accountNumber = accountNumber;
            this.accountHolderName = accountHolderName;
            this.accountType = accountType;
            this.balance = balance;
        }

        // method displayAccountInfo()
        public void displayAccountInfo()
        {
            Console.WriteLine("\n=== Account Information ===");
            Console.WriteLine("Account Number: " + accountNumber);
            Console.WriteLine("Account Holder Name: " + accountHolderName);
            Console.WriteLine("Account Type: " + accountType);
            Console.WriteLine("Balance: " + balance);
        }
    }

    class Customer
    {
        // All attributes private
        private int customerID;
        private string customerName;
        private int phoneNumber;

        // Getter and setter methods
        public int CustomerID
        {
            get { return customerID; }
            set { customerID = value; }
        }
        public string CustomerName
        {
            get { return customerName; }
            set { customerName = value; }
        }
        public int PhoneNumber
        {
            get { return phoneNumber; }
            set { phoneNumber = value; }
        }

        // Method for displaying customer information
        public void displayCustomerInfo()
        {
            Console.WriteLine("\n=== Customer Information ===");
            Console.WriteLine("Customer ID: " + customerID);
            Console.WriteLine("Customer Name: " + customerName);
            Console.WriteLine("Phone Number: " + phoneNumber);
        }
    }

    class Transaction
    {
        int accountNumber;
        string transactionType;
        double amount;
        double newBalance;

        // Constructor
        public Transaction(int accountNumber, string transactionType, double amount, double newBalance)
        {
            this.accountNumber = accountNumber;
            this.transactionType = transactionType;
            this.amount = amount;
            this.newBalance = newBalance;
        }

        // Methods for deposit and withdrawal
        public void deposit()
        {
            this.transactionType = "Deposit";
            this.amount = amount;
            newBalance += amount;
            Console.WriteLine("Deposit successful. New balance: " + newBalance);
        }
        public void withdraw()
        {
            this.transactionType = "Withdraw";
            this.amount = amount;
            if (amount > newBalance)
            {
                Console.WriteLine("Insufficient funds. Withdrawal failed.");
            }
            else
            {
                newBalance -= amount;
                Console.WriteLine("Withdrawal successful. New balance: " + newBalance);
            }
        }

        // Method for displaying transaction information
        public void displayTransactionInfo()
        {
            Console.WriteLine("\n=== Transaction Info ===");
            Console.WriteLine("Account Number: " + accountNumber);
            Console.WriteLine("Transaction Type: " + transactionType);
            Console.WriteLine("Amount: " + amount);
            Console.WriteLine("New Balance: " + newBalance);
        }

    }
    internal class Program
    {
        static void Main(string[] args)
        {
            // 1 Customer object
            Customer customer1 = new Customer();
            customer1.CustomerID = 1;
            customer1.CustomerName = "John Doe";
            customer1.PhoneNumber = 1234567890;
            customer1.displayCustomerInfo();

            // 1 BankAccount object
            BankAccount account1 = new BankAccount(12345, "John Doe", "Savings", 1000.00);
            account1.displayAccountInfo();

            // 1 deposit transaction and 1 withdrawal transaction
            Transaction transaction1 = new Transaction(12345, "Deposit", 500.00, 1500.00);
            transaction1.displayTransactionInfo();
            transaction1.deposit();
           
            Transaction transaction2 = new Transaction(12345, "Withdrawal", 200.00, 1300.00);
            transaction2.displayTransactionInfo();
            transaction2.withdraw();
            Console.ReadLine();
        }
    }
}
