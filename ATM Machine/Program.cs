const string pinCode = "1234";
double balance = 1000;

Console.WriteLine("Please enter your PIN code");
string correctPin = Console.ReadLine();

if (correctPin == pinCode)
{

    Console.WriteLine($"Welcome to your ATM, please choose on of the following options");
    Console.WriteLine("1. Show Balance \n2. Withdraw \n3. Deposit");
    string option = Console.ReadLine();

    if (option == "1")
    {
        Console.WriteLine($"Your balance is {balance}");
    }
    if (option == "2")
    {
        Console.WriteLine("How much do you want to withdraw?");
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
    if (option == "3")
    {
        Console.WriteLine("How much do you wish to deposit?");
        int addAmount = int.Parse(Console.ReadLine());
        balance += addAmount;
        Console.WriteLine($"Thank you for depositing {addAmount}, your new balance is {balance}");
    }


}
else
{
    Console.WriteLine("Wrong PIN code");
}
