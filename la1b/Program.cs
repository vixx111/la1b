using la1b;
using la1b.Models;
using Microsoft.EntityFrameworkCore;
using Faker;

class Program
{
    static async Task Main(string[] args)
    {
        await FillDatabaseWithFaker();

        using (var context = new BookContextContext())
        {
            // 1
            Console.WriteLine("\n=== 1) Сортировка книг ===");
            var task1 = await context.Books
                .OrderBy(b => b.TitleBook)
                .ThenByDescending(b => b.Pages)
                .Select(b => new { b.CodeBook, b.TitleBook, b.Pages })
                .ToListAsync();

            foreach (var book in task1)
            {
                Console.WriteLine($"Код: {book.CodeBook}, Название: {book.TitleBook}, Страниц: {book.Pages}");
            }

            // 2
            Console.WriteLine("\n=== 2) Книги с поставщиками ===");
            var task2 = await context.Purchases
                .Include(p => p.CodeBookNavigation)
                .Include(p => p.CodeDeliveryNavigation)
                .Where(p => p.CodeBookNavigation != null && p.CodeDeliveryNavigation != null)
                .Select(p => new {
                    p.CodeBookNavigation.TitleBook,
                    p.CodeBookNavigation.Pages,
                    p.CodeDeliveryNavigation.NameDelivery
                })
                .Distinct()
                .ToListAsync();

            foreach (var item in task2)
            {
                Console.WriteLine($"Книга: {item.TitleBook}, Страниц: {item.Pages}, Поставщик: {item.NameDelivery}");
            }

            // 3
            Console.WriteLine("\n=== 3) Издательства не из Москвы ===");
            var task3 = await context.PublishingHouses
                .Where(ph => ph.City != "Москва")
                .Select(ph => ph.Publish)
                .ToListAsync();

            foreach (var publish in task3)
            {
                Console.WriteLine($"Издательство: {publish}");
            }

            // 4
            Console.WriteLine("\n=== 4) Авторы на буквы В-Г ===");
            var task4 = await context.Authors
                .Where(a => a.NameAuthor != null && (a.NameAuthor.StartsWith("В") || a.NameAuthor.StartsWith("Г")))
                .Select(a => a.NameAuthor)
                .ToListAsync();

            foreach (var author in task4)
            {
                Console.WriteLine($"Автор: {author}");
            }

            // 5
            Console.WriteLine("\n=== 5) Издательства с 'софт' в названии ===");
            var task5 = await context.PublishingHouses
                .Where(ph => ph.Publish != null && ph.Publish.Contains("софт"))
                .Select(ph => ph.Publish)
                .ToListAsync();

            foreach (var publish in task5)
            {
                Console.WriteLine($"Издательство: {publish}");
            }

            // 6
            Console.WriteLine("\n=== 6) Поставки за 2002-2003 гг. ===");
            var startDate = new DateTime(2002, 1, 1);
            var endDate = new DateTime(2003, 12, 31);

            var task6 = await context.Purchases
                .Include(p => p.CodeDeliveryNavigation)
                .Include(p => p.CodeBookNavigation)
                .Where(p => p.DateOrder >= startDate && p.DateOrder <= endDate)
                .Select(p => new {
                    p.CodeDeliveryNavigation.NameCompany,
                    p.CodeBookNavigation.TitleBook
                })
                .Distinct()
                .ToListAsync();

            foreach (var item in task6)
            {
                Console.WriteLine($"Поставщик: {item.NameCompany}, Книга: {item.TitleBook}");
            }

            // 7
            Console.WriteLine("\n=== 7) Стоимость страницы книги ===");
            var task7 = await context.Books
                .Where(b => b.Pages > 0 && b.Cost > 0)
                .Select(b => new {
                    b.TitleBook,
                    b.Pages,
                    b.Cost,
                    CostPerPage = b.Cost / b.Pages
                })
                .ToListAsync();

            foreach (var book in task7)
            {
                Console.WriteLine($"Книга: {book.TitleBook}, Страниц: {book.Pages}, Цена: {book.Cost} руб., Стоимость страницы: {book.CostPerPage:F2} руб.");
            }

            // 8
            Console.WriteLine("\n=== 8) Поставка с минимальной стоимостью ===");
            var task8 = await context.Purchases
                .Include(p => p.CodeBookNavigation)
                .Where(p => p.CodeBookNavigation != null && p.Amount > 0)
                .Select(p => new {
                    p.CodePurchase,
                    p.CodeBook,
                    p.CodeDelivery,
                    p.DateOrder,
                    p.TypePurchase,
                    p.Amount,
                    p.CodeBookNavigation.TitleBook,
                    p.CodeBookNavigation.Cost,
                    TotalCost = p.CodeBookNavigation.Cost * p.Amount
                })
                .OrderBy(p => p.TotalCost)
                .FirstOrDefaultAsync();

            if (task8 != null)
            {
                Console.WriteLine($"Код поставки: {task8.CodePurchase}, Код книги: {task8.CodeBook}, Код доставки: {task8.CodeDelivery}");
                Console.WriteLine($"Дата заказа: {task8.DateOrder}, Тип покупки: {task8.TypePurchase}");
                Console.WriteLine($"Количество: {task8.Amount}, Название книги: {task8.TitleBook}");
                Console.WriteLine($"Цена книги: {task8.Cost} руб., Минимальная общая стоимость: {task8.TotalCost} руб.");
            }

            // 9
            Console.WriteLine("\n=== 9) Сделки за последний месяц ===");
            var lastMonth = DateTime.Now.AddMonths(-1);
            var task9 = await context.Purchases
                .Where(p => p.DateOrder >= lastMonth)
                .ToListAsync();

            if (task9.Any())
            {
                foreach (var purchase in task9)
                {
                    Console.WriteLine($"Код покупки: {purchase.CodePurchase}, Код книги: {purchase.CodeBook}, Код доставки: {purchase.CodeDelivery}");
                    Console.WriteLine($"Дата заказа: {purchase.DateOrder:yyyy-MM-dd}, Тип покупки: {purchase.TypePurchase}, Количество: {purchase.Amount}");
                }
            }
            else
            {
                Console.WriteLine($"Нет сделок за последний месяц (после {lastMonth:yyyy-MM-dd})");
            }

            // 10
            Console.WriteLine("\n=== 10) Издательства с книгами по цене 150 руб. ===");
            var task10 = await context.Books
                .Where(b => b.Cost == 150 && b.CodePublishNavigation != null)
                .Select(b => b.CodePublishNavigation.Publish)
                .Distinct()
                .ToListAsync();

            foreach (var publish in task10)
            {
                Console.WriteLine($"Издательство: {publish}");
            }

            // 11
            Console.WriteLine("\n=== 11) Авторы младше среднего возраста ===");
            var allAuthors = await context.Authors
                .Where(a => a.Birthday != null)
                .ToListAsync();

            if (allAuthors.Any())
            {
                var currentYear = DateTime.Now.Year;
                var ages = allAuthors.Select(a => currentYear - a.Birthday.Value.Year).ToList();
                var averageAge = ages.Average();
                var youngerAuthors = allAuthors.Where(a => (currentYear - a.Birthday.Value.Year) < averageAge);

                Console.WriteLine($"Средний возраст авторов: {averageAge:F2} лет");
                foreach (var author in youngerAuthors)
                {
                    var age = currentYear - author.Birthday.Value.Year;
                    Console.WriteLine($"Автор: {author.NameAuthor}, Возраст: {age} лет");
                }
            }

            // 12
            Console.WriteLine("\n=== 12) UPDATE книг ===");
            var bookToUpdate = await context.Books
                .FirstOrDefaultAsync(b => b.CodeAuthor == 56 && b.TitleBook == "Мемуары");

            if (bookToUpdate != null)
            {
                int oldPages = bookToUpdate.Pages ?? 0;
                bookToUpdate.Pages = 300;
                await context.SaveChangesAsync();
                Console.WriteLine($"Книга 'Мемуары' обновлена: страниц {oldPages} -> 300");
            }
            else
            {
                Console.WriteLine("Книга 'Мемуары' с кодом автора 56 не найдена");
            }

            // 13
            Console.WriteLine("\n=== 13) INSERT нового издательства ===");
            var maxCode = await context.PublishingHouses.MaxAsync(ph => (int?)ph.CodePublish) ?? 0;

            var existing = await context.PublishingHouses
                .FirstOrDefaultAsync(ph => ph.Publish == "Наука" && ph.City == "Москва");

            if (existing == null)
            {
                var newPublish = new PublishingHouse
                {
                    CodePublish = maxCode + 1,
                    City = "Москва",
                    Publish = "Наука"
                };

                await context.PublishingHouses.AddAsync(newPublish);
                await context.SaveChangesAsync();
                Console.WriteLine($"Добавлено издательство: Код={newPublish.CodePublish}, Город={newPublish.City}, Название={newPublish.Publish}");
            }
            else
            {
                Console.WriteLine($"Издательство 'Наука' в Москве уже существует (Код={existing.CodePublish})");
            }

            Console.WriteLine("\nВсе задачи выполнены успешно!");
        }
    }

