using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

// Puzzle des plaques : au pupitre (E), les plaques s'allument dans un certain ordre.
// Le joueur doit ensuite marcher dessus dans le même ordre. Une erreur remet à zéro et blesse.
// A mettre sur le pupitre (Box Collider 2D Is Trigger = zone du pupitre) ; les PressurePlate sont ses enfants.
[RequireComponent(typeof(Collider2D))]
public class PlateSequence : Mission
{
    [Header("Puzzle")]
    [SerializeField] int sequenceLength = 5;
    [SerializeField] float flashTime = 0.6f;
    [SerializeField] float gapTime = 0.3f;
    [SerializeField] float wrongDamage = 15f;

    [Header("Objets (optionnel)")]
    [SerializeField] string requiredItemId = "";
    [SerializeField] string requiredItemLabel = "";
    [SerializeField] string grantsItemId = "";
    [SerializeField] string grantsItemLabel = "";

    [Header("Visuels")]
    [SerializeField] GameObject brokenVisual;
    [SerializeField] GameObject fixedVisual;
    [SerializeField] GameObject hint;

    PressurePlate[] plates;
    int[] seq;
    int index;
    bool done, previewing, playerInside;
    PlayerHealth health;

    public override bool IsDone => done;

    public override string Title
    {
        get
        {
            if (seq != null && !done) return missionTitle + " (" + index + "/" + seq.Length + ")";
            return missionTitle;
        }
    }

    void Awake()
    {
        plates = GetComponentsInChildren<PressurePlate>(true);
    }

    void Start()
    {
        if (hint) hint.SetActive(false);
        if (fixedVisual) fixedVisual.SetActive(false);
        health = FindFirstObjectByType<PlayerHealth>();
    }

    void Update()
    {
        if (done) return;

        bool has = Inventory.Has(requiredItemId);
        if (hint) hint.SetActive(playerInside && has && !previewing);

        if (playerInside && Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
        {
            if (!has) ObstacleManager.Instance?.Notify("Il te faut " + requiredItemLabel + " !");
            else if (!previewing) StartCoroutine(Preview());
        }
    }

    IEnumerator Preview()
    {
        previewing = true;
        index = 0;
        if (seq == null) Generate();

        ObstacleManager.Instance?.Notify("Mémorise la séquence !", 1.5f);
        yield return new WaitForSeconds(0.8f);

        foreach (int id in seq)
        {
            var p = Find(id);
            if (p) p.Flash(flashTime);
            yield return new WaitForSeconds(flashTime + gapTime);
        }

        previewing = false;
        ObstacleManager.Instance?.Notify("A toi ! Marche sur les plaques dans l'ordre.", 3f);
    }

    void Generate()
    {
        seq = new int[Mathf.Max(1, sequenceLength)];
        int prev = -1;
        for (int i = 0; i < seq.Length; i++)
        {
            int v;
            do { v = Random.Range(0, plates.Length); } while (v == prev && plates.Length > 1);
            seq[i] = v;
            prev = v;
        }
    }

    PressurePlate Find(int id)
    {
        foreach (var p in plates) if (p.Id == id) return p;
        return null;
    }

    public void Step(PressurePlate plate)
    {
        if (done || previewing || seq == null) return;

        if (plate.Id == seq[index])
        {
            plate.Flash(0.3f);
            index++;
            if (index >= seq.Length) Complete();
        }
        else
        {
            index = 0;
            if (health) health.TakeDamage(wrongDamage);
            ObstacleManager.Instance?.Notify("Mauvaise plaque ! Retourne au pupitre pour revoir la séquence.", 3f);
        }
    }

    void Complete()
    {
        done = true;
        if (brokenVisual) brokenVisual.SetActive(false);
        if (fixedVisual) fixedVisual.SetActive(true);
        if (hint) hint.SetActive(false);
        Inventory.Add(grantsItemId, grantsItemLabel);
        ObstacleManager.Instance?.Notify("Séquence validée !");
        ObstacleManager.Instance?.Refresh();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player")) playerInside = true;
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player")) playerInside = false;
    }
}
