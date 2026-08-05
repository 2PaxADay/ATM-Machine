Console.ForegroundColor = ConsoleColor.Green;
Console.WriteLine("Welcome to Virtual ATM 1.0");


const string pinCode = "1234";
double balance = 1000;
int remainingAttempts = 3;


Console.WriteLine("Please enter your PIN code");
    string userPin = Console.ReadLine();
    bool checkPin = int.TryParse(userPin, out int okPin);

while (remainingAttempts >= 0)
{
    if (userPin == pinCode && remainingAttempts >= 0)
    {

        Console.WriteLine($"Welcome to VATM, please choose on of the following options");
        Console.WriteLine("1. Show Balance \n2. Withdraw \n3. Deposit \n4. Back to main menu");
        string option = Console.ReadLine();

        if (option == "1")
        {
            Console.WriteLine($"Your balance is {balance}");
            Console.WriteLine($"Would you like to \n1. Withdraw \n2. Deposit \n3. Back to main menu");
            string balanceMenuOption = Console.ReadLine();

            if (balanceMenuOption == "1")
            {
                Console.WriteLine("How much would you like to withdraw?");
                int withdrawAmount = int.Parse(Console.ReadLine());

                if (withdrawAmount <= balance)
                {
                    balance -= withdrawAmount;
                    Console.WriteLine($"You've withdrawn {withdrawAmount}");
                    Console.WriteLine($"Your current balance is {balance}");
                    Console.WriteLine("Thank you for using our ATM Machine!");
                }
                else
                {
                    Console.WriteLine($"Sorry, you tried to withdraw {withdrawAmount} but your balance is {balance}");
                    Console.WriteLine("Please press any key to try again.");
                    Console.ReadLine();
                }
            }
        }
        else if (option == "2")
        {
            Console.WriteLine("How much would you like to withdraw?");
            int withdrawAmount = int.Parse(Console.ReadLine());

            if (withdrawAmount <= balance)
            {
                balance -= withdrawAmount;
                Console.WriteLine($"You've withdrawn {withdrawAmount}");
                Console.WriteLine($"Your current balance is {balance}");
                Console.WriteLine("Thank you for using our ATM Machine!");
            }
            else
            {
                Console.WriteLine($"Sorry, you tried to withdraw {withdrawAmount} but your balance is {balance}");
                Console.WriteLine("Please press any key to try again.");
                Console.ReadLine();
            }
        }
        else if (option == "3")
        {
            Console.WriteLine("How much do you wish to deposit?");
            int addAmount = int.Parse(Console.ReadLine());
            balance += addAmount;
            Console.WriteLine($"Thank you for depositing {addAmount}, your new balance is {balance}");
        }


    }
    else
    {
        Console.WriteLine($"Wrong PIN code, remaining attempts: {remainingAttempts}");
        remainingAttempts--;
    }
}