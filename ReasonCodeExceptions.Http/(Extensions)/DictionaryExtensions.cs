namespace ReasonCodeExceptions.Http;

internal static class DictionaryExtensions
{
    public static IDictionary<TKey, TValue> MergeWith<TKey, TValue>(this IDictionary<TKey, TValue> to, params IDictionary<TKey, TValue>[] fromDictionaries) where TKey : class
    {
        foreach (var dictionary in fromDictionaries)
        {
            foreach (var item in dictionary)
            {
                to[item.Key] = item.Value;
            }
        }

        return to;
    }
}