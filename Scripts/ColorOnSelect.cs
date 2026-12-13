using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

/// <summary>
/// Cambia el color del objeto mientras está seleccionado (agarrado).
/// Se basa en los eventos del interactable (selectEntered / selectExited),
/// así que funciona con cualquier interactor: rayo, mano, etc.
/// </summary>
[RequireComponent(typeof(XRBaseInteractable))]
public class ColorOnSelect : MonoBehaviour
{
    [SerializeField] private Color selectedColor = Color.green;
    [SerializeField, Tooltip("Si está desactivado, el objeto se queda con el color nuevo al soltarlo")]
    private bool revertOnRelease = true;

    // En URP Lit, el color principal se llama _BaseColor (material.color no funciona).
    private static readonly int BaseColor = Shader.PropertyToID("_BaseColor");

    private XRBaseInteractable interactable;
    private Renderer rend;
    private Color originalColor;

    private void Awake()
    {
        interactable = GetComponent<XRBaseInteractable>();
        rend = GetComponentInChildren<Renderer>();
        // rend.material crea una copia del material solo para este objeto,
        // así cambiar el color del cubo no cambia el de la esfera.
        originalColor = rend.material.GetColor(BaseColor);
    }

    private void OnEnable()
    {
        interactable.selectEntered.AddListener(OnSelectEntered);
        interactable.selectExited.AddListener(OnSelectExited);
    }

    private void OnDisable()
    {
        interactable.selectEntered.RemoveListener(OnSelectEntered);
        interactable.selectExited.RemoveListener(OnSelectExited);
    }

    private void OnSelectEntered(SelectEnterEventArgs args) =>
        rend.material.SetColor(BaseColor, selectedColor);

    private void OnSelectExited(SelectExitEventArgs args)
    {
        if (revertOnRelease) rend.material.SetColor(BaseColor, originalColor);
    }
}