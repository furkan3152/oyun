using UnityEngine;
namespace OneWatching
{
    /// <summary>Holds one asset of the catalog in a file of its own, so that a phone reads it when it is needed and not all of them at the start. Written for the build by Editor/PhoneContent.</summary>
    public sealed class AssetPart : ScriptableObject { public Object Asset; }
}
