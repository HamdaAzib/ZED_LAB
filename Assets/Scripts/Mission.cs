using UnityEngine;

// Classe de base de toutes les missions du niveau (réparation, collecte...).
// ObstacleManager affiche leur titre dans la liste et déverrouille la porte
// quand toutes les missions obligatoires sont terminées.
public abstract class Mission : MonoBehaviour
{
    [Header("Mission")]
    [SerializeField] protected string missionTitle = "Mission";
    [SerializeField] bool optional = false;     // true = mission bonus, n'empêche pas de sortir

    public bool Optional => optional;
    public abstract bool IsDone { get; }
    public virtual string Title => missionTitle;
}
