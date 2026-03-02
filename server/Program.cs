Console.WriteLine("Приветствую тебя!");
var FIO = "Журавский Евгений Алексеевич";
var GRYPPA = "ИСП-231";
bool row = true;
while (row)
{
    Console.WriteLine("Меню");
    Console.WriteLine("1 - Показать ФИО");
    Console.WriteLine("2 - Показать группу");
    Console.WriteLine("3 - Показать дату");
    Console.WriteLine("4 - Выход");
    Console.Write("Выберите пункт: ");
var prov = Console.ReadLine();

    switch (prov)
    {
        case "1":
            Console.WriteLine($"ФИО: {FIO}");
            Console.WriteLine();
            break;
        case "2":
            Console.WriteLine($"Группа: {GRYPPA} ");
            Console.WriteLine();
            break;
        case "3":
            Console.WriteLine($"Текущая дата и время: {DateTime.Now}");
            Console.WriteLine();
            break;
        case "4":
            Console.WriteLine("Выходим...");
            row = false;
            break;
        default:
            Console.WriteLine("Такого пункта нет. Выберите другой");
            Console.WriteLine();
            break;
    }
}
