using System;
using System.Windows.Forms;

namespace ContosoOrderMgmt
{
    /// <summary>
    /// Entry point - Contoso Parts Unlimited Order Management System
    /// Originally deployed 2018 by Jim (IT dept, now at another company)
    /// </summary>
    static class Program
    {
        [STAThread]
        static void Main(string[] args)
        {
            // check for console mode (for headless testing)
            if (args.Length > 0 && args[0] == "--console")
            {
                RunConsoleMode();
                return;
            }

            Console.WriteLine("Starting Contoso Parts Unlimited Order Management...");

            // init database
            Database.Initialize();

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }

        static void RunConsoleMode()
        {
            Console.WriteLine("==============================================");
            Console.WriteLine("  CONTOSO PARTS UNLIMITED");
            Console.WriteLine("  Order Management System v2.1");
            Console.WriteLine("  Console Mode (headless)");
            Console.WriteLine("==============================================");
            Console.WriteLine();

            Database.Initialize();
            Console.WriteLine();

            // Dashboard stats
            Console.WriteLine("--- DASHBOARD ---");
            Console.WriteLine("  Customers:     " + Database.GetCustomerCount());
            Console.WriteLine("  Active Orders:  " + Database.GetActiveOrderCount());
            Console.WriteLine("  Total Revenue:  " + Database.GetTotalRevenue().ToString(Globals.CurrencyFormat));
            Console.WriteLine("  Low Stock Items: " + Database.GetLowStockCount());
            Console.WriteLine();

            // Customer list
            Console.WriteLine("--- CUSTOMERS ---");
            var customers = Database.GetAllCustomers();
            Console.WriteLine(String.Format("  {0,-5} {1,-30} {2,-20} {3,-15}",
                "ID", "Company", "Contact", "Phone"));
            Console.WriteLine("  " + new string('-', 70));
            foreach (System.Data.DataRow row in customers.Rows)
            {
                Console.WriteLine(String.Format("  {0,-5} {1,-30} {2,-20} {3,-15}",
                    row["customer_id"], row["company_name"], row["contact_name"], row["phone"]));
            }
            Console.WriteLine();

            // Low stock alerts
            Console.WriteLine("--- LOW STOCK ALERTS ---");
            var lowStock = Database.GetLowStockParts();
            if (lowStock.Rows.Count == 0)
            {
                Console.WriteLine("  No low stock items.");
            }
            else
            {
                Console.WriteLine(String.Format("  {0,-12} {1,-35} {2,-10} {3,-10}",
                    "Part#", "Description", "In Stock", "Reorder@"));
                Console.WriteLine("  " + new string('-', 67));
                foreach (System.Data.DataRow row in lowStock.Rows)
                {
                    Console.WriteLine(String.Format("  {0,-12} {1,-35} {2,-10} {3,-10}",
                        row["part_number"], row["description"],
                        row["qty_on_hand"], row["reorder_level"]));
                }
            }
            Console.WriteLine();

            // Recent orders
            Console.WriteLine("--- RECENT ORDERS (last 10) ---");
            var orders = Database.GetAllOrders();
            Console.WriteLine(String.Format("  {0,-5} {1,-25} {2,-12} {3,-12} {4,12}",
                "ID", "Customer", "Date", "Status", "Amount"));
            Console.WriteLine("  " + new string('-', 66));
            int count = 0;
            foreach (System.Data.DataRow row in orders.Rows)
            {
                if (count >= 10) break;
                Console.WriteLine(String.Format("  {0,-5} {1,-25} {2,-12} {3,-12} {4,12:C2}",
                    row["order_id"], row["company_name"],
                    row["order_date"], row["status"],
                    Convert.ToDecimal(row["total_amount"])));
                count++;
            }
            Console.WriteLine();

            // Sales summary
            Console.WriteLine("--- SALES SUMMARY ---");
            var sales = Database.GetSalesSummary();
            Console.WriteLine(String.Format("  {0,-30} {1,-8} {2,12}",
                "Customer", "Orders", "Total Sales"));
            Console.WriteLine("  " + new string('-', 50));
            foreach (System.Data.DataRow row in sales.Rows)
            {
                Console.WriteLine(String.Format("  {0,-30} {1,-8} {2,12:C2}",
                    row["Customer"], row["OrderCount"],
                    Convert.ToDecimal(row["TotalSales"])));
            }
            Console.WriteLine();

            // Inventory report
            Console.WriteLine("--- INVENTORY REPORT ---");
            var inventory = Database.GetInventoryReport();
            Console.WriteLine(String.Format("  {0,-12} {1,-30} {2,-10} {3,-8} {4,-8} {5,10}",
                "Part#", "Description", "Category", "Stock", "Status", "Price"));
            Console.WriteLine("  " + new string('-', 78));
            foreach (System.Data.DataRow row in inventory.Rows)
            {
                Console.WriteLine(String.Format("  {0,-12} {1,-30} {2,-10} {3,-8} {4,-8} {5,10:C2}",
                    row["PartNumber"], row["Description"], row["Category"],
                    row["InStock"], row["StockStatus"],
                    Convert.ToDecimal(row["UnitPrice"])));
            }
            Console.WriteLine();

            // Order status summary
            Console.WriteLine("--- ORDER STATUS SUMMARY ---");
            var statusReport = Database.GetOrderStatusReport();
            Console.WriteLine(String.Format("  {0,-15} {1,-10} {2,12}",
                "Status", "Count", "Value"));
            Console.WriteLine("  " + new string('-', 37));
            foreach (System.Data.DataRow row in statusReport.Rows)
            {
                Console.WriteLine(String.Format("  {0,-15} {1,-10} {2,12:C2}",
                    row["Status"], row["Count"],
                    Convert.ToDecimal(row["TotalValue"])));
            }
            Console.WriteLine();

            Console.WriteLine("==============================================");
            Console.WriteLine("  Console mode complete. All systems nominal.");
            Console.WriteLine("==============================================");
        }
    }
}
