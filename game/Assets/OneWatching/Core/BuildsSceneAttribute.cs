using System;
namespace OneWatching
{
    /// <summary>Editor hook: a public static method without parameters that puts objects into the open scene while Editor/SceneBuilder writes it ("Boot" or "Mall").
    /// Not needed for things that build themselves at run time. Hooks run by Order.</summary>
    [AttributeUsage(AttributeTargets.Method, AllowMultiple = true)]
    public sealed class BuildsSceneAttribute : Attribute { public string Scene { get; } public int Order { get; } public BuildsSceneAttribute(string scene, int order = 0) { Scene = scene; Order = order; } }
}
