using Faker;
using la1b;
using la1b.Models;
using Microsoft.EntityFrameworkCore;

using (BookContextContext db = new BookContextContext())
{
    //Console.WriteLine("Очистка таблиц...");
    //db.Purchases.RemoveRange(db.Purchases);
    //db.Books.RemoveRange(db.Books);
    //db.Authors.RemoveRange(db.Authors);
    //db.PublishingHouses.RemoveRange(db.PublishingHouses);
    //db.SaveChanges();

    //Console.WriteLine("Добавление авторов...");
    //Author author1 = new Author { CodeAuthor = 1, NameAuthor = "Васильев Петр Сидорович", Birthday = new DateTime(1975, 5, 15) };
    //Author author2 = new Author { CodeAuthor = 2, NameAuthor = "Григорьев Иван Николаевич", Birthday = new DateTime(1980, 8, 20) };
    //Author author3 = new Author { CodeAuthor = 3, NameAuthor = "Волков Александр Сергеевич", Birthday = new DateTime(1990, 3, 10) };
    //Author author4 = new Author { CodeAuthor = 4, NameAuthor = "Иванов Сергей Петрович", Birthday = new DateTime(1978, 12, 5) };
    //Author author56 = new Author { CodeAuthor = 56, NameAuthor = "Петров Дмитрий Алексеевич", Birthday = new DateTime(1985, 7, 25) };

    //db.Authors.Add(author1);
    //db.Authors.Add(author2);
    //db.Authors.Add(author3);
    //db.Authors.Add(author4);
    //db.Authors.Add(author56);
    //db.SaveChanges();

    //Console.WriteLine("Добавление издательств...");
    //PublishingHouse ph1 = new PublishingHouse { CodePublish = 1, Publish = "Московский университет", City = "Москва" };
    //PublishingHouse ph2 = new PublishingHouse { CodePublish = 2, Publish = "Питер Софт", City = "Санкт-Петербург" };
    //PublishingHouse ph3 = new PublishingHouse { CodePublish = 3, Publish = "Наука и Техника", City = "Москва" };
    //PublishingHouse ph4 = new PublishingHouse { CodePublish = 4, Publish = "Софт Пресс", City = "Екатеринбург" };
    //PublishingHouse ph5 = new PublishingHouse { CodePublish = 5, Publish = "Книжный мир", City = "Казань" };

    //db.PublishingHouses.Add(ph1);
    //db.PublishingHouses.Add(ph2);
    //db.PublishingHouses.Add(ph3);
    //db.PublishingHouses.Add(ph4);
    //db.PublishingHouses.Add(ph5);
    //db.SaveChanges();


    //   Console.WriteLine("Добавление поставщиков...");
    //Delivery del1 = new Delivery { CodeDelivery = 1, NameDelivery = "ООО Книготорг", NameCompany = "Книготорг", Phone = "1236785" };
    //Delivery del2 = new Delivery { CodeDelivery = 2, NameDelivery = "ЗАО Буква", NameCompany = "Буква", Phone = "2348578" };
    //Delivery del3 = new Delivery { CodeDelivery = 3, NameDelivery = "ИП Иванов", NameCompany = "Книжный мир", Phone = "123544" };

    //db.Deliveries.Add(del1);
    //db.Deliveries.Add(del2);
    //db.Deliveries.Add(del3);
    //db.SaveChanges();

    //Console.WriteLine("Добавление книг...");
    //Book book1 = new Book { CodeBook = 1, TitleBook = "Мемуары", Pages = 280, Cost = 500, CodeAuthor = 56, CodePublish = 2 };
    //Book book2 = new Book { CodeBook = 2, TitleBook = "Программирование на C#", Pages = 450, Cost = 150, CodeAuthor = 1, CodePublish = 2 };
    //Book book3 = new Book { CodeBook = 3, TitleBook = "Базы данных SQL", Pages = 350, Cost = 150, CodeAuthor = 2, CodePublish = 1 };
    //Book book4 = new Book { CodeBook = 4, TitleBook = "Софт для бизнеса", Pages = 380, Cost = 150, CodeAuthor = 3, CodePublish = 4 };
    //Book book5 = new Book { CodeBook = 5, TitleBook = "Web-разработка", Pages = 500, Cost = 890, CodeAuthor = 4, CodePublish = 3 };

    //db.Books.Add(book1);
    //db.Books.Add(book2);
    //db.Books.Add(book3);
    //db.Books.Add(book4);
    //db.Books.Add(book5);
    //db.SaveChanges();

    //Console.WriteLine("Добавление покупок...");
    //Purchase purchase1 = new Purchase { CodePurchase = 1, CodeBook = 2, CodeDelivery = 1, DateOrder = new DateTime(2002, 5, 15), Amount = 100 };
    //Purchase purchase2 = new Purchase { CodePurchase = 2, CodeBook = 3, CodeDelivery = 2, DateOrder = new DateTime(2002, 8, 20), Amount = 50 };
    //Purchase purchase3 = new Purchase { CodePurchase = 3, CodeBook = 1, CodeDelivery = 1, DateOrder = new DateTime(2003, 3, 10), Amount = 200 };
    //Purchase purchase4 = new Purchase { CodePurchase = 4, CodeBook = 4, CodeDelivery = 3, DateOrder = new DateTime(2024, 3, 1), Amount = 30 };
    //Purchase purchase5 = new Purchase { CodePurchase = 5, CodeBook = 5, CodeDelivery = 2, DateOrder = new DateTime(2024, 3, 5), Amount = 75 };

    //db.Purchases.Add(purchase1);
    //db.Purchases.Add(purchase2);
    //db.Purchases.Add(purchase3);
    //db.Purchases.Add(purchase4);
    //db.Purchases.Add(purchase5);
    //db.SaveChanges();

    Console.WriteLine("База данных успешно заполнена!");
    Console.WriteLine($"Авторов: {db.Authors.Count()}");
    Console.WriteLine($"Издательств: {db.PublishingHouses.Count()}");
    Console.WriteLine($"Книг: {db.Books.Count()}");
    Console.WriteLine($"Покупок: {db.Purchases.Count()}");
}

