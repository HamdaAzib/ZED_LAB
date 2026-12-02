#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

// OUTIL D'EDITEUR : à placer dans Assets/Editor.
// Menu : Tools > Vérifier le niveau (scène ouverte)
// Analyse la scène et écrit dans la Console tout ce qui empêche les obstacles de fonctionner.
// Clique sur un message de la Console pour sélectionner l'objet concerné.
public static class LevelValidator
{
    static int errors, warnings;

    [MenuItem("Tools/Vérifier le niveau (scène ouverte)")]
    static void Run()
    {
        errors = 0; warnings = 0;
        Debug.Log("===== Vérification de la scène " + SceneManager.GetActiveScene().name + " =====");

        CheckMissingScripts();
        CheckPlayer();
        CheckEventSystem();

        foreach (var r in Object.FindObjectsByType<Repairable>(FindObjectsInactive.Include, FindObjectsSortMode.None)) CheckRepairable(r);
        foreach (var h in Object.FindObjectsByType<HazardZone>(FindObjectsInactive.Include, FindObjectsSortMode.None)) CheckHazard(h);
        foreach (var g in Object.FindObjectsByType<GrowingHazard>(FindObjectsInactive.Include, FindObjectsSortMode.None)) CheckLinked(g, g.gameObject, "Growing Hazard");
        foreach (var c in Object.FindObjectsByType<Collectible>(FindObjectsInactive.Include, FindObjectsSortMode.None)) CheckTrigger(c.gameObject, "Collectible");
        foreach (var v in Object.FindObjectsByType<Valve>(FindObjectsInactive.Include, FindObjectsSortMode.None)) CheckTrigger(v.gameObject, "Valve");
        foreach (var l in Object.FindObjectsByType<LaserBeam>(FindObjectsInactive.Include, FindObjectsSortMode.None)) CheckTrigger(l.gameObject, "Laser Beam");
        foreach (var m in Object.FindObjectsByType<ObstacleManager>(FindObjectsInactive.Include, FindObjectsSortMode.None)) CheckManager(m);

        if (errors == 0 && warnings == 0)
            Debug.Log("Aucun problème de configuration détecté. Si E ne marche toujours pas : clique dans la vue Game avant de jouer, et utilise Repair Debug.");
        else
            Debug.Log("Vérification terminée : " + errors + " erreur(s), " + warnings + " avertissement(s). Lis les messages au-dessus.");
    }

    static void Err(string msg, Object ctx) { errors++; Debug.LogError("[Vérif] " + msg, ctx); }
    static void Warn(string msg, Object ctx) { warnings++; Debug.LogWarning("[Vérif] " + msg, ctx); }

