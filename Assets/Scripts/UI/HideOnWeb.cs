using UnityEngine;
using UnityEngine.UI;

// Macht dieses Objekt im Web-Build unsichtbar und nicht klickbar (z. B. einen Quit-Knopf),
// weil man einen Browser-Tab nicht per Application.Quit() schließen kann.
// Das GameObject selbst bleibt aktiv, damit andere Skripte es weiterhin
// mit SetActive(true/false) ein- und ausschalten können, ohne dass etwas kaputtgeht.
// Im Editor und im Windows-Build bleibt alles wie gehabt.
public class HideOnWeb : MonoBehaviour
{
    private void Awake()
    {
        if (Application.platform != RuntimePlatform.WebGLPlayer)
            return;

        // Alle sichtbaren UI-Teile (Bild, Text) ausblenden
        foreach (Graphic graphic in GetComponentsInChildren<Graphic>(true))
        {
            graphic.enabled = false;
        }

        // Knopf nicht mehr klickbar machen
        foreach (Selectable selectable in GetComponentsInChildren<Selectable>(true))
        {
            selectable.interactable = false;
        }
    }
}