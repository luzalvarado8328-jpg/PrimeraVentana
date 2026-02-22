using UnityEngine;

public class UILoader : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void AutoCargar()
    {
        if (Object.FindObjectOfType<UIManager>() == null)
        {
            GameObject manager = new GameObject("UIManager");
            manager.AddComponent<UIManager>();
        }
    }
}
