namespace CommonLib;

public static class LinqExtensions
{
    public static IEnumerable<(T item, int index)> SelectWithIndex<T>(this IEnumerable<T> source, Func<string, int, IEnumerable<(int y, int index)>> value)
    {
        return source.Select((item, index) => (item, index));
    }
}