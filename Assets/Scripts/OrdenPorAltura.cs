using UnityEngine;
using UnityEngine.Rendering;

// Hace que personajes y props de la calle se dibujen delante o detras segun donde apoyan en el suelo.
// Renderer2D ordena por (y + z), asi que bajar la z hasta los pies ordena por los pies sin mover nada en pantalla.
// Props con el pivote abajo: Altura Pies = 0. Personajes: distancia del origen del objeto a los pies.
[DisallowMultipleComponent]
public class OrdenPorAltura : MonoBehaviour
{
    private const int OrdenCalle = 15;

    [SerializeField, Min(0f)] private float alturaPies = 0f;

    private void Reset()
    {
        Configurar();
    }

    private void Awake()
    {
        Configurar();
    }

    private void Configurar()
    {
        if (TryGetComponent(out SortingGroup grupo))
        {
            grupo.sortingOrder = OrdenCalle;
        }
        else if (TryGetComponent(out SpriteRenderer sprite))
        {
            sprite.sortingOrder = OrdenCalle;
            sprite.spriteSortPoint = SpriteSortPoint.Pivot;
        }
    }

    // En LateUpdate porque PlayerController pone la z a 0 al limitar la altura.
    private void LateUpdate()
    {
        Vector3 posicion = transform.position;
        if (Mathf.Approximately(posicion.z, -alturaPies)) return;

        posicion.z = -alturaPies;
        transform.position = posicion;
    }
}
