using System.Collections.Generic;

// Sac à dos du joueur (extincteur, échantillons, clé...). Vidé au début de chaque niveau.
public static class Inventory
{
    static readonly Dictionary<string, string> items = new Dictionary<string, string>();

    public static void Add(string id, string label = null)
    {
        if (string.IsNullOrEmpty(id)) return;
        items[id] = string.IsNullOrEmpty(label) ? id : label;
    }

    // Un identifiant vide veut dire "aucun objet requis"
    public static bool Has(string id)
    {
        return string.IsNullOrEmpty(id) || items.ContainsKey(id);
    }

    public static void Clear()
    {
        items.Clear();
    }

    public static string Describe()
    {
        return string.Join(", ", items.Values);
    }
}
