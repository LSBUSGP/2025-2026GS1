using UnityEngine;

// <summary for the brief>//
/// Attach this script to any GameObject you want to appear on the radar.
/// The object will automatically register/unregister with the RadarSystem.
/// </summary>
public class RadarContact : MonoBehaviour
{
    [Header("Radar Blip Settings")]
    [Tooltip("Color of this contact's blip on the radar.")]
    public Color blipColor = Color.red;

    [Tooltip("Size of this contact's blip on the radar (in pixels).")]
    [Range(4f, 20f)]
    public float blipSize = 8f;

    [Tooltip("Optional label shown next to the blip on the radar.")]
    public string contactLabel = "";

    [Tooltip("If true, this contact will pulse/flash on the radar.")]
    public bool pulsing = false;

    [Tooltip("Maximum distance at which this contact appears on radar. 0 = use radar's default range.")]
    public float customRange = 0f;

    // Internal state
    [HideInInspector] public bool isVisible = true;

    private void OnEnable()
    {
        RadarSystem.RegisterContact(this);
    }

    private void OnDisable()
    {
        RadarSystem.UnregisterContact(this);
    }
}
