using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.DualShock;
using UnityEngine.InputSystem.Switch;
using UnityEngine.InputSystem.XInput;

public class InputIconManager : MonoBehaviour
{
    public static InputIconManager instance; //singleton para que no se destruya entre escenas
    public enum ControlScheme { Keyboard, Xbox, PlayStation, Generic} //Enum con los distintos tipos de mando
    public ControlScheme Current = ControlScheme.Keyboard; //El mando que se esté usando en este momento, como predeterminado usamos el teclado
    public event Action<ControlScheme> OnSchemeChanged; //Un evento de Unity para cada vez que se toque un botón de un input distinto al anterior
    
    void Awake()
    {
        //Setear el singleton
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }

        //Si hay un mando conectade, cogemos el mando como predeterminado
        if (Gamepad.current != null) Current = GetScheme(Gamepad.current);
    }

    private void OnEnable() 
    { 
        //Suscribir una función al evento OnActionChange de InputSystem, que se llama cada vez que el jugador pulsa un botón (Necesario con eventos)
        InputSystem.onActionChange += OnActionChange;
    }
    private void OnDisable()
    {
        //Desuscribir la función del evento (Necesario con eventos)
        InputSystem.onActionChange -= OnActionChange; 
    }

    private void OnActionChange(object obj, InputActionChange change)
    {
        //Si el jugador no pulsa nada, no hace nada
        if (change != InputActionChange.ActionPerformed) return;

        //Detecta el dispositivo usado, solo lo hace si usa una acción que exista en el juego (si pulsa un botón sin asignar, devuelve null)
        InputDevice device = (obj as InputAction)?.activeControl?.device;
        if (device == null) return;

        //Comprueba que el dispositivo no sea el mismo que el anterior
        ControlScheme scheme = GetScheme(device);
        if (scheme == Current) return;

        //Llama al evento OnSchemeChanged devolviendo el dispositivo actual, este evento lo escucharán las imágenes de los botones para cambiar
        Current = scheme;
        OnSchemeChanged?.Invoke(Current);
    }


    private static ControlScheme GetScheme(InputDevice device)
    {
        //Devuelve el enum correspondiente dependiendo del dispositivo usado
        if (device is DualShockGamepad)
        {
            Cursor.visible = false; 
            return ControlScheme.PlayStation;
        }

        if (device is XInputController)
        {
            Cursor.visible = false; 
            return ControlScheme.Xbox;
        }

        if (device is Gamepad)
        {
            Cursor.visible = false; 
            return ControlScheme.Generic;
        } 

        Cursor.visible = true;
        return ControlScheme.Keyboard;
    }
}
