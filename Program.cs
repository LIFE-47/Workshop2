using System;
using System.Globalization;

namespace ProductCalculatorWorkshop
{
    class Program
    {
        static void Main(string[] args)
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("en-US");

            // ค่าคงที่ที่ใช้ในโปรแกรม
            const decimal VatRate = 0.07m;         // ภาษี 7%
            const decimal DiscountRate = 0.10m;    // ส่วนลด 10%
            const decimal MinimumDiscount = 1000m; // ยอดขั้นต่ำที่ได้ส่วนลด

            // ========== TODO 1-3: รับข้อมูลจากผู้ใช้ ==========
            Console.Write("Product name: ");
            string? productName = Console.ReadLine();

            Console.Write("Unit price: ");
            string? priceText = Console.ReadLine();

            Console.Write("Quantity: ");
            string? quantityText = Console.ReadLine();

            // ========== TODO 4: ตรวจสอบข้อมูล (Validation) ==========
            bool validPrice = decimal.TryParse(priceText, out decimal unitPrice);
            bool validQuantity = int.TryParse(quantityText, out int quantity);

            if (string.IsNullOrWhiteSpace(productName)
                || !validPrice || !validQuantity
                || unitPrice < 0 || quantity <= 0)
            {
                Console.WriteLine("Invalid input.");
                return;
            }

            // ========== TODO 5a: คำนวณยอดซื้อและส่วนลด ==========
            decimal total = unitPrice * quantity;
            decimal discount = 0m;

            if (total >= MinimumDiscount)
            {
                discount = total * DiscountRate;
            }

            // ========== TODO 5b: คำนวณภาษีและยอดสุทธิ ==========
            decimal subtotal = total - discount;
            decimal vat = subtotal * VatRate;
            decimal netAmount = subtotal + vat;

            // ========== TODO 6: แสดงผลลัพธ์ ==========
            Console.WriteLine();
            Console.WriteLine("=== Product Summary ===");
            Console.WriteLine($"Product: {productName}");
            Console.WriteLine($"Quantity: {quantity}");
            Console.WriteLine($"Total: {total:N2}");
            Console.WriteLine($"Discount: {discount:N2}");
            Console.WriteLine($"VAT: {vat:N2}");
            Console.WriteLine($"Net amount: {netAmount:N2}");
        }
    }
}