using System;

namespace MiProyecto
{
    public class Time
    {
        private int _hour;
        private int _minute;
        private int _second;
        private int _millisecond;

        public int Hour
        {
            get { return _hour; }
            set
            {
                if (!ValidHour(value))
                    throw new Exception($"The hour: {value}, is not valid.");
                _hour = value;
            }
        }

        public int Minute
        {
            get { return _minute; }
            set
            {
                if (!ValidMinute(value))
                    throw new Exception($"The minute: {value}, is not valid.");
                _minute = value;
            }
        }

        public int Second
        {
            get { return _second; }
            set
            {
                if (!ValidSecond(value))
                    throw new Exception($"The second: {value}, is not valid.");
                _second = value;
            }
        }

        public int Millisecond
        {
            get { return _millisecond; }
            set
            {
                if (!ValidMillisecond(value))
                    throw new Exception($"The millisecond: {value}, is not valid.");
                _millisecond = value;
            }
        }

        public Time()
        {
            Hour = 0;
            Minute = 0;
            Second = 0;
            Millisecond = 0;
        }

        public Time(int hour)
        {
            Hour = hour;
            Minute = 0;
            Second = 0;
            Millisecond = 0;
        }

        public Time(int hour, int minute)
        {
            Hour = hour;
            Minute = minute;
            Second = 0;
            Millisecond = 0;
        }

        public Time(int hour, int minute, int second)
        {
            Hour = hour;
            Minute = minute;
            Second = second;
            Millisecond = 0;
        }

        public Time(int hour, int minute, int second, int millisecond)
        {
            Hour = hour;
            Minute = minute;
            Second = second;
            Millisecond = millisecond;
        }

        public bool ValidHour(int hour)
        {
            return hour >= 0 && hour <= 23;
        }

        public bool ValidMinute(int minute)
        {
            return minute >= 0 && minute <= 59;
        }

        public bool ValidSecond(int second)
        {
            return second >= 0 && second <= 59;
        }

        public bool ValidMillisecond(int millisecond)
        {
            return millisecond >= 0 && millisecond <= 999;
        }

        public long ToMilliseconds()
        {
            return ((Hour * 3600 + Minute * 60 + Second) * 1000) + Millisecond;
        }

        public long ToSeconds()
        {
            return (Hour * 3600) + (Minute * 60) + Second;
        }

        public long ToMinutes()
        {
            return (Hour * 60) + Minute;
        }

        public Time Add(Time other)
        {
            int ms = Millisecond + other.Millisecond;
            int sec = Second + other.Second;
            int min = Minute + other.Minute;
            int hr = Hour + other.Hour;

            if (ms > 999)
            {
                sec += ms / 1000;
                ms %= 1000;
            }

            if (sec > 59)
            {
                min += sec / 60;
                sec %= 60;
            }

            if (min > 59)
            {
                hr += min / 60;
                min %= 60;
            }

            hr %= 24;

            return new Time(hr, min, sec, ms);
        }

        public bool IsOtherDay(Time other)
        {
            int ms = Millisecond + other.Millisecond;
            int sec = Second + other.Second;
            int min = Minute + other.Minute;
            int hr = Hour + other.Hour;

            if (ms > 999)
            {
                sec += ms / 1000;
            }

            if (sec > 59)
            {
                min += sec / 60;
            }

            if (min > 59)
            {
                hr += min / 60;
            }

            return hr > 23;
        }

        public override string ToString()
        {
            int hour12 = Hour % 12;
            if (hour12 == 0) hour12 = 12;

            string period = Hour >= 12 ? "PM" : "AM";

            return $"{hour12:D2}:{Minute:D2}:{Second:D2}.{Millisecond:D3} {period}";
        }
    }
}