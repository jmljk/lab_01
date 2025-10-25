using System;

namespace ConsoleApp2
{
    class Program
    {
        static void Main(string[] args)
        {
        
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("~~~~My Games Store~~~~");
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine("S.T.A.L.K.E.R 2 (1399 грн.)");
            Console.WriteLine("Cyberpunk 2077 (799 грн.)");
            Console.WriteLine("Battlefield 6 (1699 грн.)");
            Console.WriteLine("Zomboid (415 грн.)");
            Console.WriteLine("TitanFall 2 (799 грн)");
            Console.ResetColor();

            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("Скільки копій гри S.T.A.L.K.E.R 2 ви бажаєте придбати:");
            Console.ResetColor();
            int sk2Quantity = Convert.ToInt32(Console.ReadLine());
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Скільки копій гри Cyberpunk 2077 ви бажаєте придбати:");
            Console.ResetColor();
            int cp2077Quantity = Convert.ToInt32(Console.ReadLine());
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("Скільки копій гри Battlefield 6 бажаєте придбати:");
            Console.ResetColor();
            int bf6Quantity = Convert.ToInt32(Console.ReadLine());
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("Скільки копій гри Zomboid бажаєте придбати:");
            Console.ResetColor();
            int zomboidQuantity = Convert.ToInt32(Console.ReadLine());
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Скільки копій гри TitanFall 2 бажаєте придбати:");
            Console.ResetColor();
            int tf2Quantity = Convert.ToInt32(Console.ReadLine());
            int sk2price = 1399;
            int cp2077price = 799;
            int bf6price = 1699;
            int zomboidprice = 415;
            int tf2price = 799;
            int sk2Total = sk2price * sk2Quantity;
            int cp2077Total = cp2077price * cp2077Quantity;
            int bf6Total = bf6price * bf6Quantity;
            int zomboidTotal = zomboidprice * zomboidQuantity;
            int tf2Total = tf2price * tf2Quantity;
            int total = (sk2price*sk2Quantity) + (cp2077price*cp2077Quantity) + (bf6price*bf6Quantity) + (zomboidprice*zomboidQuantity) + (tf2price*tf2Quantity) ;
            
            Random random = new Random();
            double discountPercent = Math.Round(random.NextDouble() * 10, 2);
            double discount = Math.Round(total * (discountPercent/100),2);
            double finalTotal = total - discount;

            Console.WriteLine("Деталі замовлення:");
            Console.WriteLine($"S.T.A.L.K.E.R 2: {sk2Quantity} шт. x {sk2price} грн = {sk2Total} грн");
            Console.WriteLine($"Cyberpunk 2077: {cp2077Quantity} шт. x {cp2077price} грн = {cp2077Total} грн");
            Console.WriteLine($"Battlefield 6: {bf6Quantity} шт. x {bf6price} грн = {bf6Total} грн");
            Console.WriteLine($"Zomboid: {zomboidQuantity} шт. x {zomboidprice} грн = {zomboidTotal} грн");
            Console.WriteLine($"TitanFall 2: {tf2Quantity} шт. x {tf2price} грн = {tf2Total} грн");
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"Ваша загальна сума: {total} грн.");
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.DarkGreen;
            Console.WriteLine($"Ви отримали знижку в {discountPercent}%");
            Console.WriteLine($"Загальна сума знижки: {discount} грн");
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"Ваша кінцева сума зі знижкою: {finalTotal} грн");
            Console.ResetColor();
        }
    }
}