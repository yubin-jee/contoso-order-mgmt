using System;

namespace ContosoOrderMgmt
{
    /// <summary>
    /// Global application state
    /// NOTE: Jim set this up in 2018, don't change it or the reports break
    /// TODO: probably should use dependency injection or something
    /// </summary>
    public static class Globals
    {
        // current user - set at startup, used everywhere
        public static string CurrentUser = "admin";

        // db path - hardcoded for now
        // was: "Server=CONTOSO-SQL01\\SQLEXPRESS;Database=ContosoParts;Trusted_Connection=True;"
        public static string DbPath = "contoso.db";

        // application state
        public static bool IsInitialized = false;
        public static int LastOrderId = 0;
        public static DateTime LastRefresh = DateTime.MinValue;

        // config that should be in a file but isn't
        public static decimal TaxRate = 0.0825m;  // Texas sales tax
        public static decimal ShippingFlatRate = 15.00m;
        public static int LowStockThreshold = 10;
        public static string CompanyName = "Contoso Parts Unlimited";
        public static string CompanyPhone = "(555) 867-5309";

        // Karen in accounting needs this format, do not change
        public static string DateFormat = "MM/dd/yyyy";
        public static string CurrencyFormat = "C2";
    }
}
