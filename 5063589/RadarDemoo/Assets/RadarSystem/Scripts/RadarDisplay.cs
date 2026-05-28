using System.Collections.Generic;
using UnityEngine;

// <summary for the brief>//
/// Attach this script to any GameObject in your scene.
/// Assign the player's Transform. The radar draws itself
/// in the bottom-right corner automatically — no Canvas needed.
/// </summary>
public class RadarDisplay : MonoBehaviour
{
    [Header("References")]
    public Transform playerTransform;

    [Header("Radar Settings")]
    public float radarRange = 50f;

    [Header("Position & Size")]
    public float radarRadius = 100f;
    public float margin = 20f;

    void OnGUI()
    {
        if (playerTransform == null) return;

        Vector2 centre = new Vector2(
            Screen.width  - margin - radarRadius,
            Screen.height - margin - radarRadius
        );

        DrawCircle(centre, radarRadius, new Color(0f, 0f, 0f, 0.6f));
        DrawRing(centre, radarRadius, new Color(0f, 1f, 0f, 0.8f), 2f);
        DrawRing(centre, radarRadius * 0.5f, new Color(0f, 0.6f, 0f, 0.4f), 1f);

        // Forward tick at top
        DrawLine(centre + Vector2.up * radarRadius,
                 centre + Vector2.up * (radarRadius - 14f),
                 new Color(0f, 1f, 0.5f, 1f), 3f);

        // Contacts
        foreach (RadarContact contact in RadarSystem.GetContacts())
        {
            if (contact == null) continue;

            Vector3 delta = contact.transform.position - playerTransform.position;
            float range = contact.customRange > 0f ? contact.customRange : radarRange;
            if (new Vector2(delta.x, delta.z).magnitude > range) continue;

            Vector3 fwd = playerTransform.forward; fwd.y = 0f;
            if (fwd == Vector3.zero) fwd = Vector3.forward;
            fwd.Normalize();
            Vector3 right = new Vector3(fwd.z, 0f, -fwd.x);

            Vector2 blipPos = new Vector2(
                Vector3.Dot(delta, right),
                Vector3.Dot(delta, fwd)
            ) * (radarRadius / range);

            if (blipPos.magnitude > radarRadius - 4f)
                blipPos = blipPos.normalized * (radarRadius - 4f);

            Color col = contact.blipColor;
            if (contact.pulsing)
                col.a *= (Mathf.Sin(Time.time * 4f) + 1f) * 0.5f;

            float size = contact.blipSize > 0f ? contact.blipSize : 8f;
            DrawBlip(centre + blipPos, size, col);

            if (!string.IsNullOrEmpty(contact.contactLabel))
            {
                GUI.color = col;
                GUI.Label(new Rect(
                    centre.x + blipPos.x + size,
                    Screen.height - (centre.y + blipPos.y) - 10f,
                    80f, 18f), contact.contactLabel);
                GUI.color = Color.white;
            }
        }
    }

    // ── Drawing helpers ───────────────────────────────────────────────────────

    static Texture2D _circleTex;
    static Texture2D CircleTex
    {
        get
        {
            if (_circleTex != null) return _circleTex;
            const int s = 32;
            _circleTex = new Texture2D(s, s, TextureFormat.RGBA32, false);
            Vector2 c = Vector2.one * (s * 0.5f);
            for (int y = 0; y < s; y++)
                for (int x = 0; x < s; x++)
                    _circleTex.SetPixel(x, y,
                        Vector2.Distance(new Vector2(x, y), c) <= s * 0.5f
                            ? Color.white : Color.clear);
            _circleTex.Apply();
            return _circleTex;
        }
    }

    void DrawBlip(Vector2 pos, float size, Color color)
    {
        GUI.color = color;
        GUI.DrawTexture(
            new Rect(pos.x - size * 0.5f, Screen.height - pos.y - size * 0.5f, size, size),
            CircleTex);
        GUI.color = Color.white;
    }

    void DrawCircle(Vector2 centre, float radius, Color color)
    {
        for (float dy = -radius; dy <= radius; dy += 1.5f)
        {
            float hw = Mathf.Sqrt(Mathf.Max(0, radius * radius - dy * dy));
            DrawLine(new Vector2(centre.x - hw, centre.y + dy),
                     new Vector2(centre.x + hw, centre.y + dy), color, 1.5f);
        }
    }

    void DrawRing(Vector2 centre, float radius, Color color, float thickness)
    {
        const int seg = 64;
        Vector2 prev = centre + new Vector2(0, radius);
        for (int i = 1; i <= seg; i++)
        {
            float a = (i / (float)seg) * Mathf.PI * 2f;
            Vector2 next = centre + new Vector2(Mathf.Sin(a), Mathf.Cos(a)) * radius;
            DrawLine(prev, next, color, thickness);
            prev = next;
        }
    }

    void DrawLine(Vector2 from, Vector2 to, Color color, float thickness)
    {
        Vector2 gFrom = new Vector2(from.x, Screen.height - from.y);
        Vector2 gTo   = new Vector2(to.x,   Screen.height - to.y);
        Vector2 d = gTo - gFrom;
        float angle = Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg;

        Matrix4x4 old = GUI.matrix;
        GUIUtility.RotateAroundPivot(angle, gFrom);
        GUI.color = color;
        GUI.DrawTexture(new Rect(gFrom.x, gFrom.y - thickness * 0.5f, d.magnitude, thickness),
                        Texture2D.whiteTexture);
        GUI.color = Color.white;
        GUI.matrix = old;
    }
}
