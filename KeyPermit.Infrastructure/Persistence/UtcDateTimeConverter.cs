using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace KeyPermit.Infrastructure.Persistence;

// Dates are stored as UTC; mark them as UTC when read so JSON ends with "Z"
public sealed class UtcDateTimeConverter : ValueConverter<DateTime, DateTime>
{
    public UtcDateTimeConverter()
        : base(
            v => v,
            v => DateTime.SpecifyKind(v, DateTimeKind.Utc))
    { }
}