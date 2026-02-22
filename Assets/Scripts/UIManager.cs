using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;

public class UIManager : MonoBehaviour
{
    Canvas canvas;
    CanvasScaler scaler;
    Font fuente;
    Text textoEstado;

    void Start()
    {
        fuente = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (fuente == null)
            fuente = Resources.GetBuiltinResource<Font>("Arial.ttf");
        CrearCanvas();
        CrearTitulo();
        CrearIconos();
        CrearBotones();
        CrearEnlacesIzquierda();
        CrearEnlacesDerecha();
        CrearTextoEstado();
    }

    void CrearCanvas()
    {
        GameObject canvasObj = new GameObject("CanvasUI");
        canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;

        canvasObj.AddComponent<GraphicRaycaster>();

        // Crear EventSystem si no existe (necesario para que funcionen los clics)
        if (FindObjectOfType<EventSystem>() == null)
        {
            GameObject eventSystem = new GameObject("EventSystem");
            eventSystem.AddComponent<EventSystem>();
            eventSystem.AddComponent<InputSystemUIInputModule>();
        }
    }

    void CrearTitulo()
    {
        GameObject fondoObj = CrearPanel("TituloFondo",
            new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
            new Vector2(0, -60), new Vector2(800, 80), new Color(0.2f, 0.2f, 0.6f, 0.9f));

        GameObject txtObj = new GameObject("TituloTexto");
        txtObj.transform.SetParent(fondoObj.transform, false);
        Text txt = txtObj.AddComponent<Text>();
        txt.text = "Mi Aplicacion Interactiva";
        txt.font = fuente;
        txt.fontSize = 48;
        txt.alignment = TextAnchor.MiddleCenter;
        txt.color = Color.white;
        txt.fontStyle = FontStyle.Bold;
        RectTransform txtRect = txtObj.GetComponent<RectTransform>();
        txtRect.anchorMin = Vector2.zero;
        txtRect.anchorMax = Vector2.one;
        txtRect.sizeDelta = Vector2.zero;
        txtRect.anchoredPosition = Vector2.zero;
    }

