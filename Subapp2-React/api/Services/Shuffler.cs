namespace QuizCraft.Api.Services;

// Fisher-Yates shuffle, moved here from HomeController in Subapp 1.
public static class Shuffler
{
    public static void Shuffle<T>(IList<T> items)
    {
        for (var index = items.Count - 1; index > 0; index--)
        {
            var otherIndex = Random.Shared.Next(index + 1);
            (items[index], items[otherIndex]) = (items[otherIndex], items[index]);
        }
    }

    public static List<T> Shuffled<T>(IEnumerable<T> items)
    {
        var list = items.ToList();
        Shuffle(list);
        return list;
    }
}
