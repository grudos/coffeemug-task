namespace InventoryManagement.Application.Orders.Services;

public class PolishHolidayProvider
{
    /// <summary>
    /// Determines if a given date is a Polish bank holiday, includes fixed holidays 
    /// and moveable holidays.
    /// </summary>
    public bool IsHoliday(DateOnly date)
    {
        // Fixed Polish bank holidays
        var fixedHolidays = new (int month, int day)[]
        {
            (1, 1),   // New Year's Day (Nowy Rok)
            (1, 6),   // Epiphany (Trzech Kroli)
            (5, 1),   // Labour Day (Swieto Pracy)
            (5, 3),   // Constitution Day (Swieto Konstytucji)
            (8, 15),  // Assumption of Mary (Wniebowziecie NMP)
            (11, 1),  // All Saints' Day (Wszystkich Swietych)
            (11, 11), // Independence Day (Dzien Niepodleglosci)
            (12, 24), // Christmas Eve (Wigilia)
            (12, 25), // Christmas Day (Boze Narodzenie)
            (12, 26), // Second Day of Christmas (Drugi dzien Bozego Narodzenia)
        };

        if (fixedHolidays.Contains((date.Month, date.Day)))
            return true;

        // Moveable holidays: Easter Sunday, Easter Monday, Pentecost and Corpus Christi.
        var easter = GetEasterSunday(date.Year); // Wielkanoc
        var easterMonday = easter.AddDays(1); // Poniedzialek Wielkanocny
        var pentecost = easter.AddDays(49); // Zielone Swiatki
        var corpusChristi = easter.AddDays(60); // Boze Cialo

        return date == easter || date == easterMonday || date == pentecost || date == corpusChristi;
    }

    /// <summary>
    /// Determines if a given date is Black Friday.
    /// </summary>
    public bool IsBlackFriday(DateOnly date)
    {
        if (date.Month != 11) return false;
        if (date.DayOfWeek != DayOfWeek.Friday) return false;

        return date.AddDays(7).Month != 11;
    }

    /// <summary>
    /// Calculates Easter Sunday for a given year using the Anonymous Gregorian algorithm:
    /// https://medium.com/@mohanbabudoddapaneni/how-to-calculate-easter-sunday-in-java-using-a-400-year-old-algorithm-91fbad01550f
    /// </summary>
    private static DateOnly GetEasterSunday(int year)
    {
        int a = year % 19;
        int b = year / 100;
        int c = year % 100;
        int d = b / 4;
        int e = b % 4;
        int f = (b + 8) / 25;
        int g = (b - f + 1) / 3;
        int h = (19 * a + b - d - g + 15) % 30;
        int i = c / 4;
        int k = c % 4;
        int l = (32 + 2 * e + 2 * i - h - k) % 7;
        int m = (a + 11 * h + 22 * l) / 451;
        int month = (h + l - 7 * m + 114) / 31;
        int day = ((h + l - 7 * m + 114) % 31) + 1;
        return new DateOnly(year, month, day);
    }
}
