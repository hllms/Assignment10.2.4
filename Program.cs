namespace Assignment10._2._4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] numbers = { 55, 200, 740, 76, 230, 482, 95 };

            var result = from number in numbers
                         where number > 80
                         select number;

            foreach (var number in result)
                {
                    Console.WriteLine(number);
                }
        }
    }
}
