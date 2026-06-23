using UnityEngine;
using UnityEngine.EventSystems;

public class EventListenerCleaner: MonoBehaviour
{
    private void Awake()
    {
        if (EventSystem.current != null && EventSystem.current != this.GetComponent<EventSystem>())
        {
            Debug.Log("[i] Extra Event System found and destroyed.");
            Destroy(this.gameObject);
        }
    }
}
