namespace SalesCommission
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Section Varibals.
            string? Emp_name = Console.ReadLine();
            string?  Basic_monthly_salary_cheak = Console.ReadLine();
            if(!double.TryParse(Basic_monthly_salary_cheak, out double Basic_monthly_salary))
            {
                Console.WriteLine("Error: Invalid numeric input.");
                return;
            }
            string? Gross_monthly_sales_revenue_cheak = Console.ReadLine();
            if (!double.TryParse(Gross_monthly_sales_revenue_cheak, out double Gross_monthly_sales_revenue))
            {
                Console.WriteLine("Error: Invalid numeric input.");
                return;
            }

            string? Returned_products_value_cheak = Console.ReadLine();
            if (!double.TryParse(Returned_products_value_cheak, out double Returned_products_value))
            {
                Console.WriteLine("Error: Invalid numeric input.");
                return;
            }
            string? Monthly_sales_target_cheak = Console.ReadLine();
            if (!double.TryParse(Monthly_sales_target_cheak, out double Monthly_sales_target))
            {
                Console.WriteLine("Error: Invalid numeric input.");
                return;
            }
            
        }
    }
}
