using UnityEngine;

// Mission "récupérer N objets". Mets-la sur un objet parent qui contient les Collectible en enfants.
// Quand tout est ramassé, elle peut donner un objet au joueur (ex : "echantillons" pour le terminal).
public class CollectMission : Mission
{
    [Header("Récompense (optionnel)")]
    [SerializeField] string grantsItemId = "";
    [SerializeField] string grantsItemLabel = "";

    Collectible[] items;
    bool granted;

    void Awake()
    {
        items = GetComponentsInChildren<Collectible>(true);
    }

    public int Total => items == null ? 0 : items.Length;

    public int CollectedCount
    {
        get
        {
            int n = 0;
            if (items != null) foreach (var c in items) if (c && c.Collected) n++;
            return n;
        }
    }

    public override bool IsDone => Total > 0 && CollectedCount >= Total;

    public override string Title => missionTitle + " (" + CollectedCount + "/" + Total + ")";

    void Update()
    {
        if (granted || !IsDone) return;
        granted = true;
        Inventory.Add(grantsItemId, grantsItemLabel);
        if (!string.IsNullOrEmpty(grantsItemLabel))
            ObstacleManager.Instance?.Notify("Objet obtenu : " + grantsItemLabel);
        ObstacleManager.Instance?.Refresh();
    }
}
