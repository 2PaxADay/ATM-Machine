
Console.WriteLine("Welcome to Virtual ATM 1.1");

// predefined parameters for test purposes
const string pinCode = "1234"; // PIN code
double balance = 1000; // Current balance

int remainingAttempts = 0; // 0-3 attempts at PIN code
int withdrawAmount = 0; // default value for withdraw amount to define the variable
int addAmount = 0; // default value for deposit amount to define the variable

bool accessGranted = false; // bool for acess to mainMenu
bool isRunning = true; // bool for program run/close
bool accessDenied = false; // bool for denied access

// user verification method
while (remainingAttempts < 3 && isRunning == true)
{
    Console.WriteLine("Please enter your PIN code");
    string userPin = Console.ReadLine();
    if (userPin == pinCode)
    {
        accessGranted = true;
        break;
    }
    else if(remainingAttempts <= 3)
    {
        remainingAttempts++;
        if(remainingAttempts == 3) 
        {
            accessDenied = true;
        }
    }

}

// Succesful user verification to mainMenu
while (accessGranted == true && isRunning == true)
{
    Console.ForegroundColor = ConsoleColor.Green;
    Console.Clear();
    Console.WriteLine($"======= Welcome to VATM =======");
    Console.WriteLine($"Please choose on of the following options");
    Console.WriteLine("1. Show Balance \n2. Withdraw \n3. Deposit \n4. Exit Application");
    string mainOption = Console.ReadLine();
    bool mainMenu = true;

    switch (mainOption)
    {
        case "1":

            bool balanceMenu = true;

            while (balanceMenu)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.Clear();
                Console.WriteLine($"======= VATM =======");
                Console.WriteLine($"Your balance is {balance}");
                Console.WriteLine($"Would you like to \n1. Withdraw \n2. Deposit \n3. Back to main menu");
                string balanceMenuOption = Console.ReadLine();

                switch (balanceMenuOption)
                {
                    case "1":

                        Console.Clear();
                        Console.WriteLine($"======= VATM =======");
                        Console.WriteLine("How much would you like to withdraw?");
                        withdrawAmount = int.Parse(Console.ReadLine());

                        if (withdrawAmount <= balance)
                        {
                            balance -= withdrawAmount;
                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.Clear();
                            Console.WriteLine($"======= VATM =======");
                            Console.WriteLine($"You've withdrawn {withdrawAmount}");
                            Console.WriteLine($"Your current balance is {balance}");
                            Console.WriteLine("Thank you for using our ATM Machine!");
                            Console.WriteLine("Please press any key to continue.");
                            Console.ReadLine();
                            balanceMenu = false;
                        }
                        else
                        {
                            Console.Clear();
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            Console.WriteLine($"======= VATM =======");
                            Console.WriteLine("Insufficient funds.");
                            Console.WriteLine($"Available balance: {balance}");
                            Console.WriteLine("Please press any key to try again.");
                            Console.ReadLine();
                        }
                        break;

                    case "2":
                        Console.Clear();
                        Console.WriteLine($"======= VATM =======");
                        Console.WriteLine("How much do you wish to deposit?");
                        addAmount = int.Parse(Console.ReadLine());
                        balance += addAmount;
                        Console.Clear();
                        Console.WriteLine($"======= VATM =======");
                        Console.WriteLine($"Thank you for depositing {addAmount}, your new balance is {balance}");
                        Console.WriteLine("Please press any key to continue.");
                        Console.ReadLine();
                        balanceMenu = false;
                        break;
                    case "3":
                        balanceMenu = false;
                        break;
                }
            }
        break;
        case "2":
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"======= VATM =======");
            Console.WriteLine("How much would you like to withdraw?");
            withdrawAmount = int.Parse(Console.ReadLine());

            if (withdrawAmount <= balance)
            {
                balance -= withdrawAmount;
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"======= VATM =======");
                Console.WriteLine($"You've withdrawn {withdrawAmount}");
                Console.WriteLine($"Your current balance is {balance}");
                Console.WriteLine("Thank you for using our ATM Machine!");
                Console.WriteLine("Please press any key to continue.");
                Console.ReadLine();
                mainMenu = false;
            }
            else
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine($"======= VATM =======");
                Console.WriteLine("Insufficient funds.");
                Console.WriteLine($"Available balance: {balance}");
                Console.WriteLine("Please press any key to try again.");
                Console.ReadLine();
            }
            break;
        case "3":
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"======= VATM =======");
            Console.WriteLine("How much do you wish to deposit?");
            addAmount = int.Parse(Console.ReadLine());
            balance += addAmount;
            Console.WriteLine($"Thank you for depositing {addAmount}, your new balance is {balance}");
            Console.WriteLine("Please press any key to continue.");
            Console.ReadLine();
            break;
        case "4":
            isRunning = false;
            break;
        default:
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"======= VATM =======");
            Console.WriteLine("Sorry we are having techical issues, please try again later");
            isRunning = false;
            break;
    }


}
if (accessDenied == true) // Unsuccesful user verification to mainMenu
{
    Console.Clear();
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine($"======= VATM =======");
    Console.WriteLine("Wrong PIN code, please contact tech support");
    Console.ReadLine();
    isRunning = false;
}
else if(isRunning == true && accessDenied == false) // In case of a bug message
{
    Console.Clear();
    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine($"======= VATM =======");
    Console.WriteLine("Sorry we are having techical issues, please try again later");
    isRunning = false;
}
else // If user finished with application
{
    Console.Clear();
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine($"======= VATM =======");
    Console.WriteLine("Thank you for using our Virtual ATM!");
    isRunning = false;
}




