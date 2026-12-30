// ჩემი მეთოდები (სახელი და რას აკეთებს):
// 1 PinCheck       – ამოწმებს, სწორია თუ არა მომხმარებლის მიერ შეყვანილი PIN-კოდი.
// 2 MenuManager    – მომხმარებელს აძლევს მენიუში გადაადგილების საშუალებას.
// 3 DepositM       – შეაქვს თანხა ანგარიშზე და ზრდის ბალანსს.
// 4 WithdrawM      – გააქვს თანხა ანგარიშიდან და ამცირებს ბალანსს.
// 5 MoneyCheck     – ამოწმებს, იყოფა თუ არა თანხა 10-ზე უნაშთოდ. თუ არ იყოფა, თანხის გატანა შეუძლებელია.
// 6 ReadAmount     - კითხულობს მომხმარებლის მიერ შეყვანილ თანხას და ამოწმებს, არის თუ არა ის რიცხვი და 0-ზე მეტი. თუ არ არის, თავიდან ეკითხება.
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System;

Console.OutputEncoding = System.Text.Encoding.UTF8; // ქართული ასოებისთვის, არ წაშალო

// dotnet run "ATM.cs"
int rightPin = 1234;
int pintryChances = 3;
decimal Balance = 500m;

if (PinCheck(rightPin, pintryChances))
{
    MenuManager(ref Balance);
}
else
{
    Console.WriteLine("ბარათი დაბლოკილია.");
}

static bool PinCheck(int rightPin, int pintryChances)
{
    Console.WriteLine("გამარჯობა, გთხოვთ შეიყვანეთ პინ-კოდი");
    do
    {
        _ = int.TryParse(Console.ReadLine(), out int Pincode);
        if (Pincode == rightPin)
        {
            return true;
        }

        pintryChances--;
        Console.WriteLine($"არასწორი PIN. დარჩა ცდა: {pintryChances}");
    }
    while (pintryChances > 0);

    return false;
}

static void DepositM(ref decimal Balance)
{
    Console.WriteLine("გთხოვთ შეიყვანეთ შესატანი თანხა");
    decimal deposit = ReadAmount();
    Balance += deposit;
    Console.WriteLine($"დარჩენილი ბალანსი :{Balance:F2}₾");
}

static void WithdrawM(ref decimal Balance)
{
    Console.WriteLine("გთხოვთ შეიყვანეთ გამოსატანი თანხა");
    decimal withdraw = ReadAmount();
    if (!MoneyCheck(withdraw))
    {
        return;
    }

    if (withdraw > Balance)
    {
        Console.WriteLine("არ არის საკმარისი თანხა ბალანსზე.");
        return;
    }

    Balance -= withdraw;
    Console.WriteLine("თანხა გაცემულია.");
    Console.WriteLine($"დარჩენილი ბალანსი :{Balance:F2}₾");
}

static bool MoneyCheck(decimal amount)
{
    if (amount % 10 != 0)
    {
        Console.WriteLine("თანხა უნდა იყოფოდეს 10-ზე.");
        return false;
    }

    return true;
}

static void MenuManager(ref decimal Balance)
{
    while (true)
    {
        Console.WriteLine("1 - ბალანსი");
        Console.WriteLine("2 - თანხის შეტანა");
        Console.WriteLine("3 - თანხის გატანა");
        Console.WriteLine("0 - გასვლა");

        string personChoice = Console.ReadLine()!;

        switch (personChoice)
        {
            case "1":
                Console.WriteLine($"ბალანსი: {Balance:F2}₾");
                break;
            case "2":
                DepositM(ref Balance);
                break;
            case "3":
                WithdrawM(ref Balance);
                break;
            case "0":
                Console.WriteLine("ნახვამდის <3");
                return;
            default:
                Console.WriteLine("ასეთი მოქმედება არ არსებობს.");
                break;
        }
    }
}

static decimal ReadAmount()
{
    decimal amount;

    while (!decimal.TryParse(Console.ReadLine(), out amount) || amount <= 0)
    {
        Console.WriteLine("თანხა ნულზე მეტი უნდა იყოს.");
    }

    return amount;
}