    static void CheckMissingScripts()
    {
        foreach (var root in SceneManager.GetActiveScene().GetRootGameObjects())
            foreach (var t in root.GetComponentsInChildren<Transform>(true))
            {
                int n = GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject);
                if (n > 0) Err("'" + t.name + "' a " + n + " script(s) manquant(s). Retire-le (⋮ > Remove Component) et remets le bon composant.", t.gameObject);
            }
    }

    static void CheckPlayer()
    {
        GameObject p = null;
        try { p = GameObject.FindGameObjectWithTag("Player"); } catch { }
        if (!p) { Err("Aucun objet avec le Tag 'Player'. Sélectionne ton joueur et mets Tag = Player.", null); return; }

        if (!p.GetComponent<Rigidbody2D>()) Err("Le joueur n'a pas de Rigidbody2D : aucune zone (trigger) ne peut le détecter.", p);
        var col = p.GetComponent<Collider2D>();
        if (!col) Err("Le joueur n'a pas de Collider2D sur l'objet qui porte le tag Player.", p);
        else if (col.isTrigger) Err("Le Collider2D du joueur est en 'Is Trigger' : décoche-le.", p);
        if (!p.GetComponent<PlayerController>()) Warn("Le joueur n'a pas le composant Player Controller.", p);
        if (!p.GetComponent<PlayerHealth>()) Warn("Le joueur n'a pas le composant Player Health (pas de dégâts ni de barre de vie).", p);
    }

    static void CheckEventSystem()
    {
        if (!Object.FindFirstObjectByType<UnityEngine.EventSystems.EventSystem>())
            Warn("Pas d'EventSystem : les boutons du menu pause ne réagiront pas.", null);
    }

    static void CheckTrigger(GameObject go, string kind)
    {
        var col = go.GetComponent<Collider2D>();
        if (!col) Err(kind + " sur '" + go.name + "' : pas de Collider2D.", go);
        else if (!col.isTrigger) Err(kind + " sur '" + go.name + "' : 'Is Trigger' n'est pas coché.", go);
        else if (!col.enabled) Err(kind + " sur '" + go.name + "' : le Collider2D est désactivé.", go);
    }

    static void CheckRepairable(Repairable r)
    {
        string n = r.gameObject.name;
        CheckTrigger(r.gameObject, "Repairable");

        var so = new SerializedObject(r);
        if (so.FindProperty("holdTime").floatValue <= 0f)
            Err("'" + n + "' : Hold Time doit être supérieur à 0.", r);

        string req = so.FindProperty("requiredItemId").stringValue;
        if (!string.IsNullOrEmpty(req))
            Warn("'" + n + "' : exige l'objet '" + req + "'. Sans cet objet, E ne répare pas (normal pour l'incendie et le terminal seulement).", r);

        foreach (var field in new[] { "brokenVisual", "progressBar", "hint" })
        {
            var obj = so.FindProperty(field).objectReferenceValue;
            if (!obj) { Warn("'" + n + "' : le champ '" + field + "' est vide (pas de retour visuel).", r); continue; }
            Transform t = obj is GameObject g ? g.transform : (Transform)obj;
            if (!t.IsChildOf(r.transform))
                Err("'" + n + "' : le champ '" + field + "' pointe vers '" + t.name + "' qui n'est PAS un enfant de cet obstacle (probablement celui d'une copie).", r);
        }
        var fixedObj = so.FindProperty("fixedVisual").objectReferenceValue;
        if (fixedObj)
        {
            Transform t = fixedObj is GameObject g2 ? g2.transform : (Transform)fixedObj;
            if (!t.IsChildOf(r.transform))
                Err("'" + n + "' : 'fixedVisual' pointe vers '" + t.name + "' qui n'est PAS un enfant de cet obstacle.", r);
        }

        if (string.IsNullOrEmpty(so.FindProperty("missionTitle").stringValue) || so.FindProperty("missionTitle").stringValue == "Mission")
            Warn("'" + n + "' : Mission Title n'est pas renseigné.", r);
    }

    static void CheckHazard(HazardZone h)
    {
        CheckTrigger(h.gameObject, "Hazard Zone");
        CheckLinked(h, h.gameObject, "Hazard Zone");
    }

    static void CheckLinked(Component c, GameObject go, string kind)
    {
        var so = new SerializedObject(c);
        var linked = so.FindProperty("linkedObstacle").objectReferenceValue as Repairable;
        if (!linked) { Warn(kind + " sur '" + go.name + "' : Linked Obstacle est vide (le danger ne disparaît jamais).", c); return; }
        if (!go.transform.IsChildOf(linked.transform) && go.transform != linked.transform)
            Warn(kind + " sur '" + go.name + "' : Linked Obstacle est '" + linked.name + "', qui n'est pas son parent. Vérifie que c'est voulu.", c);
    }

    static void CheckManager(ObstacleManager m)
    {
        var so = new SerializedObject(m);
        var arr = so.FindProperty("obstacles");
        for (int i = 0; i < arr.arraySize; i++)
            if (!arr.GetArrayElementAtIndex(i).objectReferenceValue)
                Err("ObstacleManager : l'élément " + i + " du tableau Obstacles est vide.", m);

        // Les Repairable de la scène qui ne sont pas dans le manager
        var inList = new HashSet<Object>();
        for (int i = 0; i < arr.arraySize; i++) inList.Add(arr.GetArrayElementAtIndex(i).objectReferenceValue);
        foreach (var r in Object.FindObjectsByType<Repairable>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            if (!inList.Contains(r)) Warn("'" + r.name + "' n'est pas dans le tableau Obstacles de ObstacleManager (la porte ne l'attendra pas).", r);

        if (!so.FindProperty("exitDoor").objectReferenceValue) Warn("ObstacleManager : Exit Door est vide (la porte ne sera pas verrouillée).", m);
        float limit = so.FindProperty("timeLimit").floatValue;
        if (limit > 0f && limit < 90f) Warn("ObstacleManager : Time Limit = " + limit + " s. Si le chrono atteint 0, le niveau redémarre : risque de croire que E ne marche pas.", m);
    }
}
#endif
