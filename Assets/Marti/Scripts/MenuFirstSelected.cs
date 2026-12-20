using UnityEngine;
using UnityEngine.EventSystems;

public class MenuFirstSelected : MonoBehaviour
{
    [SerializeField] private GameObject firstSelected;

    private void OnEnable()
    {
        // Hay que limpiar primero para que se actualice bien
        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(firstSelected);
    }
}
