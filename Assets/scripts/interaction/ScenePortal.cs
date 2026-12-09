using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Collider))]
public class ScenePortal : MonoBehaviour
{
    [Header("References")]
    [Tooltip("Player yang akan memasuki area. Drag dari Hierarchy.")]
    [SerializeField] private Transform player;

    [Tooltip("Objek UI yang SUDAH berisi teks 'E to Interact'. " +
             "Script ini hanya menampilkan/menyembunyikannya, tidak membuat teksnya.")]
    [SerializeField] private GameObject interactPrompt;

    [Tooltip("Nama scene yang akan dimuat (harus terdaftar di Build Settings).")]
    [SerializeField] private string targetScene;

    [Header("Settings")]
    [SerializeField] private KeyCode interactKey = KeyCode.E;

    private Collider area;
    private bool playerInside;
    private bool transitioning;

    private void Awake()
    {
        area = GetComponent<Collider>();

        if (!area.isTrigger)
        {
            Debug.LogWarning(
                $"{name}: Collider bukan trigger. Otomatis di-set Is Trigger = true.",
                this
            );
            area.isTrigger = true;
        }

        ShowPrompt(false);
    }

    private void OnValidate()
    {
        Collider col = GetComponent<Collider>();
        if (col != null && !col.isTrigger)
            col.isTrigger = true;
    }

    private void Update()
    {
        if (!playerInside || transitioning)
            return;

        if (!Input.GetKeyDown(interactKey))
            return;

        if (string.IsNullOrWhiteSpace(targetScene))
        {
            Debug.LogWarning($"{name}: Target Scene belum diisi.", this);
            return;
        }

        transitioning = true;
        ShowPrompt(false);
        SceneManager.LoadScene(targetScene);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!IsPlayer(other))
            return;

        playerInside = true;
        ShowPrompt(true);
    }

    private void OnTriggerExit(Collider other)
    {
        if (!IsPlayer(other))
            return;

        playerInside = false;
        ShowPrompt(false);
    }

    private void OnDisable()
    {
        playerInside = false;
        ShowPrompt(false);
    }

    private bool IsPlayer(Collider other)
    {
        if (player != null)
            return other.transform == player || other.transform.root == player;

        // Fallback kalau referensi Player lupa di-assign.
        return other.GetComponent<Player>() != null;
    }

    private void ShowPrompt(bool visible)
    {
        if (interactPrompt != null)
            interactPrompt.SetActive(visible);
    }
}
