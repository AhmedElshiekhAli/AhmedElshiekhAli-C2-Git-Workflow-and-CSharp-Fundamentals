using System.Net.NetworkInformation;

namespace SalesCommission
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Section Varibals 
            Console.WriteLine("Enter Name");
            string? Emp_name = Console.ReadLine();
            Console.WriteLine("Enter Basic_monthly_salary");
            string?  Basic_monthly_salary_cheak = Console.ReadLine();
            if(!decimal.TryParse(Basic_monthly_salary_cheak, out decimal Basic_monthly_salary))
            {
                Console.WriteLine("Error: Invalid numeric input.");
                return;
            }
            Console.WriteLine("Enter Gross_monthly_sales_revenue");
            string? Gross_monthly_sales_revenue_cheak = Console.ReadLine();
            if (!decimal.TryParse(Gross_monthly_sales_revenue_cheak, out decimal Gross_monthly_sales_revenue))
            {
                Console.WriteLine("Error: Invalid numeric input.");
                return;
            }
            Console.WriteLine("Enter Returned_products_value");
            string? Returned_products_value_cheak = Console.ReadLine();
            if (!decimal.TryParse(Returned_products_value_cheak, out decimal Returned_products_value))
            {
                Console.WriteLine("Error: Invalid numeric input.");
                return;
            }
            Console.WriteLine("Enter Monthly_sales_target");
            string? Monthly_sales_target_cheak = Console.ReadLine();
            if (!decimal.TryParse(Monthly_sales_target_cheak, out decimal Monthly_sales_target))
            {
                Console.WriteLine("Error: Invalid numeric input.");
                return;
            }
            //is vailed
            bool isvalide = true;
            string Errormessage = "";
            if (Basic_monthly_salary < 0)
            {
                isvalide = false;
                Errormessage = "Error: Error: Basic salary cannot be negative.\r\n";
            }
            else if (Gross_monthly_sales_revenue < 0)
            {
                isvalide = false;
                Errormessage = "Error: Gross sales cannot be negative.\r\n";
            }
            else if (Returned_products_value < 0)
            {
                isvalide = false;
                Errormessage = "Error: Returned products value cannot be negative.\r\n";
            }
            else if (Returned_products_value > Gross_monthly_sales_revenue)
            {
                isvalide = false;
                Errormessage = "Error: Returned products value cannot exceed gross sales.\r\n";
            }
            else if (Monthly_sales_target <= 0)
            {
                isvalide = false;
                Errormessage = "Error: Monthly target must be greater than zero.\r\n";
            }
            decimal net_sales = 0;

            if (isvalide)
            {
                net_sales = Gross_monthly_sales_revenue - Returned_products_value;
            }
            else
            {
                Console.WriteLine(Errormessage);
                return;
            }
            //task tree
            decimal Targetachievement = (net_sales / Monthly_sales_target) * 100;
            decimal commissionRate = 0;
            if (Targetachievement >= 150)
            {
                commissionRate = 0.10m;
            }
            else if (Targetachievement >= 120)
            {
                commissionRate = 0.06m;
            }
            else if (Targetachievement >= 100)
            {
                commissionRate = 0.04m;
            }
            else if (Targetachievement >= 80)
            {
                commissionRate = 0.02m;
            }
            else if (Targetachievement >= 75)
            {
                commissionRate = 0.03m;
            }
            else
            {
                commissionRate = 0m;
            }
            decimal originalCommission = (decimal)net_sales * commissionRate;

            decimal return_rate = 0;
            if (Gross_monthly_sales_revenue > 0) {
                return_rate = (Returned_products_value / Gross_monthly_sales_revenue) * 100; 
            }
            decimal deduction = 0m;
            if (return_rate > 10)
            {
                deduction = originalCommission * 0.50m;
            }
            decimal final_commission = originalCommission - deduction;
            decimal performanceBonus = (Targetachievement >= 150m && return_rate <= 5m) ? 2000m : 0m;
            decimal Final_compensation = Basic_monthly_salary + final_commission + performanceBonus;
           
            string performanceStatus="";

            if (Targetachievement >= 150m)
            {
                performanceStatus = "Outstanding";
            }
            else if (Targetachievement >= 100m)
            {
                performanceStatus = "Target Achieved";
            }
            else if (Targetachievement >= 50m)
            {
                performanceStatus = "Below Target";
            }
            else
            {
                performanceStatus = "Needs Improvement";
            }
            // task 4
            Console.WriteLine("=============================================================");
            Console.WriteLine("               MONTHLY SALES COMPENSATION REPORT             ");
            Console.WriteLine("=============================================================");
            Console.WriteLine($"Employee Name         : {Emp_name}");
            Console.WriteLine($"Basic Salary          : {Basic_monthly_salary:N2} EGP");
            Console.WriteLine("-------------------------------------------------------------");
            Console.WriteLine($"Gross Sales           : {Gross_monthly_sales_revenue:N2} EGP");
            Console.WriteLine($"Returned Value        : {Returned_products_value:N2} EGP");
            Console.WriteLine($"Net Sales             : {net_sales:N2} EGP");
            Console.WriteLine($"Monthly Target        : {Monthly_sales_target:N2} EGP");
            Console.WriteLine($"Target Achievement    : {Targetachievement:F2}%");
            Console.WriteLine($"Return Rate           : {return_rate}");
            Console.WriteLine("-------------------------------------------------------------");
            Console.WriteLine($"Commission Rate       : {commissionRate}%");
            Console.WriteLine($"Original Commission   : {originalCommission} EGP");
            Console.WriteLine($"Commission Deduction  : {deduction} EGP");
            Console.WriteLine($"Final Commission      : {final_commission} EGP ");
            Console.WriteLine($"Performance Bonus     : {performanceBonus} EGP ");
            Console.WriteLine("-------------------------------------------------------------");
            Console.WriteLine($"Final Compensation    : {Final_compensation}EGP ");
            Console.WriteLine($"Performance Status    :  {performanceStatus}");
            Console.WriteLine("=============================================================");
        }
  
    }
}