    void CrearIconos()
    {
        Color[] colores = {
            new Color(0.9f, 0.3f, 0.3f),
            new Color(0.3f, 0.9f, 0.3f),
            new Color(0.3f, 0.3f, 0.9f),
            new Color(0.9f, 0.9f, 0.3f)
        };
        string[] nombres = { "Juegos", "Musica", "Videos", "Fotos" };

        float inicioX = -300f;
        float espaciado = 200f;

        for (int i = 0; i < 4; i++)
        {
            float posX = inicioX + (i * espaciado);
            GameObject icono = CrearPanel("Icono_" + nombres[i],
                new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f),
                new Vector2(posX, 50), new Vector2(140, 140), colores[i]);

            // Hacer el icono clickeable
            Button btnIcono = icono.AddComponent<Button>();
            ColorBlock cbIcono = btnIcono.colors;
            cbIcono.highlightedColor = colores[i] * 1.3f;
            cbIcono.pressedColor = colores[i] * 0.6f;
            btnIcono.colors = cbIcono;

            string nombreIcono = nombres[i];
            btnIcono.onClick.AddListener(() => MostrarEstado("Seccion " + nombreIcono + " seleccionada"));

            CrearTexto("Label_" + nombres[i], nombres[i],
                new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
                new Vector2(posX, -35), new Vector2(140, 30), 20, Color.white, FontStyle.Normal);

            // Simbolo dentro del icono
            GameObject simbolo = new GameObject("Simbolo");
            simbolo.transform.SetParent(icono.transform, false);
            Text simTxt = simbolo.AddComponent<Text>();
            simTxt.text = ObtenerSimbolo(i);
            simTxt.font = fuente;
            simTxt.fontSize = 50;
            simTxt.alignment = TextAnchor.MiddleCenter;
            simTxt.color = Color.white;
            simTxt.raycastTarget = false;
            RectTransform simRect = simbolo.GetComponent<RectTransform>();
            simRect.anchorMin = Vector2.zero;
            simRect.anchorMax = Vector2.one;
            simRect.sizeDelta = Vector2.zero;
            simRect.anchoredPosition = Vector2.zero;
        }
    }

    string ObtenerSimbolo(int index)
    {
        switch (index)
        {
            case 0: return "▶";
            case 1: return "♫";
            case 2: return "■";
            case 3: return "◘";
            default: return "●";
        }
    }

    void CrearBotones()
    {
        string[] textos = { "Iniciar", "Configuracion", "Salir" };
        Color[] colores = {
            new Color(0.2f, 0.6f, 0.2f),
            new Color(0.2f, 0.4f, 0.8f),
            new Color(0.8f, 0.2f, 0.2f)
        };

        float inicioX = -250f;
        float espaciado = 250f;

        for (int i = 0; i < 3; i++)
        {
            float posX = inicioX + (i * espaciado);
            GameObject btnObj = new GameObject("Boton_" + textos[i]);
            btnObj.transform.SetParent(canvas.transform, false);

            Image img = btnObj.AddComponent<Image>();
            img.color = colores[i];

            Button btn = btnObj.AddComponent<Button>();
            btn.targetGraphic = img;
            ColorBlock cb = btn.colors;
            cb.highlightedColor = colores[i] * 1.2f;
            cb.pressedColor = colores[i] * 0.8f;
            btn.colors = cb;

            RectTransform rect = btnObj.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = new Vector2(posX, -150);
            rect.sizeDelta = new Vector2(200, 60);

            // Texto del boton
            GameObject txtObj = new GameObject("Texto");
            txtObj.transform.SetParent(btnObj.transform, false);
            Text txt = txtObj.AddComponent<Text>();
            txt.text = textos[i];
            txt.font = fuente;
            txt.fontSize = 24;
            txt.alignment = TextAnchor.MiddleCenter;
            txt.color = Color.white;
            RectTransform txtRect = txtObj.GetComponent<RectTransform>();
            txtRect.anchorMin = Vector2.zero;
            txtRect.anchorMax = Vector2.one;
            txtRect.sizeDelta = Vector2.zero;
            txtRect.anchoredPosition = Vector2.zero;

            int index = i;
            btn.onClick.AddListener(() => OnBotonClick(index));
        }
    }

    void OnBotonClick(int index)
    {
        switch (index)
        {
            case 0:
                MostrarEstado("Aplicacion iniciada correctamente");
                break;
            case 1:
                Screen.fullScreen = !Screen.fullScreen;
                MostrarEstado("Pantalla: " + (Screen.fullScreen ? "Ventana" : "Completa"));
                break;
            case 2:
                MostrarEstado("Cerrando aplicacion...");
                Application.Quit();
                #if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
                #endif
                break;
        }
    }

    void CrearTextoEstado()
    {
        GameObject fondoObj = CrearPanel("EstadoFondo",
            new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0.5f, 0f),
            new Vector2(0, 50), new Vector2(600, 45), new Color(0.1f, 0.1f, 0.1f, 0.8f));

        GameObject txtObj = new GameObject("EstadoTexto");
        txtObj.transform.SetParent(fondoObj.transform, false);
        textoEstado = txtObj.AddComponent<Text>();
        textoEstado.text = "Bienvenido - Selecciona una opcion";
        textoEstado.font = fuente;
        textoEstado.fontSize = 22;
        textoEstado.alignment = TextAnchor.MiddleCenter;
        textoEstado.color = new Color(0.7f, 1f, 0.7f);
        RectTransform txtRect = txtObj.GetComponent<RectTransform>();
        txtRect.anchorMin = Vector2.zero;
        txtRect.anchorMax = Vector2.one;
        txtRect.sizeDelta = Vector2.zero;
        txtRect.anchoredPosition = Vector2.zero;
    }

    void MostrarEstado(string mensaje)
    {
        if (textoEstado != null)
            textoEstado.text = mensaje;
    }

    void AbrirEnlace(string url, string nombre)
    {
        MostrarEstado("Abriendo " + nombre + "...");
        Application.OpenURL(url);
    }

    void CrearEnlacesIzquierda()
    {
        string[] nombres = { "Unity Learn", "Unity Docs", "Unity Asset Store" };
        string[] urls = {
            "https://learn.unity.com",
            "https://docs.unity3d.com",
            "https://assetstore.unity.com"
        };

        for (int i = 0; i < 3; i++)
        {
            float posY = 100 - (i * 60);
            GameObject enlace = CrearEnlace("EnlaceIzq_" + i, nombres[i], urls[i],
                new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(0f, 0.5f),
                new Vector2(120, posY), new Vector2(220, 45));
        }

        CrearTexto("TituloIzq", "Enlaces",
            new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(0f, 0.5f),
            new Vector2(120, 170), new Vector2(220, 40), 26, Color.white, FontStyle.Bold);
    }

    void CrearEnlacesDerecha()
    {
        string[] nombres = { "Game Dev", "Brackeys", "Febucci UI" };
        string[] urls = {
            "https://www.gamedev.net",
            "https://www.youtube.com/@Brackeys",
            "https://blog.febucci.com/2018/10/unity-ui-tutorial/"
        };

        for (int i = 0; i < 3; i++)
        {
            float posY = 100 - (i * 60);
            GameObject enlace = CrearEnlace("EnlaceDer_" + i, nombres[i], urls[i],
                new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(1f, 0.5f),
                new Vector2(-120, posY), new Vector2(220, 45));
        }

        CrearTexto("TituloDer", "Recursos",
            new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(1f, 0.5f),
            new Vector2(-120, 170), new Vector2(220, 40), 26, Color.white, FontStyle.Bold);
    }

    GameObject CrearEnlace(string nombre, string texto, string url,
        Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot,
        Vector2 pos, Vector2 size)
    {
        GameObject obj = new GameObject(nombre);
        obj.transform.SetParent(canvas.transform, false);

        Image img = obj.AddComponent<Image>();
        img.color = new Color(0.15f, 0.15f, 0.4f, 0.85f);

        Button btn = obj.AddComponent<Button>();
        btn.targetGraphic = img;
        ColorBlock cb = btn.colors;
        cb.highlightedColor = new Color(0.3f, 0.3f, 0.7f);
        cb.pressedColor = new Color(0.1f, 0.1f, 0.3f);
        btn.colors = cb;

        string enlaceUrl = url;
        string enlaceNombre = texto;
        btn.onClick.AddListener(() => AbrirEnlace(enlaceUrl, enlaceNombre));

        RectTransform rect = obj.GetComponent<RectTransform>();
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.pivot = pivot;
        rect.anchoredPosition = pos;
        rect.sizeDelta = size;

        GameObject txtObj = new GameObject("Texto");
        txtObj.transform.SetParent(obj.transform, false);
        Text txt = txtObj.AddComponent<Text>();
        txt.text = texto;
        txt.font = fuente;
        txt.fontSize = 18;
        txt.alignment = TextAnchor.MiddleCenter;
        txt.color = new Color(0.6f, 0.8f, 1f);
        txt.fontStyle = FontStyle.Normal;
        txt.raycastTarget = false;
        RectTransform txtRect = txtObj.GetComponent<RectTransform>();
        txtRect.anchorMin = Vector2.zero;
        txtRect.anchorMax = Vector2.one;
        txtRect.sizeDelta = Vector2.zero;
        txtRect.anchoredPosition = Vector2.zero;

        return obj;
    }

    GameObject CrearTexto(string nombre, string contenido,
        Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot,
        Vector2 pos, Vector2 size, int fontSize, Color color, FontStyle style)
    {
        GameObject obj = new GameObject(nombre);
        obj.transform.SetParent(canvas.transform, false);

        Text txt = obj.AddComponent<Text>();
        txt.text = contenido;
        txt.font = fuente;
        txt.fontSize = fontSize;
        txt.alignment = TextAnchor.MiddleCenter;
        txt.color = color;
        txt.fontStyle = style;

        RectTransform rect = obj.GetComponent<RectTransform>();
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.pivot = pivot;
        rect.anchoredPosition = pos;
        rect.sizeDelta = size;

        return obj;
    }

    GameObject CrearPanel(string nombre,
        Vector2 anchorMin, Vector2 anchorMax, Vector2 pivot,
        Vector2 pos, Vector2 size, Color color)
    {
        GameObject obj = new GameObject(nombre);
        obj.transform.SetParent(canvas.transform, false);

        Image img = obj.AddComponent<Image>();
        img.color = color;

        RectTransform rect = obj.GetComponent<RectTransform>();
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.pivot = pivot;
        rect.anchoredPosition = pos;
        rect.sizeDelta = size;

        return obj;
    }
}
