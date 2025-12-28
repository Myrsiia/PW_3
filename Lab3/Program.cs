using System;
using System.Collections.Generic;
using System.Linq;
using Lab3Lib.Models;
using Lab3Lib.Observer;
using Lab3Lib.Core;



class Program
{
    static TrafficViolationSystem system = TrafficViolationSystem.Instance;
    static List<IViolationObserver> allObservers = new List<IViolationObserver>();

    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        InitializeDemoData();

        bool exit = false;

        while (!exit)
        {
            Console.WriteLine("\n=== СИСТЕМА ОБРОБКИ ПОРУШЕНЬ ПДР ===");
            Console.WriteLine("1. Зареєструвати нове порушення");
            Console.WriteLine("2. Підписати нового спостерігача");
            Console.WriteLine("3. Відписати спостерігача");
            Console.WriteLine("4. Переглянути всіх підписників");
            Console.WriteLine("5. Переглянути історію повідомлень спостерігача");
            Console.WriteLine("6. Переглянути всі порушення");
            Console.WriteLine("7. Очистити історію спостерігача");
            Console.WriteLine("8. Вийти");
            Console.Write("Оберіть опцію: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    RegisterNewViolation();
                    break;
                case "2":
                    SubscribeNewObserver();
                    break;
                case "3":
                    UnsubscribeObserver();
                    break;
                case "4":
                    ShowAllSubscribers();
                    break;
                case "5":
                    ShowObserverHistory();
                    break;
                case "6":
                    ShowAllViolations();
                    break;
                case "7":
                    ClearObserverHistory();
                    break;
                case "8":
                    exit = true;
                    break;
                default:
                    Console.WriteLine("Невірний вибір!");
                    break;
            }
        }
    }

    static void InitializeDemoData()
    {
        allObservers.Add(new ViolatorObserver("test"));
        allObservers.Add(new PoliceObserver("ДПС Київ"));
        allObservers.Add(new PoliceObserver("ДПС Львів"));
        allObservers.Add(new BailiffObserver("Пристав Петренко"));
        allObservers.Add(new BailiffObserver("Пристав Коваленко"));

        system.Subscribe(allObservers[0]); 
        system.Subscribe(allObservers[1]);
        system.Subscribe(allObservers[3]);
    }

    static void RegisterNewViolation()
    {
        Console.WriteLine("\n--- Реєстрація нового порушення ---");

        var violation = new ViolationData();

        Console.Write("Ім'я порушника: ");
        violation.ViolatorName = Console.ReadLine();

        Console.Write("Номер авто: ");
        violation.CarNumber = Console.ReadLine();

        Console.Write("Колір авто: ");
        violation.CarColor = Console.ReadLine();

        Console.Write("Марка авто: ");
        violation.CarBrand = Console.ReadLine();

        Console.Write("Правило, яке порушено: ");
        violation.ViolationRule = Console.ReadLine();

        Console.Write("Сума штрафу (грн): ");
        if (decimal.TryParse(Console.ReadLine(), out decimal fine))
            violation.FineAmount = fine;
        else
            violation.FineAmount = 1000;

        violation.ViolationDate = DateTime.Now;

        system.RegisterViolation(violation);
    }

    static void SubscribeNewObserver()
    {
        Console.WriteLine("\n--- Підписка спостерігача ---");
        Console.WriteLine("1. Підписати існуючого");
        Console.WriteLine("2. Створити і підписати нового");
        Console.Write("Ваш вибір: ");

        string mode = Console.ReadLine();

        if (mode == "1")
        {
            if (allObservers.Count == 0)
            {
                Console.WriteLine("Немає доступних спостерігачів.");
                return;
            }

            Console.WriteLine("\n--- Список усіх створених спостерігачів ---");

            for (int i = 0; i < allObservers.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {allObservers[i].ObserverType}: {allObservers[i].Name}");
            }
            Console.Write("Оберіть номер для підписки: ");
            if (int.TryParse(Console.ReadLine(), out int index) &&
                index > 0 && index <= allObservers.Count)
            {
                var observer = allObservers[index - 1];
                system.Subscribe(observer);
            }
            else
            {
                Console.WriteLine("Невірний вибір!");
            }

            return;
        }

        else if (mode == "2")
        {
            Console.WriteLine("\nОберіть тип спостерігача:");
            Console.WriteLine("1. Порушник");
            Console.WriteLine("2. Дорожня поліція");
            Console.WriteLine("3. Судовий пристав");
            Console.Write("Ваш вибір: ");

            string typeChoice = Console.ReadLine();
            Console.Write("Введіть ім'я/назву: ");
            string name = Console.ReadLine();

            IViolationObserver observer = null;

            switch (typeChoice)
            {
                case "1":
                    observer = new ViolatorObserver(name);
                    break;
                case "2":
                    observer = new PoliceObserver(name);
                    break;
                case "3":
                    observer = new BailiffObserver(name);
                    break;
                default:
                    Console.WriteLine("Невірний вибір!");
                    return;
            }

            allObservers.Add(observer);
            system.Subscribe(observer);
        }
        else
        {
            Console.WriteLine("Невірний вибір!");
        }
    }


    static void UnsubscribeObserver()
    {
        Console.WriteLine("\n--- Відписка спостерігача ---");
        var subscribers = system.GetSubscribers();

        if (subscribers.Count == 0)
        {
            Console.WriteLine("Немає підписаних спостерігачів");
            return;
        }

        for (int i = 0; i < subscribers.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {subscribers[i].ObserverType}: {subscribers[i].Name}");
        }

        Console.Write("Оберіть номер для відписки: ");
        if (int.TryParse(Console.ReadLine(), out int index) && index > 0 && index <= subscribers.Count)
        {
            system.Unsubscribe(subscribers[index - 1]);
        }
        else
        {
            Console.WriteLine("Невірний вибір!");
        }
    }

    static void ShowAllSubscribers()
    {
        Console.WriteLine("\n--- Список всіх підписаних спостерігачів ---");
        var subscribers = system.GetSubscribers();

        if (subscribers.Count == 0)
        {
            Console.WriteLine("Немає підписаних спостерігачів");
            return;
        }

        foreach (var subscriber in subscribers)
        {
            Console.WriteLine($"{subscriber.ObserverType}: {subscriber.Name}");
        }

        Console.WriteLine($"\nВсього підписаних: {subscribers.Count}");
    }

    static void ShowObserverHistory()
    {
        Console.WriteLine("\n--- Історія повідомлень спостерігача ---");
        var subscribers = system.GetSubscribers();

        if (subscribers.Count == 0)
        {
            Console.WriteLine("Немає підписаних спостерігачів");
            return;
        }

        for (int i = 0; i < subscribers.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {subscribers[i].ObserverType}: {subscribers[i].Name}");
        }

        Console.Write("Оберіть спостерігача: ");
        if (int.TryParse(Console.ReadLine(), out int index) && index > 0 && index <= subscribers.Count)
        {
            var observer = subscribers[index - 1];
            var history = observer.GetMessageHistory();

            Console.WriteLine($"\nІсторія повідомлень для {observer.ObserverType} '{observer.Name}':");

            if (history.Count == 0)
            {
                Console.WriteLine("Історія порожня");
            }
            else
            {
                for (int i = 0; i < history.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {history[i]}");
                }
                Console.WriteLine($"Всього повідомлень: {history.Count}");
            }
        }
        else
        {
            Console.WriteLine("Невірний вибір!");
        }
    }

    static void ShowAllViolations()
    {
        Console.WriteLine("\n--- Всі зареєстровані порушення ---");
        var violations = system.GetAllViolations();

        if (violations.Count == 0)
        {
            Console.WriteLine("Немає зареєстрованих порушень");
            return;
        }

        foreach (var violation in violations)
        {
            Console.WriteLine(violation);
        }

        Console.WriteLine($"\nВсього порушень: {violations.Count}");
    }

    static void ClearObserverHistory()
    {
        Console.WriteLine("\n--- Очищення історії спостерігача ---");
        var subscribers = system.GetSubscribers();

        if (subscribers.Count == 0)
        {
            Console.WriteLine("Немає підписаних спостерігачів");
            return;
        }

        for (int i = 0; i < subscribers.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {subscribers[i].ObserverType}: {subscribers[i].Name}");
        }

        Console.Write("Оберіть спостерігача: ");
        if (int.TryParse(Console.ReadLine(), out int index) && index > 0 && index <= subscribers.Count)
        {
            var observer = subscribers[index - 1];
            observer.ClearHistory();
            Console.WriteLine($"Історія для {observer.ObserverType} '{observer.Name}' очищена");
        }
        else
        {
            Console.WriteLine("Невірний вибір!");
        }
    }
}