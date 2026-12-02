using UnityEngine;

// Mission "fermer les vannes dans le bon ordre". Mets-la sur un objet parent qui contient les Valve en enfants.
// Une erreur d'ordre rouvre toutes les vannes et inflige des dégâts.
public class ValveSequence : Mission
{
    [SerializeField] float wrongOrderDamage = 10f;

    Valve[] valves;
    int next = 1;

    void Awake()
    {
        valves = GetComponentsInChildren<Valve>(true);
    }

    public override bool IsDone => valves != null && valves.Length > 0 && next > valves.Length;

    public override string Title
    {
        get
        {
            int closed = valves == null ? 0 : Mathf.Min(next - 1, valves.Length);
            int total = valves == null ? 0 : valves.Length;
            return missionTitle + " (" + closed + "/" + total + ")";
        }
    }

    public void Press(Valve valve)
    {
        if (IsDone) return;
        var manager = ObstacleManager.Instance;

        if (valve.Number == next)
        {
            valve.SetClosed(true);
            next++;
            if (IsDone) manager?.Notify("Toutes les vannes sont fermées !");
            else manager?.Notify("Vanne " + valve.Number + " fermée.");
            manager?.Refresh();
        }
        else
        {
            foreach (var v in valves) v.SetClosed(false);
            next = 1;
            manager?.Notify("Mauvais ordre ! Les vannes se rouvrent.", 3f);
            var health = FindFirstObjectByType<PlayerHealth>();
            if (health) health.TakeDamage(wrongOrderDamage);
        }
    }
}
