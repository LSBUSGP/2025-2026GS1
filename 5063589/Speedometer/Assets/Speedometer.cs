using UnityEngine;
using TMPro; // Required for TextMeshPro

public class Speedometer : MonoBehaviour
{
    public Rigidbody carRigidbody; // Assign your car's Rigidbody in Inspector
    public TMP_Text speedText;     // Assign your SpeedText (TMP UI element) in Inspector

    void Update()
    {
        // Get velocity magnitude (speed in meters per second)
        float speedInMps = carRigidbody.linearVelocity.magnitude;

        // Convert to miles per hour (mph)
        float speedInMph = speedInMps * 2.23694f;

        // Display the speed rounded to whole number
        speedText.text = Mathf.RoundToInt(speedInMph).ToString() + " mph";
    }
}