    static async Task FillDatabaseWithFaker()
    {
        using (var db = new BookContextContext())
        {
            // Очистка таблиц
            Console.WriteLine("Очистка таблиц...");
            db.Purchases.RemoveRange(db.Purchases);
            db.Books.RemoveRange(db.Books);
            db.Authors.RemoveRange(db.Authors);
            db.PublishingHouses.RemoveRange(db.PublishingHouses);
            db.Deliveries.RemoveRange(db.Deliveries);
            await db.SaveChangesAsync();

            Console.WriteLine("Добавление авторов...");
            var authors = new List<Author>
            {
                new Author { CodeAuthor = 1, NameAuthor = "Васильев Петр Сидорович", Birthday = new DateTime(1975, 5, 15) },
                new Author { CodeAuthor = 2, NameAuthor = "Григорьев Иван Николаевич", Birthday = new DateTime(1980, 8, 20) },
                new Author { CodeAuthor = 3, NameAuthor = "Волков Александр Сергеевич", Birthday = new DateTime(1990, 3, 10) },
                new Author { CodeAuthor = 4, NameAuthor = "Иванов Сергей Петрович", Birthday = new DateTime(1978, 12, 5) },
                new Author { CodeAuthor = 56, NameAuthor = "Петров Дмитрий Алексеевич", Birthday = new DateTime(1985, 7, 25) }
            };
            db.Authors.AddRange(authors);

            Console.WriteLine("Добавление издательств...");
            var publishers = new List<PublishingHouse>
            {
                new PublishingHouse { CodePublish = 1, Publish = "Московский университет", City = "Москва" },
                new PublishingHouse { CodePublish = 2, Publish = "Питер Софт", City = "Санкт-Петербург" },
                new PublishingHouse { CodePublish = 3, Publish = "Наука и Техника", City = "Москва" },
                new PublishingHouse { CodePublish = 4, Publish = "Софт Пресс", City = "Екатеринбург" },
                new PublishingHouse { CodePublish = 5, Publish = "Книжный мир", City = "Казань" }
            };
            db.PublishingHouses.AddRange(publishers);

            Console.WriteLine("Добавление книг...");
            var books = new List<Book>
            {
                new Book { CodeBook = 1, TitleBook = "Мемуары", Pages = 280, Cost = 500, CodeAuthor = 56, CodePublish = 2 },
                new Book { CodeBook = 2, TitleBook = "Программирование на C#", Pages = 450, Cost = 150, CodeAuthor = 1, CodePublish = 2 },
                new Book { CodeBook = 3, TitleBook = "Базы данных SQL", Pages = 350, Cost = 150, CodeAuthor = 2, CodePublish = 1 },
                new Book { CodeBook = 4, TitleBook = "Софт для бизнеса", Pages = 380, Cost = 150, CodeAuthor = 3, CodePublish = 4 },
                new Book { CodeBook = 5, TitleBook = "Web-разработка", Pages = 500, Cost = 890, CodeAuthor = 4, CodePublish = 3 }
            };
            db.Books.AddRange(books);

            Console.WriteLine("Добавление покупок...");
            var purchases = new List<Purchase>
            {
                new Purchase { CodePurchase = 1, CodeBook = 2, CodeDelivery = 1, DateOrder = new DateTime(2002, 5, 15), Amount = 100 },
                new Purchase { CodePurchase = 2, CodeBook = 3, CodeDelivery = 2, DateOrder = new DateTime(2002, 8, 20), Amount = 50 },
                new Purchase { CodePurchase = 3, CodeBook = 1, CodeDelivery = 1, DateOrder = new DateTime(2003, 3, 10),  Amount = 200 },
                new Purchase { CodePurchase = 4, CodeBook = 4, CodeDelivery = 3, DateOrder = new DateTime(2024, 3, 1),  Amount = 30 },
                new Purchase { CodePurchase = 5, CodeBook = 5, CodeDelivery = 2, DateOrder = new DateTime(2024, 3, 5),Amount = 75 }
            };
            db.Purchases.AddRange(purchases);

            await db.SaveChangesAsync();

            Console.WriteLine("База данных успешно заполнена!");
            Console.WriteLine($"Авторов: {db.Authors.Count()}");
            Console.WriteLine($"Издательств: {db.PublishingHouses.Count()}");
            Console.WriteLine($"Книг: {db.Books.Count()}");
            Console.WriteLine($"Покупок: {db.Purchases.Count()}");
        }
    }
}