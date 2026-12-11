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
            bool isValid = true;
            string errorMessage = "";

            if (Basic_monthly_salary < 0m)
            {
                isValid = false;
                errorMessage = "Error: Basic salary cannot be negative.";
            }
            else if (Gross_monthly_sales_revenue < 0m)
            {
                isValid = false;
                errorMessage = "Error: Gross sales cannot be negative.";
            }
            else if (Returned_products_value < 0m)
            {
                isValid = false;
                errorMessage = "Error: Returned products value cannot be negative.";
            }
            else if (Returned_products_value > Gross_monthly_sales_revenue)
            {
                isValid = false;
                errorMessage = "Error: Returned products value cannot exceed gross sales.";
            }
            else if (Monthly_sales_target <= 0m)
            {
                isValid = false;
                errorMessage = "Error: Monthly target must be greater than zero.";
            }

            if (!isValid)
            {
                Console.WriteLine(errorMessage);
                return;
            }

            // Rule 1 & Rule 2
            decimal netSales = Gross_monthly_sales_revenue - Returned_products_value;
            decimal targetAchievement = (netSales / Monthly_sales_target) * 100m;

            // Rule 3
            decimal commissionRate = 0m;
            if (targetAchievement >= 150m)
            {
                commissionRate = 0.08m;
            }
            else if (targetAchievement >= 100m)
            {
                commissionRate = 0.05m;
            }
            else if (targetAchievement >= 50m)
            {
                commissionRate = 0.02m;
            }

            decimal originalCommission = netSales * commissionRate;

            // Rule 4
            decimal returnRate = Gross_monthly_sales_revenue > 0m
                ? (Returned_products_value / Gross_monthly_sales_revenue) * 100m
                : 0m;

            // Rule 5
            decimal deduction = returnRate > 10m ? originalCommission * 0.50m : 0m;
            decimal finalCommission = originalCommission - deduction;

            // Rule 6
            decimal performanceBonus = (targetAchievement >= 150m && returnRate <= 5m) ? 2000m : 0m;

            // Rule 7
            decimal finalCompensation = Basic_monthly_salary + finalCommission + performanceBonus;

            // Rule 8
            string performanceStatus;
            if (targetAchievement >= 150m)
            {
                performanceStatus = "Outstanding";
            }
            else if (targetAchievement >= 100m)
            {
                performanceStatus = "Target Achieved";
            }
            else if (targetAchievement >= 50m)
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
            Console.WriteLine($"Net Sales             : {netSales:N2} EGP");
            Console.WriteLine($"Monthly Target        : {Monthly_sales_target:N2} EGP");
            Console.WriteLine($"Target Achievement    : {targetAchievement:F2}%");
            Console.WriteLine($"Return Rate           : {returnRate}");
            Console.WriteLine("-------------------------------------------------------------");
            Console.WriteLine($"Commission Rate       : {commissionRate}%");
            Console.WriteLine($"Original Commission   : {originalCommission} EGP");
            Console.WriteLine($"Commission Deduction  : {deduction} EGP");
            Console.WriteLine($"Final Commission      : {finalCompensation} EGP ");
            Console.WriteLine($"Performance Bonus     : {performanceBonus} EGP ");
            Console.WriteLine("-------------------------------------------------------------");
            Console.WriteLine($"Final Compensation    : {finalCompensation}EGP ");
            Console.WriteLine($"Performance Status    :  {performanceStatus}");
            Console.WriteLine("=============================================================");
        }
  
    }
}