// 1. Сортировка книг
using (BookContextContext db = new BookContextContext())
{
    Console.WriteLine("\n 1) Сортировка книг");

    var books1 = db.Books.OrderBy(b => b.TitleBook).ThenByDescending(b => b.Pages)
        .Select(b => new { b.CodeBook, b.TitleBook, b.Pages });

    foreach (var book in books1)
    {
        Console.WriteLine($"Код: {book.CodeBook}, Название: {book.TitleBook}, Страниц: {book.Pages}");
    }

}

// 2. Соединение таблиц - книги с поставщиками
using (BookContextContext db = new BookContextContext())
{
    Console.WriteLine("\n 2) Книги с поставщиками");

    var purchases2 = from p in db.Purchases
                     join b in db.Books on p.CodeBook equals b.CodeBook
                     join d in db.Deliveries on p.CodeDelivery equals d.CodeDelivery
                     select new { b.TitleBook, b.Pages, d.NameDelivery };

    foreach (var item in purchases2.Distinct())
    {
        Console.WriteLine($"Книга: {item.TitleBook}, Страниц: {item.Pages}, Поставщик: {item.NameDelivery}");
    }
}

// 3. Фильтрация - издательства не из Москвы
using (BookContextContext db = new BookContextContext())
{
    Console.WriteLine("\n 3) Издательства не из Москвы");

    var publishers1 = db.PublishingHouses.Where(ph => ph.City != "Москва").Select(ph => ph.Publish);

    foreach (var publish in publishers1)
    {
        Console.WriteLine($"Издательство: {publish}");
    }

    var publishers2 = from ph in db.PublishingHouses
                      where ph.City != "Москва"
                      select ph.Publish;

    foreach (var publish in publishers2)
    {
        Console.WriteLine($"Издательство: {publish}");
    }
}

// 4. Like - авторы на буквы В-Г
using (BookContextContext db = new BookContextContext())
{
    Console.WriteLine("\n 4) Авторы на буквы В-Г");

    var authors1 = db.Authors
        .Where(a => EF.Functions.Like(a.NameAuthor, "В%") || EF.Functions.Like(a.NameAuthor, "Г%"))
        .Select(a => a.NameAuthor);

    foreach (var author in authors1)
    {
        Console.WriteLine($"Автор: {author}");
    }

    var authors2 = from a in db.Authors
                   where EF.Functions.Like(a.NameAuthor, "В%") || EF.Functions.Like(a.NameAuthor, "Г%")
                   select a.NameAuthor;

    foreach (var author in authors2)
    {
        Console.WriteLine($"Автор: {author}");
    }
}

// 5. Contains - издательства с 'софт' в названии
using (BookContextContext db = new BookContextContext())
{
    Console.WriteLine("\n 5) Издательства с 'софт' в названии");

    var publishers = db.PublishingHouses
        .Where(ph => ph.Publish.Contains("софт"))
        .Select(ph => ph.Publish);

    foreach (var publish in publishers)
    {
        Console.WriteLine($"Издательство: {publish}");
    }
}

// 6. Фильтрация по дате
using (BookContextContext db = new BookContextContext())
{
    Console.WriteLine("\n 6) Поставки за 2002-2003 гг.");

    var startDate = new DateTime(2002, 1, 1);
    var endDate = new DateTime(2003, 12, 31);

    var purchases = from p in db.Purchases
                    join d in db.Deliveries on p.CodeDelivery equals d.CodeDelivery
                    join b in db.Books on p.CodeBook equals b.CodeBook
                    where p.DateOrder >= startDate && p.DateOrder <= endDate
                    select new { d.NameCompany, b.TitleBook };

    foreach (var item in purchases.Distinct())
    {
        Console.WriteLine($"Поставщик: {item.NameCompany}, Книга: {item.TitleBook}");
    }
}

