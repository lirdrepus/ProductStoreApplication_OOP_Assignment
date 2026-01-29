using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductStoreApplication
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //call the method InputValue to prompt the user for the number of Products
            Console.WriteLine("For the number of products,");
            int numberOfProducts = InputValue(1, 30);

            //call the method GetProductData to create an array of Products
            Product[] products = new Product[numberOfProducts];

            //call the method GetProductData to create an array of Products.
            GetProductData(products);
            Console.WriteLine("\nAll products entered. Here is the list:");

            //call the method DisplayAllProducts to display all Products in the array
            DisplayAllProducts(products);

            //call the method CalculateRevenue to display calculate
            //and display the total revenue generated from the sales of all products in the store.
            double totalRevenue = CalculateRevenue(products);
            Console.WriteLine($"\nRevenue from the sales of all products in total: {totalRevenue:C2}");

            //call the method GetProductLists to allow the user to input a category code
            //and see the information of the category.
            GetProductLists(products);

        }

        //A Method to input an integer number that is
        //between (inclusive) the range of a lower bound and an upper bound
        public static int InputValue(int min, int max)
        {
            int value;
            Console.Write($"Please enter an integer number between {min} and {max}: ");
            while (!int.TryParse(Console.ReadLine(), out value) || value < min || value > max)
            {
                Console.Write($"Invalid input. Please enter a valid number between {min} and {max}: ");
            }
            return value;
        }

        //A Method to check if an input string satisfies the following conditions:
        //the string’s length is 4,
        //the string starts with 1 lowercase character,
        //one hyphen and ends with 2 digits.
        public static bool CheckString(string id)
        {
            if (id.Length != 4 || id[1] != '-' || !char.IsLower(id[0]) || !int.TryParse(id.Substring(2, 2), out _))
            {
                return false;
            }
            return true;
        }

        public static double InputPrice()
        {
            double price;
            Console.Write("Please enter a product price: ");
            while (!double.TryParse(Console.ReadLine(), out price) || price <= 0)
            {
                Console.Write("Invalid input. Please enter a valid product price greater than 0: ");
            }
            return price;
        }

        //A Method to fill an array of products.
        private static void GetProductData(Product[] products)
        {
            for (int i = 0; i < products.Length; i++)
            {
                products[i] = new Product(); 

                Console.Write("Please enter the product ID with 1 lowercase character, one hyphen(-) and ends with 2 digits: ");
                string id = Console.ReadLine();

                while (!CheckString(id))
                {
                    Console.WriteLine("Invalid product ID format. Please try again with this format (z-00):");
                    id = Console.ReadLine();
                }

                products[i].ProductID = id;

                Console.Write("Please enter the product name: ");
                products[i].ProductName = Console.ReadLine();

                Console.WriteLine("For the quantity of product,");
                products[i].ProductQuantity = InputValue(0, 10000);

                products[i].ProductPrice = InputPrice();
            }
        }

        //A Method to display information on all Products that have been entered
        public static void DisplayAllProducts(Product[] products)
        {
            Console.WriteLine("\nProduct Information:");
            foreach (Product product in products)
            {
                Console.WriteLine(product.ToString());
            }
        }

        //A Method to calculate the total revenue generated from the sales of all products in the store.
        public static double CalculateRevenue(Product[] products)
        {
            double totalRevenue = 0;
            foreach (Product product in products)
            {
                totalRevenue += product.ProductPrice * product.ProductQuantity;
            }
            return totalRevenue;
        }

        //A Method to display the valid product categories
        private static void GetProductLists(Product[] products)
        {
            Console.WriteLine("\nAvailable Product Categories:");
            for (int i = 0; i < Product.categoryCodes.Length; i++)
            {
                Console.WriteLine($"{Product.categoryCodes[i]} {Product.categoryNames[i]}");
            }
            while (true)
            {
                //continuously prompts the user for category codes
                Console.Write("\nPlease enter a category code (e, b, a, t, o) or 'q' to quit:");
                string input = Console.ReadLine();
                if (input == "q")
                {
                    Console.WriteLine("Exiting category selection.");
                    break;
                }
                //Appropriate messages are displayed if the entered category code is not a valid code or there is no product in that category.
                if (input.Length != 1 || !Product.categoryCodes.Contains(input + "-"))
                {
                    Console.WriteLine("Invalid category code. Please try again with a lowercase letter in category codes .");
                    continue;
                }

                //displays the information of all products in the category
                int count = 0;
                foreach (Product product in products)
                {
                    if (product.ProductID.StartsWith(input + "-"))
                    {
                        Console.WriteLine(product.ToString());
                        count++;
                    }
                }

                //display the number of products in this category.
                if (count == 0)
                {
                    Console.WriteLine($"No products found in category '{input}'.");
                }
                else
                {
                    Console.WriteLine($"Total number of products in category '{input}': {count}");
                }
            }
        }

        // Create a Product class
        public class Product
        {
            //Two public static arrays that hold codes (categoryCodes)
            //and descriptions of the popular Product categories (categoryNames) managed in a products store
            public static string[] categoryCodes = { "e-", "b-", "a-", "t-", "o-" };
            public static string[] categoryNames = { "Electronics", "Books", "Apparel", "Toys", "Others" };

            //Data fields for product id (productID)
            private string productID;

            //product category name (productCategoryName).
            public string ProductCategoryName { get; private set; }
            public string ProductID
            {
                get
                {
                    return productID;
                }

                set
                {
                    string header = value.Substring(0, 2);
                    string number = value.Substring(2, 2);

                    for (int i = 0; i < categoryCodes.Length - 1; i++)
                    {
                        if (header == categoryCodes[i])
                        {
                            productID = value;
                            ProductCategoryName = categoryNames[i];
                            return;
                        }
                    }

                    header = categoryCodes[4];
                    productID = header + number;
                    ProductCategoryName = categoryNames[4];
                    return;
                }
            }

            //Auto-implemented properties that hold a product’s name (ProductName), product’s quantity (ProductQuantity) and product’s price (ProductPrice).
            public string ProductName { get; set; }
            public int ProductQuantity { get; set; }
            public double ProductPrice { get; set; }

            //Two constructors to create a Product object
            public Product()
            {

            }
            public Product(string id, string name, int quantity, double price)
            {
                this.ProductID = id;
                this.ProductName = name;
                this.ProductQuantity = quantity;
                this.ProductPrice = price;
            }

            //A ToString method to return all information of a product object.
            public override string ToString()
            {
                return String.Format("Product ID: {0}\tName: {1}\tCategory: {2}\tQuantity: {3}\tPrice: {4:C2}",
                                    ProductID,
                                    ProductName,
                                    ProductCategoryName,
                                    ProductQuantity,
                                    ProductPrice);
            }

        }
    }
}
