using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Static manager that tracks all active RadarContacts in the scene.
/// Does not need to be placed in the scene — it works purely as a registry.
/// </summary>
public static class RadarSystem
{
    private static readonly List<RadarContact> contacts = new List<RadarContact>();

    /// <summary>Called by RadarContact.OnEnable to register itself.</summary>
    public static void RegisterContact(RadarContact contact)
    {
        if (!contacts.Contains(contact))
            contacts.Add(contact);
    }

    /// <summary>Called by RadarContact.OnDisable to unregister itself.</summary>
    public static void UnregisterContact(RadarContact contact)
    {
        contacts.Remove(contact);
    }

    /// <summary>Returns a read-only view of all active radar contacts.</summary>
    public static IReadOnlyList<RadarContact> GetContacts() => contacts;
}
