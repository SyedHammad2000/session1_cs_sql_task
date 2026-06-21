
// public class Book
// {
//     public int id { get; set; }
//     public string name { get; set; }
//     public int year { get; set; }
//     public int pagecount { get; set; }
//     public int authorId { get; set; }

//     public Author Author { get; set; }
// }

// public class Author
// {
//     public int authorId { get; set; }
//     public string name { get; set; }

//     ICollection<Book> books { get; set; } = new List<Book>();

// }

// public class Tag
// {
//     public int id { get; set; }
//     public string tagname { get; set; }
// }
// public class BookTag
// {
//     public int id { get; set; }



// }

// public static class InMemoryStore
// {
//     public static List<Author> authors = new()
//         {
//             new Author() { authorId = 1, name = "hammad" },
//             new Author() { authorId = 2, name = "Daniyal" },
//             new Author() { authorId = 3, name = "Abd" },
//         };





//     public static List<Book> books = new()
//         {
//             new Book {id=1,name ="Harry Potter",year=2008,pagecount=200,authorId=2},
//             new Book {id=2,name ="Harry Potter2",year=2009,pagecount=280,authorId=2},
//             new Book {id=3,name ="Harry Potter3",year=2010,pagecount=190,authorId=2},
//             new Book {id=4,name ="Stuart Little1",year=2011,pagecount=195,authorId=1},
//             new Book {id=5,name ="Stuart Little2",year=2012,pagecount=192,authorId=1},
//             new Book {id=6,name ="Stuart Little3",year=2019,pagecount=210,authorId=1},
//             new Book {id=7,name ="LOTD2",year=2020,pagecount=211,authorId=3},
//             new Book {id=8,name ="LOTD3",year=2021,pagecount=212,authorId=3},
//         };

// }

// public interface IBookService
// {
//     List<Book> GetAll();
//     Book GetById(int id);
//     void Create(Book book);
//     void Update(Book book);
//     void Delete(int id);
// }

// public class BookService : IBookService
// {
//     public List<Book> GetAll()
//     {
//         return InMemoryStore.books;
//     }

//     public Book GetById(int id)
//     {
//         return InMemoryStore.books
//             .FirstOrDefault(b => b.id == id);
//     }

//     public void Create(Book book)
//     {
//         book.id = InMemoryStore.books.Max(b => b.id) + 1;

//         InMemoryStore.books.Add(book);
//     }

//     public void Update(Book book)
//     {
//         var existing = InMemoryStore.books
//             .FirstOrDefault(b => b.id == book.id);

//         if (existing != null)
//         {
//             existing.name = book.name;
//             existing.year = book.year;
//             existing.pagecount = book.pagecount;
//             existing.authorId = book.authorId;
//             existing.Author = book.Author;
//         }
//     }

//     public void Delete(int id)
//     {
//         var book = InMemoryStore.books
//             .FirstOrDefault(b => b.id == id);

//         if (book != null)
//         {
//             InMemoryStore.books.Remove(book);
//         }
//     }
// }






// class Program
// {
//     public static void Main()
//     {

        //         foreach(var author in InMemoryStore.authors)
        //         {
        //             Console.WriteLine($"{author.name} {author.authorId}");
        //         }


        //         foreach(var item in InMemoryStore.books)
        //         {
        //             var auth = InMemoryStore.authors.FirstOrDefault(x=>x.authorId==item.authorId);
        //                 Console.WriteLine($"{auth?.name} {item.name}");
        //         }

        //     //filter by author
        //         var booksbyauthor = InMemoryStore.books.Where(x=>x.authorId==2);
        //         foreach(var book in booksbyauthor)
        //         {
        //             Console.WriteLine($"Filter By Author {book.name}");

        //         }

        //         // Sort By Title
        //         var titles = InMemoryStore.books.Select(x=>x.name).OrderBy(name=>name);
        //         foreach(var title in titles)
        // {
        //     Console.WriteLine($"Sorted By Name ASC: {title}");
        // }


        // // Group Book By Author

        //  var groups = InMemoryStore.books.GroupBy(x=>x.authorId);
        //  foreach(var group in groups)
        //         {
        //             Console.WriteLine($"Group By Author:{group}");

        //             foreach(var book in group)
        //             {
        //                 Console.WriteLine($"Book{book.name}");
        //             }
        //         }

        //         var averagePages = InMemoryStore.books
        //     .Average(b => b.pagecount);

        // Console.WriteLine($"Average Pages: {averagePages}");


        // var hasLargeBook = InMemoryStore.books
        //     .Any(b => b.pagecount > 500);

        // Console.WriteLine(hasLargeBook);

        //   var book_ = InMemoryStore.books
        //     .FirstOrDefault(b => b.id == 3);

        // if(book_ != null)
        // {
        //     Console.WriteLine(book_?.name);
        // }


        // //  Join 
        // var innerJoin = InMemoryStore.books.Join(InMemoryStore.authors, book => book.authorId, author => author.authorId, (book, author) => new
        // {
        //     Book = book.name,
        //     Author=author.name
        // });
        // foreach(var item_ in innerJoin)
        // {
        //     Console.WriteLine($"{item_.Book} - {item_.Author}");
        // }


        // var longestBooks = InMemoryStore.books
        //     .OrderByDescending(b => b.pagecount).Take(3);

        // foreach(var book in longestBooks)
        // {
        //     Console.WriteLine($"{book.name} - {book.pagecount}");
        // }



        // IBookService bookService = new BookService();

        // Get All
//         var books = bookService.GetAll();

//         foreach (var b in books)
//         {
//             Console.WriteLine(b.name);
//         }

//         // Get By Id
//         var book1 = bookService.GetById(2);
//         Console.WriteLine(book1?.name);

//         bookService.Create(new Book
//         {
//             name = "New Book",
//             year = 2026,
//             pagecount = 300,
//             authorId = 1
//         });

//         foreach (var b in bookService.GetAll())
//         {
//             Console.WriteLine($"{b.id} - {b.name}");
//         }

//         // Update book
//         bookService.Update(new Book
//         {
//             id = 1,
//             name = "Updated Book Name",
//             year = 2025,
//             pagecount = 999,
//             authorId = 2
//         });

//         bookService.Delete(2);

        
//         foreach (var b in bookService.GetAll())
//         {
//             Console.WriteLine($"{b.id} - {b.name}");
//         }



//     }
// }
