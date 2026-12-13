using TMPro;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

/// <summary>
/// Actualiza un texto de la UI cuando el objeto se agarra o se suelta:
/// estado, mano con la que se agarra y número de veces que se ha cogido.
/// </summary>
[RequireComponent(typeof(XRBaseInteractable))]
public class UIGrabUpdater : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI statusText;
    [SerializeField, Tooltip("Nombre que se muestra en la UI")]
    private string displayName = "Objeto";

    private XRBaseInteractable interactable;
    private int grabCount;

    private void Awake()
    {
        interactable = GetComponent<XRBaseInteractable>();
        ShowReleased();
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

    private void OnSelectEntered(SelectEnterEventArgs args)
    {
        grabCount++;
        string hand = args.interactorObject.handedness switch
        {
            InteractorHandedness.Left  => "izquierda",
            InteractorHandedness.Right => "derecha",
            _                          => "desconocida"
        };
        SetText($"{displayName}: <color=#4CAF50>agarrado</color> (mano {hand})\nVeces agarrado: {grabCount}");
    }

    private void OnSelectExited(SelectExitEventArgs args) => ShowReleased();

    private void ShowReleased() =>
        SetText($"{displayName}: <color=#FF9800>suelto</color>\nVeces agarrado: {grabCount}");

    private void SetText(string text)
    {
        if (statusText != null) statusText.text = text;
    }
}
