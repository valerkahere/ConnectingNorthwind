using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace ConnectingNorthwind_old2
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        NorthWindEntities db = new NorthWindEntities();
        public MainWindow()
        {
            InitializeComponent();
        }

        // Ex1
        private void btnQueryEx1_Click(object sender, RoutedEventArgs e)
        {
            var query =
                from c in db.Customers
                select c.ContactName;

            lbxCustomersEx1.Items.Clear();
            lbxCustomersEx1.ItemsSource = query.ToList();
        }

        // Ex2
        private void btnQueryEx2_Click(object sender, RoutedEventArgs e)
        {
            var query =
                from c in db.Customers
                select c;

            dgCustomersEx2.Items.Clear();
            dgCustomersEx2.ItemsSource = query.ToList();
        }

        // Ex3
        private void btnQueryEx3_Click(object sender, RoutedEventArgs e)
        {
            var query =
                from o in db.Orders
                where o.Customer.City.Equals("London")
                || o.Customer.City.Equals("Paris")
                || o.Customer.City.Equals("USA")
                orderby o.Customer.CompanyName
                select new
                {
                    CustomerName = o.Customer.CompanyName,
                    City = o.Customer.City,
                    Address = o.ShipAddress,
                };

            dgCustomersEx3.Items.Clear();
            dgCustomersEx3.ItemsSource = query.ToList().Distinct();
        }

        // Ex4
        private void btnQueryEx4_Click(object sender, RoutedEventArgs e)
        {
            var query =
                from p in db.Products
                where p.Category.CategoryName.Equals("Beverages")
                && p.UnitPrice > 100
                orderby p.ProductID descending
                select new
                {
                    p.ProductID,
                    p.ProductName,
                    p.Category.CategoryName,
                    p.UnitPrice,
                };

            dgCustomersEx4.ItemsSource = query.ToList().Distinct();
        }

        // Ex5
        private void btnQueryEx5_Click(object sender, RoutedEventArgs e)
        {
            Product p = new Product()
            {
                ProductName = "sadfsadfasddf",
                UnitPrice = 12.49m,
                CategoryID = 1,
            };

            db.Products.Add(p);
            db.SaveChanges();
            ShowProducts(dgCustomersEx5);
        }

        // Ex6
        private void btnQueryEx6_Click(object sender, RoutedEventArgs e)
        {
            Product p1 =
                (db.Products
                .Where(p => p.ProductName.StartsWith("Kick"))
                .Select(p => p)).First();

            p1.UnitPrice = 200m;

            db.SaveChanges();
            ShowProducts(dgCustomersEx6);
        }



        // Ex7
        private void btnQueryEx7_Click(object sender, RoutedEventArgs e)
        {
            var products =
                from p in db.Products
                where p.ProductName.StartsWith("Kick")
                select p;

            foreach (var p in products)
            {
                p.UnitPrice = 100m;
            }

            db.SaveChanges();
            ShowProducts(dgCustomersEx7);
        }





        // Ex8
        private void btnQueryEx8_Click(object sender, RoutedEventArgs e)
        {
            var products =
                from p in db.Products
                where p.ProductName.StartsWith("Kick")
                select p;
            var oneProduct = products.FirstOrDefault();

            db.Products.Remove(oneProduct);
            db.SaveChanges();
            ShowProducts(dgCustomersEx8);
        }

        // Ex9
        private void btnQueryEx9_Click(object sender, RoutedEventArgs e)
        {
            var query = db.Customers_By_City("London");
            dgCustomersEx9.ItemsSource = query.ToList();
        }

        private void ShowProducts(DataGrid currentGrid)
        {
            var query =
                from p in db.Products
                where p.Category.CategoryName.Equals("Beverages")
                orderby p.ProductID descending
                select new
                {
                    p.ProductID,
                    p.ProductName,
                    p.Category.CategoryName,
                    p.UnitPrice,
                };
            currentGrid.ItemsSource = query.ToList();
        }

    }
}
