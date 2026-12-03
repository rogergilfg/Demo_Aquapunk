using UnityEngine;
using UnityEngine.UI;
using static InputIconManager;


public class ButtonIcon : MonoBehaviour
{
    [SerializeField] private Image image; //El componente Image
    //Los sprites para cada dispositivo
    [SerializeField] private Sprite keyboard; 
    [SerializeField] private Sprite xbox;
    [SerializeField] private Sprite playStation;

    void OnEnable()
    {
        //Suscribe la función de cambiar el sprite al evento OnSchemeChanged para que se ejecute cada vez que se cambia el esquema
        InputIconManager.instance.OnSchemeChanged += Refresh;
        Refresh(InputIconManager.instance.Current); //Pone directamente el dispositivo actual por si se cambió mientras el objeto estaba desactivado
    }

    private void OnDisable()
    {
        //Desuscribe la función del evento
        InputIconManager.instance.OnSchemeChanged -= Refresh;
    }

    private void Refresh(ControlScheme scheme)
    {
        //Un switch que cambia el sprite dependiendo del Enum que se le de
        switch (scheme)
        {
            case ControlScheme.Xbox: image.sprite = xbox; break;
            case ControlScheme.PlayStation: image.sprite = playStation; break;
            case ControlScheme.Generic: image.sprite = xbox; break; //La mayoría de mandos sin marca usan el esquema de XBOX
            default: image.sprite = keyboard; break; //Si no es ningún mando, ponemos teclado
        }
    }
}
