using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using Microsoft.Data.Sqlite;

namespace ContosoOrderMgmt
{
    /// <summary>
    /// Database helper class - handles all SQL operations
    /// Originally written for SQL Server, ported to SQLite by Dave (2023)
    /// WARNING: Do not refactor - the reports depend on exact column names
    /// </summary>
    public static class Database
    {
        private static string _connectionString;

        public static void Initialize()
        {
            string dbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, Globals.DbPath);
            _connectionString = "Data Source=" + dbPath;

            if (!File.Exists(dbPath))
            {
                CreateDatabase();
                SeedData();
            }

            Globals.IsInitialized = true;
            Console.WriteLine("Database initialized: " + dbPath);
        }

        public static SqliteConnection GetConnection()
        {
            var conn = new SqliteConnection(_connectionString);
            conn.Open();
            return conn;
        }

        // WARNING: yes this is SQL injection vulnerable, we know
        // TODO: use parameters "when we have time"
        public static DataTable Query(string sql)
        {
            var dt = new DataTable();
            try
            {
                using (var conn = GetConnection())
                {
                    using (var cmd = new SqliteCommand(sql, conn))
                    {
                        using (var reader = cmd.ExecuteReader())
                        {
                            dt.Load(reader);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("SQL ERROR: " + ex.Message);
                Console.WriteLine("Query was: " + sql);
            }
            return dt;
        }

        public static int Execute(string sql)
        {
            try
            {
                using (var conn = GetConnection())
                {
                    using (var cmd = new SqliteCommand(sql, conn))
                    {
                        return cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("SQL ERROR: " + ex.Message);
                Console.WriteLine("Query was: " + sql);
                return -1;
            }
        }

        public static object Scalar(string sql)
        {
            try
            {
                using (var conn = GetConnection())
                {
                    using (var cmd = new SqliteCommand(sql, conn))
                    {
                        return cmd.ExecuteScalar();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("SQL ERROR: " + ex.Message);
                return null;
            }
        }

        #region Customer Operations

        public static DataTable GetAllCustomers()
        {
            return Query("SELECT * FROM Customers ORDER BY company_name");
        }

        public static DataTable SearchCustomers(string searchText)
        {
            // TODO: fix SQL injection
            return Query("SELECT * FROM Customers WHERE company_name LIKE '%" + searchText + "%' OR contact_name LIKE '%" + searchText + "%' ORDER BY company_name");
        }

        public static DataRow GetCustomer(int id)
        {
            var dt = Query("SELECT * FROM Customers WHERE customer_id = " + id);
            if (dt.Rows.Count > 0) return dt.Rows[0];
            return null;
        }

        public static int AddCustomer(string companyName, string contactName, string phone,
            string email, string address, string city, string state, string zip)
        {
            string sql = "INSERT INTO Customers (company_name, contact_name, phone, email, address, city, state, zip_code, created_date) "
                + "VALUES ('" + companyName.Replace("'", "''") + "', '"
                + contactName.Replace("'", "''") + "', '"
                + phone + "', '" + email + "', '"
                + address.Replace("'", "''") + "', '"
                + city.Replace("'", "''") + "', '"
                + state + "', '" + zip + "', '"
                + DateTime.Now.ToString(Globals.DateFormat) + "')";
            Execute(sql);
            var result = Scalar("SELECT last_insert_rowid()");
            return Convert.ToInt32(result);
        }

        public static void UpdateCustomer(int id, string companyName, string contactName,
            string phone, string email, string address, string city, string state, string zip)
        {
            string sql = "UPDATE Customers SET "
                + "company_name = '" + companyName.Replace("'", "''") + "', "
                + "contact_name = '" + contactName.Replace("'", "''") + "', "
                + "phone = '" + phone + "', "
                + "email = '" + email + "', "
                + "address = '" + address.Replace("'", "''") + "', "
                + "city = '" + city.Replace("'", "''") + "', "
                + "state = '" + state + "', "
                + "zip_code = '" + zip + "' "
                + "WHERE customer_id = " + id;
            Execute(sql);
        }

        #endregion

        #region Parts/Inventory Operations

        public static DataTable GetAllParts()
        {
            return Query("SELECT * FROM Parts WHERE is_active = 1 ORDER BY part_number");
        }

        public static DataTable SearchParts(string searchText)
        {
            return Query("SELECT * FROM Parts WHERE is_active = 1 AND (part_number LIKE '%" + searchText + "%' OR description LIKE '%" + searchText + "%') ORDER BY part_number");
        }

        public static DataTable GetLowStockParts()
        {
            return Query("SELECT * FROM Parts WHERE is_active = 1 AND qty_on_hand <= reorder_level ORDER BY qty_on_hand");
        }

        public static DataRow GetPart(int id)
        {
            var dt = Query("SELECT * FROM Parts WHERE part_id = " + id);
            if (dt.Rows.Count > 0) return dt.Rows[0];
            return null;
        }

        public static void UpdatePartStock(int partId, int newQty)
        {
            Execute("UPDATE Parts SET qty_on_hand = " + newQty + " WHERE part_id = " + partId);
        }

        public static int AddPart(string partNumber, string description, string category,
            decimal unitPrice, int qtyOnHand, int reorderLevel, string supplier)
        {
            string sql = "INSERT INTO Parts (part_number, description, category, unit_price, qty_on_hand, reorder_level, supplier, is_active) "
                + "VALUES ('" + partNumber + "', '" + description.Replace("'", "''") + "', '"
                + category + "', " + unitPrice + ", " + qtyOnHand + ", "
                + reorderLevel + ", '" + supplier.Replace("'", "''") + "', 1)";
            Execute(sql);
            return Convert.ToInt32(Scalar("SELECT last_insert_rowid()"));
        }

        #endregion

        #region Order Operations

        public static DataTable GetAllOrders()
        {
            return Query(@"SELECT o.*, c.company_name 
                FROM Orders o 
                LEFT JOIN Customers c ON o.customer_id = c.customer_id 
                ORDER BY o.order_date DESC");
        }

        public static DataTable GetOrdersByCustomer(int customerId)
        {
            return Query("SELECT * FROM Orders WHERE customer_id = " + customerId + " ORDER BY order_date DESC");
        }

        public static DataTable GetOrderDetails(int orderId)
        {
            return Query(@"SELECT od.*, p.part_number, p.description 
                FROM OrderDetails od 
                LEFT JOIN Parts p ON od.part_id = p.part_id 
                WHERE od.order_id = " + orderId);
        }

        public static int CreateOrder(int customerId, string notes)
        {
            string sql = "INSERT INTO Orders (customer_id, order_date, status, total_amount, notes, created_by) "
                + "VALUES (" + customerId + ", '"
                + DateTime.Now.ToString(Globals.DateFormat) + "', 'PENDING', 0, '"
                + notes.Replace("'", "''") + "', '" + Globals.CurrentUser + "')";
            Execute(sql);
            int orderId = Convert.ToInt32(Scalar("SELECT last_insert_rowid()"));
            Globals.LastOrderId = orderId;
            return orderId;
        }

        public static void AddOrderDetail(int orderId, int partId, int quantity, decimal unitPrice)
        {
            decimal lineTotal = quantity * unitPrice;
            string sql = "INSERT INTO OrderDetails (order_id, part_id, quantity, unit_price, line_total) "
                + "VALUES (" + orderId + ", " + partId + ", " + quantity + ", "
                + unitPrice + ", " + lineTotal + ")";
            Execute(sql);

            // update order total - just recalculate everything
            RecalculateOrderTotal(orderId);

            // update stock
            var part = GetPart(partId);
            if (part != null)
            {
                int currentQty = Convert.ToInt32(part["qty_on_hand"]);
                int newQty = currentQty - quantity;
                if (newQty < 0) newQty = 0; // don't go negative, let someone deal with it
                UpdatePartStock(partId, newQty);
            }
        }

        public static void RecalculateOrderTotal(int orderId)
        {
            var total = Scalar("SELECT COALESCE(SUM(line_total), 0) FROM OrderDetails WHERE order_id = " + orderId);
            Execute("UPDATE Orders SET total_amount = " + Convert.ToDecimal(total) + " WHERE order_id = " + orderId);
        }

        public static void UpdateOrderStatus(int orderId, string status)
        {
            string sql = "UPDATE Orders SET status = '" + status + "'";
            if (status == "SHIPPED")
            {
                sql += ", ship_date = '" + DateTime.Now.ToString(Globals.DateFormat) + "'";
            }
            sql += " WHERE order_id = " + orderId;
            Execute(sql);
        }

        #endregion

        #region Reports

        public static DataTable GetSalesSummary()
        {
            return Query(@"SELECT 
                c.company_name AS Customer,
                COUNT(o.order_id) AS OrderCount,
                COALESCE(SUM(o.total_amount), 0) AS TotalSales,
                MAX(o.order_date) AS LastOrder
                FROM Customers c
                LEFT JOIN Orders o ON c.customer_id = o.customer_id
                GROUP BY c.company_name
                HAVING COUNT(o.order_id) > 0
                ORDER BY TotalSales DESC");
        }

        public static DataTable GetInventoryReport()
        {
            return Query(@"SELECT 
                part_number AS PartNumber,
                description AS Description,
                category AS Category,
                qty_on_hand AS InStock,
                reorder_level AS ReorderAt,
                unit_price AS UnitPrice,
                CASE WHEN qty_on_hand <= reorder_level THEN 'LOW' ELSE 'OK' END AS StockStatus,
                supplier AS Supplier
                FROM Parts 
                WHERE is_active = 1
                ORDER BY category, part_number");
        }

        public static DataTable GetOrderStatusReport()
        {
            return Query(@"SELECT 
                status AS Status,
                COUNT(*) AS Count,
                COALESCE(SUM(total_amount), 0) AS TotalValue
                FROM Orders
                GROUP BY status
                ORDER BY Count DESC");
        }

        // Karen's monthly report - do NOT change column order
        public static DataTable GetMonthlyRevenue()
        {
            return Query(@"SELECT 
                substr(order_date, 1, 2) || '/' || substr(order_date, 7, 4) AS Month,
                COUNT(*) AS Orders,
                COALESCE(SUM(total_amount), 0) AS Revenue
                FROM Orders
                WHERE status != 'CANCELLED'
                GROUP BY substr(order_date, 1, 2) || '/' || substr(order_date, 7, 4)
                ORDER BY substr(order_date, 7, 4), substr(order_date, 1, 2)");
        }

        #endregion

        #region Dashboard Stats

        public static int GetCustomerCount()
        {
            return Convert.ToInt32(Scalar("SELECT COUNT(*) FROM Customers") ?? 0);
        }

        public static int GetActiveOrderCount()
        {
            return Convert.ToInt32(Scalar("SELECT COUNT(*) FROM Orders WHERE status IN ('PENDING', 'PROCESSING', 'SHIPPED')") ?? 0);
        }

        public static decimal GetTotalRevenue()
        {
            var result = Scalar("SELECT COALESCE(SUM(total_amount), 0) FROM Orders WHERE status != 'CANCELLED'");
            return Convert.ToDecimal(result ?? 0);
        }

        public static int GetLowStockCount()
        {
            return Convert.ToInt32(Scalar("SELECT COUNT(*) FROM Parts WHERE is_active = 1 AND qty_on_hand <= reorder_level") ?? 0);
        }

        #endregion

        #region Database Setup

        private static void CreateDatabase()
        {
            Console.WriteLine("Creating database...");

            Execute(@"CREATE TABLE IF NOT EXISTS Customers (
                customer_id INTEGER PRIMARY KEY AUTOINCREMENT,
                company_name TEXT NOT NULL,
                contact_name TEXT,
                phone TEXT,
                email TEXT,
                address TEXT,
                city TEXT,
                state TEXT,
                zip_code TEXT,
                created_date TEXT,
                notes TEXT
            )");

            Execute(@"CREATE TABLE IF NOT EXISTS Parts (
                part_id INTEGER PRIMARY KEY AUTOINCREMENT,
                part_number TEXT NOT NULL,
                description TEXT,
                category TEXT,
                unit_price REAL,
                qty_on_hand INTEGER DEFAULT 0,
                reorder_level INTEGER DEFAULT 10,
                supplier TEXT,
                is_active INTEGER DEFAULT 1
            )");

            Execute(@"CREATE TABLE IF NOT EXISTS Orders (
                order_id INTEGER PRIMARY KEY AUTOINCREMENT,
                customer_id INTEGER,
                order_date TEXT,
                status TEXT DEFAULT 'PENDING',
                ship_date TEXT,
                total_amount REAL DEFAULT 0,
                notes TEXT,
                created_by TEXT
            )");

            Execute(@"CREATE TABLE IF NOT EXISTS OrderDetails (
                detail_id INTEGER PRIMARY KEY AUTOINCREMENT,
                order_id INTEGER,
                part_id INTEGER,
                quantity INTEGER,
                unit_price REAL,
                line_total REAL
            )");

            // no foreign keys, no indexes - "we'll add them later" - Jim, 2018
            Console.WriteLine("Tables created.");
        }

        private static void SeedData()
        {
            Console.WriteLine("Seeding demo data...");

            // Customers
            Execute("INSERT INTO Customers (company_name, contact_name, phone, email, address, city, state, zip_code, created_date) VALUES ('Acme Manufacturing', 'Wile E. Coyote', '(555) 100-2001', 'wcoyote@acmemfg.com', '100 Desert Rd', 'Phoenix', 'AZ', '85001', '01/15/2019')");
            Execute("INSERT INTO Customers (company_name, contact_name, phone, email, address, city, state, zip_code, created_date) VALUES ('Stark Industries', 'Pepper Potts', '(555) 200-3001', 'ppotts@stark.com', '200 Stark Tower', 'New York', 'NY', '10001', '03/22/2019')");
            Execute("INSERT INTO Customers (company_name, contact_name, phone, email, address, city, state, zip_code, created_date) VALUES ('Wayne Enterprises', 'Lucius Fox', '(555) 300-4001', 'lfox@wayne.com', '1 Wayne Plaza', 'Gotham', 'NJ', '07001', '06/10/2019')");
            Execute("INSERT INTO Customers (company_name, contact_name, phone, email, address, city, state, zip_code, created_date) VALUES ('Oscorp Industries', 'Norman Osborn', '(555) 400-5001', 'nosborn@oscorp.com', '500 5th Ave', 'New York', 'NY', '10017', '09/05/2019')");
            Execute("INSERT INTO Customers (company_name, contact_name, phone, email, address, city, state, zip_code, created_date) VALUES ('Umbrella Corp', 'Albert Wesker', '(555) 500-6001', 'awesker@umbrella.com', '1 Raccoon City Dr', 'Raccoon City', 'CO', '80201', '11/18/2019')");
            Execute("INSERT INTO Customers (company_name, contact_name, phone, email, address, city, state, zip_code, created_date) VALUES ('Cyberdyne Systems', 'Miles Dyson', '(555) 600-7001', 'mdyson@cyberdyne.com', '18144 El Camino Real', 'Sunnyvale', 'CA', '94087', '02/14/2020')");
            Execute("INSERT INTO Customers (company_name, contact_name, phone, email, address, city, state, zip_code, created_date) VALUES ('Initech', 'Bill Lumbergh', '(555) 700-8001', 'blumbergh@initech.com', '4120 Freidrich Ln', 'Austin', 'TX', '78744', '04/01/2020')");
            Execute("INSERT INTO Customers (company_name, contact_name, phone, email, address, city, state, zip_code, created_date) VALUES ('Dunder Mifflin', 'Michael Scott', '(555) 800-9001', 'mscott@dundermifflin.com', '1725 Slough Ave', 'Scranton', 'PA', '18505', '07/15/2020')");
            Execute("INSERT INTO Customers (company_name, contact_name, phone, email, address, city, state, zip_code, created_date) VALUES ('Globex Corporation', 'Hank Scorpio', '(555) 900-0001', 'hscorpio@globex.com', '123 Globex Blvd', 'Cypress Creek', 'CT', '06001', '10/30/2020')");
            Execute("INSERT INTO Customers (company_name, contact_name, phone, email, address, city, state, zip_code, created_date) VALUES ('Massive Dynamic', 'Nina Sharp', '(555) 111-2222', 'nsharp@massive.com', '1 Center Park', 'New York', 'NY', '10019', '01/20/2021')");
            Execute("INSERT INTO Customers (company_name, contact_name, phone, email, address, city, state, zip_code, created_date) VALUES ('Tyrell Corporation', 'Eldon Tyrell', '(555) 222-3333', 'etyrell@tyrell.com', '2019 Nexus Dr', 'Los Angeles', 'CA', '90001', '05/08/2021')");
            Execute("INSERT INTO Customers (company_name, contact_name, phone, email, address, city, state, zip_code, created_date) VALUES ('Weyland-Yutani', 'Carter Burke', '(555) 333-4444', 'cburke@weyland.com', '100 Gateway Dr', 'Houston', 'TX', '77001', '08/25/2021')");
            Execute("INSERT INTO Customers (company_name, contact_name, phone, email, address, city, state, zip_code, created_date) VALUES ('Soylent Corp', 'William Simonson', '(555) 444-5555', 'wsimonson@soylent.com', '2022 Green St', 'New York', 'NY', '10002', '12/01/2021')");
            Execute("INSERT INTO Customers (company_name, contact_name, phone, email, address, city, state, zip_code, created_date) VALUES ('Wonka Industries', 'Charlie Bucket', '(555) 555-6666', 'cbucket@wonka.com', '1 Chocolate Ave', 'Hershey', 'PA', '17033', '03/14/2022')");
            Execute("INSERT INTO Customers (company_name, contact_name, phone, email, address, city, state, zip_code, created_date) VALUES ('Spacely Sprockets', 'Cosmo Spacely', '(555) 666-7777', 'cspacely@spacely.com', '2062 Orbit City Pkwy', 'Orlando', 'FL', '32801', '06/30/2022')");

            // Parts
            Execute("INSERT INTO Parts (part_number, description, category, unit_price, qty_on_hand, reorder_level, supplier, is_active) VALUES ('BLT-1001', 'Hex Bolt M8x30 Grade 8.8', 'FASTENERS', 0.45, 5000, 500, 'FastenAll Supply', 1)");
            Execute("INSERT INTO Parts (part_number, description, category, unit_price, qty_on_hand, reorder_level, supplier, is_active) VALUES ('BLT-1002', 'Hex Bolt M10x50 Grade 10.9', 'FASTENERS', 0.78, 3200, 400, 'FastenAll Supply', 1)");
            Execute("INSERT INTO Parts (part_number, description, category, unit_price, qty_on_hand, reorder_level, supplier, is_active) VALUES ('NUT-2001', 'Hex Nut M8 Zinc Plated', 'FASTENERS', 0.12, 8000, 1000, 'FastenAll Supply', 1)");
            Execute("INSERT INTO Parts (part_number, description, category, unit_price, qty_on_hand, reorder_level, supplier, is_active) VALUES ('NUT-2002', 'Lock Nut M10 Nylon Insert', 'FASTENERS', 0.35, 4500, 500, 'FastenAll Supply', 1)");
            Execute("INSERT INTO Parts (part_number, description, category, unit_price, qty_on_hand, reorder_level, supplier, is_active) VALUES ('BRG-3001', 'Ball Bearing 6205-2RS', 'BEARINGS', 8.50, 450, 50, 'Precision Bearings Inc', 1)");
            Execute("INSERT INTO Parts (part_number, description, category, unit_price, qty_on_hand, reorder_level, supplier, is_active) VALUES ('BRG-3002', 'Tapered Roller Bearing 30205', 'BEARINGS', 14.25, 280, 30, 'Precision Bearings Inc', 1)");
            Execute("INSERT INTO Parts (part_number, description, category, unit_price, qty_on_hand, reorder_level, supplier, is_active) VALUES ('BRG-3003', 'Thrust Bearing 51105', 'BEARINGS', 11.00, 8, 25, 'Precision Bearings Inc', 1)");
            Execute("INSERT INTO Parts (part_number, description, category, unit_price, qty_on_hand, reorder_level, supplier, is_active) VALUES ('GKT-4001', 'O-Ring Viton 25mm', 'SEALS', 1.20, 2000, 200, 'SealMaster LLC', 1)");
            Execute("INSERT INTO Parts (part_number, description, category, unit_price, qty_on_hand, reorder_level, supplier, is_active) VALUES ('GKT-4002', 'Gasket Sheet Cork 12x12', 'SEALS', 4.50, 150, 20, 'SealMaster LLC', 1)");
            Execute("INSERT INTO Parts (part_number, description, category, unit_price, qty_on_hand, reorder_level, supplier, is_active) VALUES ('GKT-4003', 'Oil Seal TC 30x50x10', 'SEALS', 3.75, 5, 50, 'SealMaster LLC', 1)");
            Execute("INSERT INTO Parts (part_number, description, category, unit_price, qty_on_hand, reorder_level, supplier, is_active) VALUES ('MTR-5001', 'AC Motor 1HP 1800RPM', 'MOTORS', 185.00, 12, 3, 'ElectroDrive Corp', 1)");
            Execute("INSERT INTO Parts (part_number, description, category, unit_price, qty_on_hand, reorder_level, supplier, is_active) VALUES ('MTR-5002', 'AC Motor 5HP 1200RPM', 'MOTORS', 425.00, 6, 2, 'ElectroDrive Corp', 1)");
            Execute("INSERT INTO Parts (part_number, description, category, unit_price, qty_on_hand, reorder_level, supplier, is_active) VALUES ('MTR-5003', 'Stepper Motor NEMA 23', 'MOTORS', 45.00, 85, 10, 'ElectroDrive Corp', 1)");
            Execute("INSERT INTO Parts (part_number, description, category, unit_price, qty_on_hand, reorder_level, supplier, is_active) VALUES ('PMP-6001', 'Centrifugal Pump 2in 5HP', 'PUMPS', 890.00, 3, 2, 'FlowTech Pumps', 1)");
            Execute("INSERT INTO Parts (part_number, description, category, unit_price, qty_on_hand, reorder_level, supplier, is_active) VALUES ('PMP-6002', 'Gear Pump 1in Bronze', 'PUMPS', 320.00, 7, 3, 'FlowTech Pumps', 1)");
            Execute("INSERT INTO Parts (part_number, description, category, unit_price, qty_on_hand, reorder_level, supplier, is_active) VALUES ('VLV-7001', 'Ball Valve 2in SS316', 'VALVES', 75.00, 45, 10, 'ValveTech Solutions', 1)");
            Execute("INSERT INTO Parts (part_number, description, category, unit_price, qty_on_hand, reorder_level, supplier, is_active) VALUES ('VLV-7002', 'Gate Valve 3in Cast Iron', 'VALVES', 110.00, 20, 5, 'ValveTech Solutions', 1)");
            Execute("INSERT INTO Parts (part_number, description, category, unit_price, qty_on_hand, reorder_level, supplier, is_active) VALUES ('VLV-7003', 'Check Valve 1in Brass', 'VALVES', 28.00, 60, 15, 'ValveTech Solutions', 1)");
            Execute("INSERT INTO Parts (part_number, description, category, unit_price, qty_on_hand, reorder_level, supplier, is_active) VALUES ('FLT-8001', 'Hydraulic Filter Element 10um', 'FILTERS', 22.00, 120, 20, 'FilterPro Inc', 1)");
            Execute("INSERT INTO Parts (part_number, description, category, unit_price, qty_on_hand, reorder_level, supplier, is_active) VALUES ('FLT-8002', 'Air Filter Panel 20x20x2', 'FILTERS', 12.50, 200, 25, 'FilterPro Inc', 1)");
            Execute("INSERT INTO Parts (part_number, description, category, unit_price, qty_on_hand, reorder_level, supplier, is_active) VALUES ('BLT-9001', 'V-Belt A68', 'BELTS', 8.75, 95, 15, 'BeltDrive Corp', 1)");
            Execute("INSERT INTO Parts (part_number, description, category, unit_price, qty_on_hand, reorder_level, supplier, is_active) VALUES ('BLT-9002', 'Timing Belt HTD 5M-450', 'BELTS', 18.50, 40, 8, 'BeltDrive Corp', 1)");
            Execute("INSERT INTO Parts (part_number, description, category, unit_price, qty_on_hand, reorder_level, supplier, is_active) VALUES ('CHN-0001', 'Roller Chain #40 10ft', 'CHAINS', 32.00, 25, 5, 'ChainLink Supply', 1)");
            Execute("INSERT INTO Parts (part_number, description, category, unit_price, qty_on_hand, reorder_level, supplier, is_active) VALUES ('CHN-0002', 'Roller Chain #60 10ft', 'CHAINS', 55.00, 15, 5, 'ChainLink Supply', 1)");
            Execute("INSERT INTO Parts (part_number, description, category, unit_price, qty_on_hand, reorder_level, supplier, is_active) VALUES ('SPR-0001', 'Sprocket #40 20T', 'CHAINS', 12.00, 35, 8, 'ChainLink Supply', 1)");

            // Orders with variety of statuses and dates
            SeedOrders();

            Console.WriteLine("Demo data seeded successfully.");
        }

        private static void SeedOrders()
        {
            // helper to create orders with details
            var orders = new[]
            {
                new { CustId = 1, Date = "01/20/2024", Status = "DELIVERED", Items = new[] { (1, 500, 0.45m), (3, 500, 0.12m) } },
                new { CustId = 2, Date = "01/25/2024", Status = "DELIVERED", Items = new[] { (11, 2, 185.00m), (5, 10, 8.50m) } },
                new { CustId = 3, Date = "02/05/2024", Status = "DELIVERED", Items = new[] { (14, 1, 890.00m), (16, 4, 75.00m), (8, 50, 1.20m) } },
                new { CustId = 1, Date = "02/15/2024", Status = "DELIVERED", Items = new[] { (2, 1000, 0.78m), (4, 1000, 0.35m) } },
                new { CustId = 4, Date = "02/28/2024", Status = "DELIVERED", Items = new[] { (12, 1, 425.00m), (21, 4, 8.75m) } },
                new { CustId = 5, Date = "03/05/2024", Status = "DELIVERED", Items = new[] { (6, 20, 14.25m), (7, 15, 11.00m) } },
                new { CustId = 6, Date = "03/12/2024", Status = "DELIVERED", Items = new[] { (13, 10, 45.00m), (22, 5, 18.50m) } },
                new { CustId = 7, Date = "03/20/2024", Status = "SHIPPED", Items = new[] { (15, 2, 320.00m), (17, 3, 110.00m) } },
                new { CustId = 8, Date = "03/25/2024", Status = "SHIPPED", Items = new[] { (19, 25, 22.00m), (20, 50, 12.50m) } },
                new { CustId = 2, Date = "04/01/2024", Status = "SHIPPED", Items = new[] { (1, 2000, 0.45m), (3, 2000, 0.12m), (8, 100, 1.20m) } },
                new { CustId = 9, Date = "04/05/2024", Status = "PROCESSING", Items = new[] { (11, 3, 185.00m), (5, 25, 8.50m) } },
                new { CustId = 10, Date = "04/10/2024", Status = "PROCESSING", Items = new[] { (14, 1, 890.00m), (9, 10, 4.50m) } },
                new { CustId = 3, Date = "04/12/2024", Status = "PROCESSING", Items = new[] { (23, 5, 32.00m), (25, 10, 12.00m) } },
                new { CustId = 11, Date = "04/15/2024", Status = "PENDING", Items = new[] { (12, 2, 425.00m), (6, 30, 14.25m) } },
                new { CustId = 12, Date = "04/18/2024", Status = "PENDING", Items = new[] { (16, 10, 75.00m), (18, 20, 28.00m) } },
                new { CustId = 4, Date = "04/20/2024", Status = "PENDING", Items = new[] { (10, 100, 3.75m), (7, 20, 11.00m) } },
                new { CustId = 13, Date = "04/22/2024", Status = "PENDING", Items = new[] { (24, 3, 55.00m), (21, 10, 8.75m) } },
                new { CustId = 5, Date = "03/01/2024", Status = "CANCELLED", Items = new[] { (11, 5, 185.00m) } },
                new { CustId = 14, Date = "04/25/2024", Status = "PENDING", Items = new[] { (13, 20, 45.00m), (22, 10, 18.50m) } },
                new { CustId = 15, Date = "04/28/2024", Status = "PENDING", Items = new[] { (2, 500, 0.78m), (4, 500, 0.35m), (1, 500, 0.45m) } },
            };

            foreach (var order in orders)
            {
                string shipDate = (order.Status == "DELIVERED" || order.Status == "SHIPPED")
                    ? "'" + order.Date + "'" : "NULL";

                string sql = "INSERT INTO Orders (customer_id, order_date, status, ship_date, total_amount, notes, created_by) "
                    + "VALUES (" + order.CustId + ", '" + order.Date + "', '" + order.Status + "', "
                    + shipDate + ", 0, '', '" + Globals.CurrentUser + "')";
                Execute(sql);
                int orderId = Convert.ToInt32(Scalar("SELECT last_insert_rowid()"));

                decimal total = 0;
                foreach (var item in order.Items)
                {
                    decimal lineTotal = item.Item2 * item.Item3;
                    total += lineTotal;
                    Execute("INSERT INTO OrderDetails (order_id, part_id, quantity, unit_price, line_total) VALUES ("
                        + orderId + ", " + item.Item1 + ", " + item.Item2 + ", " + item.Item3 + ", " + lineTotal + ")");
                }
                Execute("UPDATE Orders SET total_amount = " + total + " WHERE order_id = " + orderId);
            }
        }

        #endregion
    }
}