//while (remainingAttempts >= 0)
//{
//    if (userPin == pinCode && remainingAttempts >= 0)
//    {

//        Console.WriteLine($"Welcome to VATM, please choose on of the following options");
//        Console.WriteLine("1. Show Balance \n2. Withdraw \n3. Deposit \n4. Back to main menu");
//        string option = Console.ReadLine();

//        if (option == "1")
//        {
//            Console.WriteLine($"Your balance is {balance}");
//            Console.WriteLine($"Would you like to \n1. Withdraw \n2. Deposit \n3. Back to main menu");
//            string balanceMenuOption = Console.ReadLine();

//            if (balanceMenuOption == "1")
//            {
//                Console.WriteLine("How much would you like to withdraw?");
//                int withdrawAmount = int.Parse(Console.ReadLine());

//                if (withdrawAmount <= balance)
//                {
//                    balance -= withdrawAmount;
//                    Console.WriteLine($"You've withdrawn {withdrawAmount}");
//                    Console.WriteLine($"Your current balance is {balance}");
//                    Console.WriteLine("Thank you for using our ATM Machine!");
//                }
//                else
//                {
//                    Console.WriteLine($"Sorry, you tried to withdraw {withdrawAmount} but your balance is {balance}");
//                    Console.WriteLine("Please press any key to try again.");
//                    Console.ReadLine();
//                }
//            }
//            else if (balanceMenuOption == "2")
//            {
//                Console.WriteLine("How much do you wish to deposit?");
//                int addAmount = int.Parse(Console.ReadLine());
//                balance += addAmount;
//                Console.WriteLine($"Thank you for depositing {addAmount}, your new balance is {balance}");
//            }
//        }
//        else if (option == "2")
//        {
//            Console.WriteLine("How much would you like to withdraw?");
//            int withdrawAmount = int.Parse(Console.ReadLine());

//            if (withdrawAmount <= balance)
//            {
//                balance -= withdrawAmount;
//                Console.WriteLine($"You've withdrawn {withdrawAmount}");
//                Console.WriteLine($"Your current balance is {balance}");
//                Console.WriteLine("Thank you for using our ATM Machine!");
//            }
//            else
//            {
//                Console.WriteLine($"Sorry, you tried to withdraw {withdrawAmount} but your balance is {balance}");
//                Console.WriteLine("Please press any key to try again.");
//                Console.ReadLine();
//            }
//        }
//        else if (option == "3")
//        {
//            Console.WriteLine("How much do you wish to deposit?");
//            int addAmount = int.Parse(Console.ReadLine());
//            balance += addAmount;
//            Console.WriteLine($"Thank you for depositing {addAmount}, your new balance is {balance}");
//        }


//    }
//    else
//    {
//        Console.WriteLine($"Wrong PIN code, remaining attempts: {remainingAttempts}");
//        remainingAttempts--;
//    }
//}