// 7. Вычисляемое поле
using (BookContextContext db = new BookContextContext())
{
    Console.WriteLine("\n 7) Стоимость страницы книги");

    var books = db.Books
        .Where(b => b.Pages > 0 && b.Cost > 0)
        .Select(b => new
        {
            b.TitleBook,
            b.Pages,
            b.Cost,
            CostPerPage = b.Cost / b.Pages
        });

    foreach (var book in books)
    {
        Console.WriteLine($"Книга: {book.TitleBook}, Страниц: {book.Pages}, Цена: {book.Cost} руб., Стоимость страницы: {book.CostPerPage:F2} руб.");
    }
}

// 8. FirstOrDefault - минимальная стоимость
using (BookContextContext db = new BookContextContext())
{
    Console.WriteLine("\n 8) Поставка с минимальной стоимостью");

    var minPurchase = db.Purchases
        .Join(db.Books,
            p => p.CodeBook,
            b => b.CodeBook,
            (p, b) => new
            {
                p.CodePurchase,
                p.CodeBook,
                p.CodeDelivery,
                p.DateOrder,
                p.TypePurchase,
                p.Amount,
                b.TitleBook,
                b.Cost,
                TotalCost = b.Cost * p.Amount
            })
        .OrderBy(p => p.TotalCost)
        .FirstOrDefault();

    if (minPurchase != null)
    {
        Console.WriteLine($"Код поставки: {minPurchase.CodePurchase}, Код книги: {minPurchase.CodeBook}, Код доставки: {minPurchase.CodeDelivery}");
        Console.WriteLine($"Дата заказа: {minPurchase.DateOrder}, Тип покупки: {minPurchase.TypePurchase}");
        Console.WriteLine($"Количество: {minPurchase.Amount}, Название книги: {minPurchase.TitleBook}");
        Console.WriteLine($"Цена книги: {minPurchase.Cost} руб., Минимальная общая стоимость: {minPurchase.TotalCost} руб.");
    }
}

// 9. Any - сделки за последний месяц
using (BookContextContext db = new BookContextContext())
{
    Console.WriteLine("\n 9) Сделки за последний месяц");

    var lastMonth = DateTime.Now.AddMonths(-1);
    var purchases = db.Purchases.Where(p => p.DateOrder >= lastMonth);

    if (purchases.Any())
    {
        foreach (var purchase in purchases)
        {
            Console.WriteLine($"Код покупки: {purchase.CodePurchase}, Код книги: {purchase.CodeBook}, Код доставки: {purchase.CodeDelivery}");
            Console.WriteLine($"Дата заказа: {purchase.DateOrder:yyyy-MM-dd}, Тип покупки: {purchase.TypePurchase}, Количество: {purchase.Amount}");
        }
    }
    else
    {
        Console.WriteLine($"Нет сделок за последний месяц (после {lastMonth:yyyy-MM-dd})");
    }
}

// 10. Distinct
using (BookContextContext db = new BookContextContext())
{
    Console.WriteLine("\n 10) Издательства с книгами по цене 150 руб.");

    var publishers = (from b in db.Books
                      join ph in db.PublishingHouses on b.CodePublish equals ph.CodePublish
                      where b.Cost == 150
                      select ph.Publish).Distinct();

    foreach (var publish in publishers)
    {
        Console.WriteLine($"Издательство: {publish}");
    }
}

// 11. Агрегатные функции - средний возраст
using (BookContextContext db = new BookContextContext())
{
    Console.WriteLine("\n 11) Авторы младше среднего возраста");

    var authors = db.Authors.Where(a => a.Birthday != null);

    if (authors.Any())
    {
        var currentYear = DateTime.Now.Year;
        var averageAge = authors.Average(a => currentYear - a.Birthday.Value.Year);

        Console.WriteLine($"Средний возраст авторов: {averageAge:F2} лет");

        var youngerAuthors = from a in authors
                             let age = currentYear - a.Birthday.Value.Year
                             where age < averageAge
                             select new { a.NameAuthor, Age = age };

        foreach (var author in youngerAuthors)
        {
            Console.WriteLine($"Автор: {author.NameAuthor}, Возраст: {author.Age} лет");
        }
    }
}

// 12. Update
using (BookContextContext db = new BookContextContext())
{
    Console.WriteLine("\n 12) UPDATE книг");

    var book = db.Books.FirstOrDefault(b => b.CodeAuthor == 56 && b.TitleBook == "Мемуары");

    if (book != null)
    {
        int oldPages = book.Pages ?? 0;
        book.Pages = 300;
        db.SaveChanges();
        Console.WriteLine($"Книга 'Мемуары' обновлена: страниц {oldPages} -> 300");
    }
    else
    {
        Console.WriteLine("Книга 'Мемуары' с кодом автора 56 не найдена");
    }
}

// 13. Insert
using (BookContextContext db = new BookContextContext())
{
    Console.WriteLine("\n 13) INSERT нового издательства");

    var maxCode = db.PublishingHouses.Max(ph => (int?)ph.CodePublish) ?? 0;
    var existing = db.PublishingHouses.FirstOrDefault(ph => ph.Publish == "Наука" && ph.City == "Москва");

    if (existing == null)
    {
        PublishingHouse newPublish = new PublishingHouse
        {
            CodePublish = maxCode + 1
        };
   }
}
