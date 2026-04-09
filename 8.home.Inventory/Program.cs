using _8.home.Inventory;


   
    Inventory<Product> productStock = new Inventory<Product>();
    Product p1 = new Product { Name = "Laptop", Price = 1500 };
    Product p2 = new Product { Name = "Mouse", Price = 25 };
    Product p3 = new Product { Name = "Keyboard", Price = 50 };

    productStock.AddItem(p1);
    productStock.AddItem(p2);
    productStock.AddItem(p3);

    productStock.RemoveItem(p2); 
    productStock.GetAllItems();

    Console.WriteLine($"Index 0-da olan məhsul: {productStock.FindByIndex(0)}");

    Console.WriteLine("***************************");

   
    Inventory<User> userList = new Inventory<User>();
    userList.AddItem(new User { Username = "ali_01", Age = 20 });
    userList.AddItem(new User { Username = "veli_02", Age = 25 });
    userList.AddItem(new User { Username = "aygun_03", Age = 22 });

    userList.GetAllItems();

    var user = userList.FindByIndex(1);
    Console.WriteLine($"Index 1-dəki istifadəçi: {user}");

    Console.ReadLine(); 

