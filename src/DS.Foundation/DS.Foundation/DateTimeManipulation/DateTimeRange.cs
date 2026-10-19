using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS.Foundation.DateTimeManipulation
{
    public class DateTimeRange
    {
        private DateTime _startDate;
        private DateTime _endDate;

        public DateTime StartDate
        {
            get { return _startDate; }
        }

        public DateTime EndDate
        {
            get { return _endDate; }
        }

        /// <summary>
        /// Creates a DateTime Range from especified date
        /// </summary>
        /// <param name="startDate"></param>
        /// <param name="days"></param>
        /// <returns></returns>
        public static DateTimeRange GetDateTimeRangeFrom(DateTime startDate, int days)
        {
            int year = startDate.Year;
            int month = startDate.Month;
            int day = startDate.Day;

            var range = new DateTimeRange();
            var date = new DateTime(year, month, day);
            range._startDate = date;
            range._endDate = date.AddDays(days).AddDays(1).AddSeconds(-1);

            return range;
        }

        /// <summary>
        /// Creates a range from 00:00:00 of the start date to 23:59:59 of the end date. The time of day of both dates is ignored.
        /// </summary>
        public static DateTimeRange GetDateTimeRange(DateTime startDate, DateTime endDate)
        {
            var days = (endDate.Date - startDate.Date).Days;
            var range = GetDateTimeRangeFrom(startDate, days);
            return range;
        }

        /// <summary>
        /// Toma la fecha del sistema y crea un DateTimeRange que abarca todo el dia
        /// </summary>
        /// <returns></returns>
        public static DateTimeRange GetTodayDateTimeRange()
        {
            var now = DateTime.Now;
            var year = now.Year;
            var month = now.Month;
            var day = now.Day;

            var range = new DateTimeRange();
            range._startDate = new DateTime(year, month, day, 0, 0, 0);
            range._endDate = range._startDate.AddDays(1).AddSeconds(-1);

            return range;

        }


        /// <summary>
        /// Toma la fecha del sistema y crea un DateTimeRange que abarca toda la semana, de lunes 00:00:00 a domingo 23:59:59
        /// </summary>
        /// <returns></returns>
        public static DateTimeRange GetThisWeekDateTimeRange()
        {
            var now = DateTime.Now;
            var year = now.Year;
            var month = now.Month;
            var day = now.Day;
            var daysSinceMonday = ((int)now.DayOfWeek + 6) % 7;

            var range = new DateTimeRange();
            var today = new DateTime(year, month, day, 0, 0, 0);
            range._startDate = today.AddDays(-daysSinceMonday);
            range._endDate = range._startDate.AddDays(7).AddSeconds(-1);

            return range;

        }

        public static DateTimeRange GetThisMonthDateTimeRange()
        {
            var now = DateTime.Now;
            var year = now.Year;
            var month = now.Month;

            var range = new DateTimeRange();
            range._startDate = new DateTime(year, month, 1, 0, 0, 0);
            range._endDate = range._startDate.AddMonths(1).AddSeconds(-1);

            return range;
        }

    }
}
