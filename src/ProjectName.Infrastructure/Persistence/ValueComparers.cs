using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace ProjectName.Infrastructure.Persistence
{
    public static class ValueComparers
    {
        public static readonly ValueComparer<List<string>> StringList =
            new ValueComparer<List<string>>(
                (c1, c2) => (c1 ?? new List<string>()).SequenceEqual(c2 ?? new List<string>()),
                c => (c ?? new List<string>())
                        .Aggregate(0, (a, v) => HashCode.Combine(a, v == null ? 0 : v.GetHashCode())),
                c => c == null ? new List<string>() : c.ToList()
            );

        public static readonly ValueComparer<List<int>> IntList =
            new ValueComparer<List<int>>(
                (c1, c2) => (c1 ?? new List<int>()).SequenceEqual(c2 ?? new List<int>()),
                c => (c ?? new List<int>())
                        .Aggregate(0, (a, v) => HashCode.Combine(a, v.GetHashCode())),
                c => c == null ? new List<int>() : c.ToList()
            );
    }
}
