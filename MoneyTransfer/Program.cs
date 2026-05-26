// See https://aka.ms/new-console-template for more information


const double Rate = 23000;

Console.Write("Nhap so tien USD: ");
string? input = Console.ReadLine();

if (double.TryParse(input, out double usdAmount))
{
    double vndAmount = usdAmount * Rate;
    Console.WriteLine($"So tien tuong ung bang VND la: {vndAmount} VND");
}
else
{
    Console.WriteLine("Gia tri nhap vao khong hop le. Vui long nhap mot so hop le.");
}