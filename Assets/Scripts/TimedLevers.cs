
using UnityEngine;

// Mission "leviers synchronisés":
// Active le levier 1, puis atteins le levier 2 avant la fin du temps.
// Une fois les deux leviers activés, le joueur reçoit l'objet "courant".

public class TimedLevers : Mission
{
    [Header("Réglages")]
    [SerializeField] float windowSeconds = 14f;

    [Header("Objets (optionnel)")]
    [SerializeField] string requiredItemId = "";
    [SerializeField] string requiredItemLabel = "";

    [SerializeField] string grantsItemId = "courant";
    [SerializeField] string grantsItemLabel = "le courant";

    Lever[] levers;
    bool done;
    bool windowOpen;
    float activeUntil;

    public override bool IsDone => done;

    public override string Title
    {
        get
        {
            if (windowOpen && !done)
            {
                return missionTitle + " (" +
                    Mathf.CeilToInt(Mathf.Max(0f, activeUntil - Time.time)) +
                    " s)";
            }

            return missionTitle;
        }
    }

    void Awake()
    {
        levers = GetComponentsInChildren<Lever>(true);
    }

    void Update()
    {
        if (done || !windowOpen)
            return;

        if (Time.time < activeUntil)
            return;

        windowOpen = false;

        foreach (var lever in levers)
            lever.SetOn(false);

        ObstacleManager.Instance?.Notify(
            "Trop tard ! Le levier 1 s'est désactivé.",
            3f
        );
    }

    public void Pull(Lever lever)
    {
        if (done)
            return;

        var manager = ObstacleManager.Instance;

        // Vérifier un objet requis uniquement s'il est configuré.
        if (!string.IsNullOrWhiteSpace(requiredItemId) &&
            !Inventory.Has(requiredItemId))
        {
            manager?.Notify(
                "Il te faut " + requiredItemLabel + " !"
            );
            return;
        }

        // Activation du premier levier.
        if (lever.Number == 1)
        {
            windowOpen = true;
            activeUntil = Time.time + windowSeconds;

            lever.SetOn(true);

            manager?.Notify(
                "Levier 1 activé ! Atteins vite le levier 2 !",
                3f
            );
        }
        else
        {
            // Le premier levier doit être activé avant le deuxième.
            if (!windowOpen)
            {
                manager?.Notify("Active d'abord le levier 1 !");
                return;
            }

            // Vérifier le délai.
            if (Time.time >= activeUntil)
                return;

            lever.SetOn(true);
            windowOpen = false;
            done = true;

            // Donner la récompense au joueur.
            if (!string.IsNullOrWhiteSpace(grantsItemId))
            {
                Inventory.Add(grantsItemId, grantsItemLabel);
            }

            manager?.Notify("Courant synchronisé !");
            manager?.Refresh();
        }
    }
}
