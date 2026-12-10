// shopping cart
using System;
using System.Collections.Generic;

public class Product
{
    public int productId;
    public string productName;
    public double price;
    public int avlStock;

    public Product(int productId, string productName, double price, int avlStock)
    {
        this.productId = productId;
        this.productName = productName;
        this.price = price;
        this.avlStock = avlStock;
    }
}

public class CartItem
{
    public int productId;
    public string productName;
    public double price;
    public int quantity;
    public double totalPrice;

    public CartItem(int productId, string productName,
                    double price, int quantity)
    {
        this.productId = productId;
        this.productName = productName;
        this.price = price;
        this.quantity = quantity;
        this.totalPrice = price * quantity;
    }
}


class ProductList
{
    List<Product> li = new List<Product>();

    public ProductList()
    {
        li.Add(new Product(1, "Laptop", 50000, 4));
        li.Add(new Product(2, "Mobile", 20000, 6));
        li.Add(new Product(3, "Headphones", 2000, 10));
    }

    public void display()
    {
     

        foreach (Product item in li)
        {
            Console.WriteLine(
                $"ID: {item.productId} | " +
                $"Name: {item.productName} | " +
                $"Price: {item.price} | " +
                $"Stock: {item.avlStock}"
            );
        }
    }

    public Product FindProduct(int id)
    {
        foreach (Product item in li)
        {
            if (item.productId == id)
            {
                return item;
            }
        }

        return null;
    }
}


class creatingCart
{
    List<CartItem> li2 = new List<CartItem>();

   
    public void addProduct(ProductList productList)
    {
        Console.WriteLine("Enter Product ID:");
        int id = int.Parse(Console.ReadLine());

        Product p = productList.FindProduct(id);

        if (p == null)
        {
            Console.WriteLine("Product not found");
            return;
        }

        Console.WriteLine("Enter quantity:");
        int qty = int.Parse(Console.ReadLine());

        if (qty <= 0)
        {
            Console.WriteLine("Quantity must be greater than zero");
            return;
        }

        if (qty > p.avlStock)
        {
            Console.WriteLine("Insufficient stock");
            return;
        }

        CartItem existing = li2.Find(x => x.productId == id);

        if (existing != null)
        {
            existing.quantity += qty;
            existing.totalPrice = existing.quantity * existing.price;
        }
        else
        {
            CartItem c = new CartItem(
                p.productId,
                p.productName,
                p.price,
                qty
            );

            li2.Add(c);
        }

        p.avlStock -= qty;

        Console.WriteLine("Product added to cart successfully!");
    }

    // DISPLAY CART
    public void viewCart()
    {
        if (li2.Count == 0)
        {
            Console.WriteLine("Cart is empty");
            return;
        }

        Console.WriteLine("\n----- YOUR CART -----");

        foreach (CartItem item in li2)
        {
            Console.WriteLine(
                $"ID: {item.productId} | " +
                $"Name: {item.productName} | " +
                $"Price: {item.price} | " +
                $"Quantity: {item.quantity} | " +
                $"Total: {item.totalPrice}"
            );
        }
    }

    // UPDATE PRODUCT QUANTITY
    public void updateProductQuantity(ProductList productList)
    {
        Console.WriteLine("Enter Product ID:");
        int id = int.Parse(Console.ReadLine());

        CartItem item = li2.Find(x => x.productId == id);

        if (item == null)
        {
            Console.WriteLine("Product not found in cart");
            return;
        }

        Console.WriteLine("Enter new quantity:");
        int newQty = int.Parse(Console.ReadLine());

        if (newQty <= 0)
        {
            Console.WriteLine("Quantity must be greater than zero");
            return;
        }

        Product p = productList.FindProduct(id);

        int difference = newQty - item.quantity;

        if (difference > p.avlStock)
        {
            Console.WriteLine("Insufficient stock");
            return;
        }

        p.avlStock -= difference;

        item.quantity = newQty;
        item.totalPrice = item.price * newQty;

        Console.WriteLine("Quantity updated successfully!");
    }

    // REMOVE PRODUCT
    public void removeProduct(ProductList productList)
    {
        Console.WriteLine("Enter Product ID:");
        int id = int.Parse(Console.ReadLine());

        CartItem item = li2.Find(x => x.productId == id);

        if (item == null)
        {
            Console.WriteLine("Product not found in cart");
            return;
        }

        Product p = productList.FindProduct(id);

        p.avlStock += item.quantity;

        li2.Remove(item);

        Console.WriteLine("Product removed successfully!");
    }

    // GENERATE BILL
    public void generateBill()
    {
        if (li2.Count == 0)
        {
            Console.WriteLine("Cart is empty. Cannot generate bill.");
            return;
        }

        double grandTotal = 0;

        Console.WriteLine("\n========== FINAL BILL ==========");

        foreach (CartItem item in li2)
        {
            Console.WriteLine(
                $"{item.productName} x {item.quantity} = {item.totalPrice}"
            );

            grandTotal += item.totalPrice;
        }

       
        Console.WriteLine($"Grand Total: Rs. {grandTotal}");
      
    }
}

// MAIN CLASS
public class HelloWorld
{
    public static void Main(string[] args)
    {
        ProductList productList = new ProductList();
        creatingCart cart = new creatingCart();

        int ch;

        do
        {
           
            Console.WriteLine("1. Display Products");
            Console.WriteLine("2. Add Product to Cart");
            Console.WriteLine("3. View Cart");
            Console.WriteLine("4. Update Product Quantity");
            Console.WriteLine("5. Remove Product");
            Console.WriteLine("6. Generate Bill");
            Console.WriteLine("7. Exit");
            Console.WriteLine("Enter your choice:");

            if (!int.TryParse(Console.ReadLine(), out ch))
            {
                Console.WriteLine("Please enter a valid number");
                continue;
            }

            switch (ch)
            {
                case 1:
                    productList.display();
                    break;

                case 2:
                    cart.addProduct(productList);
                    break;

                case 3:
                    cart.viewCart();
                    break;

                case 4:
                    cart.updateProductQuantity(productList);
                    break;

                case 5:
                    cart.removeProduct(productList);
                    break;

                case 6:
                    cart.generateBill();
                    break;

                case 7:
                    Console.WriteLine("Thank you for shopping!");
                    break;

                default:
                    Console.WriteLine("Invalid choice");
                    break;
            }

        } while (ch != 7);
    }
}
