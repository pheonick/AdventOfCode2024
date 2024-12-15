namespace AdventOfCode2024
{
    public static class ListExtensions
    {
        public static bool TryAdd<T>(this List<T> list, T element)
        {
            if (!list.Contains(element))
            {
                list.Add(element);
                return true;
            }

            return false;
        }
    }
}
