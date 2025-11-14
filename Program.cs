/*task 1
 Interface tapşırığı
IPayment adlı interface yarat. 
İçində iki metod olsun: Pay(amount) və GetPaymentInfo(). 
Bu interfeysi CardPayment və CashPayment adlı iki sinifdə tətbiq et. 
Əsas metodda bu obyektləri bir listə yığıb hər birinin Pay və GetPaymentInfo metodlarını çağır.
*/
/* task 2
Generics tapşırığı

IRepository<T> adlı generic interface yarat. 
Metodları: Add, Remove, GetAll. Bundan istifadə edən InMemoryRepository<T> adlı sinif yaz. 
Student modeli yarat və Main-də repository üzərindən student obyektlərini əlavə et, sil və nəticəni GetAll ilə geri al.
*/
/*task 3
Delegate tapşırığı

Product modeli yarat. 
ProductFilter adlı delegate yaz və bool qaytarsın. 
FilterProducts(products, filter) adlı metod yaz, daxil olan delegata uyğun məhsulları süzsün. 
Main-də fərqli filter-lər yaradaraq siyahıda müxtəlif kriteriyalara görə filtrasiya et.
 */
namespace classtask5
{
    public delegate bool ProductFilter(Product product);
    //public delegate bool ProductFilter(Product product);
    public class Program
    {
        static void Main(string[] args)
        {
            /* task 1
            List<IPayment> payments = new List<IPayment>
            {
            new CardPayment("1234567890123456"),
            new CashPayment("USD"),
            new CardPayment("9876543210987654"),
            new CashPayment()
            };

            foreach (var payment in payments)
            {
                payment.Pay(155.25);
                Console.WriteLine(payment.GetPaymentInfo());
                Console.WriteLine(new string('-', 40));
            }
            */
            /* task 2
            InMemoryRepository<Student> studentRepository = new InMemoryRepository<Student>();

            //IRepository<Student> studentRepository = new InMemoryRepository<Student>();
            Student student0 = new Student("Nigar", "Abd", 99.9);
            Student student1 = new Student("Mark", "Muxtarov", 98.5);
            Student student2 = new Student("Leman", "Qurbanova", 98.9);

            studentRepository.Add(student0);
            studentRepository.Add(student1);
            studentRepository.Add(student2);

            studentRepository.Remove(student1);

            var allStudents = studentRepository.GetAll();
            foreach (var student in allStudents)
            {
                Console.WriteLine($"Name: {student.Name} Surname: {student.Surname} Average score: {student.Average}");
            }*/
            //task 3
            List<Product> products = new List<Product> {
                new Product("Anna Karenina", "Books", 50.45),
                new Product("1984", "Books", 40.45),
                new Product("MP3 Player", "Device", 199.99),
                new Product("Notebook", "Office", 15.00),
                new Product("Headphones", "Device", 175.55)
            };

            ProductFilter byPrice = product => product.Price > 100;
            ProductFilter byCategory = product => product.Category == "Books";
            var productsbyPrice = Product.FilterProducts(products, byPrice);
            var productsbyCategory = Product.FilterProducts(products, byCategory);
            Console.WriteLine("filter by price");
            foreach (var item in productsbyPrice)
            {
                Console.WriteLine($"name: {item.Name} category: {item.Category} price: {item.Price}");
            }
            Console.WriteLine(new string('-', 50));
            Console.WriteLine("filter by category");
            foreach (var item in productsbyCategory) 
            { 
                Console.WriteLine($"name: {item.Name} category: {item.Category} price: {item.Price}");
            }
        }
    }

    /* task 1
    class CardPayment : IPayment
    {
        public string CardNumber;

        public CardPayment(string cardNumber)
        {
            CardNumber = cardNumber;
        }

        public void Pay(double amount)
        {
            Console.WriteLine($"Paid {amount} USD by card that ends with {CardNumber.Substring(CardNumber.Length - 4)}");
        }

        public string GetPaymentInfo()
        {
            return $"Paid by card that ends with {CardNumber.Substring(CardNumber.Length - 4)}";
        }
    }
    class CashPayment : IPayment
    {
        public string Currency;

        public CashPayment(string currency = "USD")
        {
            Currency = currency;
        }

        public void Pay(decimal amount)
        {
            Console.WriteLine($"Paid by cash {amount} USD ({Currency})");
        }

        public string GetPaymentInfo()
        {
            return $"Paid by cash with currency {Currency}";
        }
    }*/

    /* task 2
    public class InMemoryRepository<T> : IRepository<T>
    {
        List<T> items = new List<T>();

        public void Add(T item)
        {

            items.Add(item);

        }
        public void Remove(T item)
        {

            items.Remove(item);

        }
        public List<T> GetAll()
        {
            return items;
        }
    }

    public class Student
    {
        public string Name;
        public string Surname;
        public double Average;

        public Student(string name, string surname, double average)
        {
            Name = name;
            Surname = surname;
            Average = average;
        }
    }*/

    //task 3
    public class Product
    {
        public string Name;
        public string Category;
        public double Price;
        
        public Product(string name, string category, double price)
        {
            Name = name;
            Category = category;
            Price = price;
            
        }
        public static List<Product> FilterProducts(List<Product> products, ProductFilter productFilter)
        {
            List<Product> filteredProducts = new List<Product>();
            foreach (Product product in products) 
            {
                if (productFilter(product)) 
                { 
                    filteredProducts.Add(product);
                }
            }

            return filteredProducts;
        }
    }
}
