using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClassMyDate
{
    public class MyDate
    {
        private int _day;
        private int _month;
        private int _year;

        // Constructor
        public MyDate(int day, int month, int year)
        {
            _day = day;
            _month = month;
            _year = year;
        }
        // Method
        public void Show()
        {
            Console.WriteLine($"{_day:D2}.{_month:D2}.{_year}");
        }
        public void Show(DataFormat format)
        {
            switch (format)
            {
                case DataFormat.DD_MM_YYYY:
                    Console.WriteLine($"{_day:D2}.{_month:D2}.{_year}");
                    break;
                case DataFormat.MM_DD_YYYY:
                    Console.WriteLine($"{_month:D2}.{_day:D2}.{_year}");
                    break;
                case DataFormat.YYYY_MM_DD:
                    Console.WriteLine($"{_year}.{_month:D2}.{_day:D2}");
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(format), "Invalid date format");
            }
        }
        public bool IsLeapYear()
        {
            return (_year % 4 == 0 && _year % 100 != 0) || (_year % 400 == 0);
        }

        public int DaysInMonth(int _month, int _yeat)
        {
            switch (_month)
            {
                case 1:
                case 3:
                case 5:
                case 7:
                case 8:
                case 10:
                case 12:
                    return 31;
                case 4:
                case 6:
                case 9:
                case 11:
                    return 30;
                case 2:
                    return IsLeapYear() ? 29 : 28;
                default:
                    throw new ArgumentOutOfRangeException(nameof(_month), "Invalid month");
            }
        }
        private bool IsLeapYearInternal(int year)
        {
            return (year % 4 == 0 && year % 100 != 0) || (year % 400 == 0);
        }
        public void NextDay()
        {
            _day++;
            if (_day > DaysInMonth(_month, _year))
            {
                _day = 1;
                _month++;
                if (_month > 12)
                {
                    _month = 1;
                    _year++;
                }
            }
        }
        public void PreviousDay()
        {
            _day--;
            if (_day < 1)
            {
                _month--;
                if (_month < 1)
                {
                    _month = 12;
                    _year--;
                }
                _day = DaysInMonth(_month, _year);
            }
        }
        public bool IsBefore(MyDate other)
        {
            if (_year < other._year) return true;
            if (_year == other._year && _month < other._month) return true;
            if (_year == other._year && _month == other._month && _day < other._day) return true;
            return false;
        }
        public int DaysUntilEndOfYear()
        { 
            int daysLeft = 0;
            int currentMonth = _month;
            int currentDay = _day;

            daysLeft += DaysInMonth(currentMonth, _year) - currentDay;
            for (int month = currentMonth + 1; month <= 12; month++)
            {
                daysLeft += DaysInMonth(month, _year);
            }
            return daysLeft;

        }
    }
}
