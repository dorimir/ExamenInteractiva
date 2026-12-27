using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

// Abajo de la pantalla: nombre del jugador de la escena y boton para pasar al siguiente
public class PlayerSceneUI : MonoBehaviour
{
    static readonly string[] scenes = { "OSLA", "Q_LEARNER", "A_STAR" };
    static readonly string[] names = { "OSLA", "Q-Learning", "A*" };

    void Start()
    {
        int current = System.Array.IndexOf(scenes, SceneManager.GetActiveScene().name);
        if (current < 0) current = 0;
        int next = (current + 1) % scenes.Length;

        Canvas canvas = FindObjectOfType<Canvas>();
        if (FindObjectOfType<EventSystem>() == null)
            new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));

        // Nombre del jugador (abajo en el centro)
        TMP_Text label = MakeText("NombreJugador", canvas.transform, "Jugador: " + names[current], 36);
        Place(label.rectTransform, new Vector2(0.5f, 0), new Vector2(0, 10), new Vector2(600, 50));

        // Boton para cambiar de escena (abajo a la derecha)
        var buttonGo = new GameObject("BotonSiguiente", typeof(RectTransform), typeof(Image), typeof(Button));
        buttonGo.transform.SetParent(canvas.transform, false);
        buttonGo.GetComponent<Image>().color = new Color(0.05f, 0.35f, 0.12f);
        Place((RectTransform)buttonGo.transform, new Vector2(1, 0), new Vector2(-30, 30), new Vector2(320, 60));
        TMP_Text buttonText = MakeText("Texto", buttonGo.transform, "Siguiente: " + names[next], 28);
        buttonText.rectTransform.anchorMin = Vector2.zero;
        buttonText.rectTransform.anchorMax = Vector2.one;
        buttonText.rectTransform.offsetMin = buttonText.rectTransform.offsetMax = Vector2.zero;

        buttonGo.GetComponent<Button>().onClick.AddListener(() => SceneManager.LoadScene(scenes[next]));
    }

    TMP_Text MakeText(string name, Transform parent, string text, float size)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        var tmp = go.AddComponent<TextMeshProUGUI>();
        tmp.text = text;
        tmp.fontSize = size;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = Color.white;
        return tmp;
    }

    // Coloca un elemento anclado a un punto de la pantalla (0,0 = abajo izquierda; 1,0 = abajo derecha)
    void Place(RectTransform rt, Vector2 anchor, Vector2 offset, Vector2 size)
    {
        rt.anchorMin = rt.anchorMax = rt.pivot = anchor;
        rt.anchoredPosition = offset;
        rt.sizeDelta = size;
    }
}
