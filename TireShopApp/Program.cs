
Database database = new Database();

int choice = 0;

while (choice != 7)
{
    Console.WriteLine("\n===== TIRESHOP =====");
    Console.WriteLine("1. Показать все товары");
    Console.WriteLine("2. Найти товар");
    Console.WriteLine("3. Сортировать по цене");
    Console.WriteLine("4. Добавить товар в корзину");
    Console.WriteLine("5. Посмотреть корзину");
    Console.WriteLine("6. Оформить заказ");
    Console.WriteLine("7. Выход");
    Console.Write("Выберите действие: ");

    if (!int.TryParse(Console.ReadLine(), out choice))
    {
        Console.WriteLine("Введите число!");
        continue;
    }

    switch (choice)
    {
        case 1:
            database.ShowProducts();
            break;

        case 2:
            Console.Write("Введите название товара: ");
            string name = Console.ReadLine();
            database.SearchProducts(name);
            break;

        case 3:
            Console.WriteLine("1. Сначала дешёвые");
            Console.WriteLine("2. Сначала дорогие");
            Console.Write("Ваш выбор: ");

            if (int.TryParse(Console.ReadLine(), out int sortChoice))
            {
                if (sortChoice == 1 || sortChoice == 2)
                {
                    database.SortProducts(sortChoice);
                }
                else
                {
                    Console.WriteLine("Неверный выбор!");
                }
            }
            else
            {
                Console.WriteLine("Введите число!");
            }
            break;

            case 4:
                Console.Write("Введите ID товара: ");
                int productId = Convert.ToInt32(Console.ReadLine());

                Console.Write("Введите количество: ");
                int quantity = Convert.ToInt32(Console.ReadLine());

                database.AddToCart(productId, quantity);
                break;

                case 5:
                database.ShowCart();
                break;

            case 6:
                database.CreateOrder();
                break;

            case 7:
                Console.WriteLine("До свидания!");
                break;

            default:
                 Console.WriteLine("Такого пункта нет!");
                break;
    }
}

