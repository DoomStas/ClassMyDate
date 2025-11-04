namespace ClassMyDate
{
    internal class Program
    {
        static void Main(string[] args)
        {
            MyDate date = new MyDate(29, 2, 2020);
            date.Show();
            Console.WriteLine("Is leap year: " + date.IsLeapYear());
            Console.WriteLine("Days in month: " + date.DaysInMonth(2, 2020));

            date.NextDay();
            Console.WriteLine("Next day:");
            date.Show();

            date.PreviousDay();
            Console.WriteLine("Previous day:");
            date.Show(DataFormat.YYYY_MM_DD);

            MyDate anotherDate = new MyDate(1, 3, 2020);
            Console.WriteLine("Is before another date: " + date.IsBefore(anotherDate));
            Console.WriteLine("Days until end of year: " + date.DaysUntilEndOfYear());
        }
    }
}
