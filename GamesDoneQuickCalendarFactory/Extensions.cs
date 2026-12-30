using Google.Apis.Calendar.v3.Data;
using Ical.Net.DataTypes;
using Ical.Net.Proxies;
using System.Diagnostics.Contracts;
using System.Drawing;
using Calendar = Ical.Net.Calendar;
using Event = Google.Apis.Calendar.v3.Data.Event;

namespace GamesDoneQuickCalendarFactory;

public static class Extensions {

    extension(CalDateTime dateTime) {

        [Pure]
        public EventDateTime asGoogleEventDateTime => new() { DateTimeDateTimeOffset = dateTime.ToZonedDateTime().ToDateTimeOffset(), TimeZone = dateTime.TimeZoneName };

    }

    extension(CalendarEvent calendarEvent) {

        [Pure]
        public Event asGoogleEvent => new() {
            ICalUID      = calendarEvent.Uid,
            Start        = calendarEvent.Start!.asGoogleEventDateTime,
            End          = calendarEvent.Start!.Add(calendarEvent.Duration!.Value).asGoogleEventDateTime,
            Summary      = calendarEvent.Summary,
            Description  = calendarEvent.Description,
            Location     = calendarEvent.Location,
            Visibility   = "public",
            Transparency = "transparent" // show me as available
        };

        [Pure]
        private bool EqualsFast(CalendarEvent? other) =>
            other != null &&
            calendarEvent.Uid == other.Uid &&
            calendarEvent.Summary == other.Summary &&
            calendarEvent.Location == other.Location &&
            calendarEvent.Description == other.Description &&
            calendarEvent.DtStart!.Value.Equals(other.DtStart!.Value) &&
            calendarEvent.Duration!.Value.Equals(other.Duration!.Value, fucked: false);

    }

    /// <summary>
    /// Checks if two calendars have equal lists of events. Both calendars' event lists must already be sorted the same (such as ascending start time) for vastly improved CPU and memory usage compared to <see cref="Calendar.Equals(Ical.Net.CalendarObject)"/>.
    /// </summary>
    /// <param name="a">a <see cref="Calendar"/></param>
    /// <param name="b">another <see cref="Calendar"/></param>
    /// <returns><c>true</c> if <paramref name="a"/> and <paramref name="b"/> have the same events in the same order, or <c>false</c> otherwise</returns>
    [Pure]
    public static bool EqualsPresorted(this Calendar a, Calendar? b) {
        if (b is null) {
            return false;
        }

        IUniqueComponentList<CalendarEvent> eventsA = a.Events;
        IUniqueComponentList<CalendarEvent> eventsB = b.Events;

        return eventsA.Count == eventsB.Count && !eventsA.Where((eventA, i) => !eventA.EqualsFast(eventsB[i])).Any();
    }

    extension(KnownColor knownColor) {

        public bool isCssColor => knownColor is >= KnownColor.Transparent and <= KnownColor.YellowGreen or KnownColor.RebeccaPurple;

    }

    extension(Color color) {

        // The # prefix is optional: https://github.com/badges/shields/blob/master/badge-maker/README.md#colors
        public string rgbHexString => color.R % 0x11 == 0 && color.G % 0x11 == 0 && color.B % 0x11 == 0
            ? $"{color.R / 0x11:x1}{color.G / 0x11:x1}{color.B / 0x11:x1}"
            : $"{color.R:x2}{color.G:x2}{color.B:x2}";

    }

}