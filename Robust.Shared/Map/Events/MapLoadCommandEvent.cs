using System.Numerics;
using Robust.Shared.EntitySerialization;
using Robust.Shared.GameObjects;
using Robust.Shared.Map.Components;
using Robust.Shared.Maths;
using Robust.Shared.Utility;

namespace Robust.Shared.Map.Events;

/// <summary>
/// Raised by the <c>loadmap</c> console command after a map file has been loaded successfully.
/// Content can subscribe to this to load associated maps (for example, z-levels) and link them together.
/// </summary>
public sealed class MapLoadCommandEvent(
    Entity<MapComponent> map,
    ResPath path,
    Vector2 offset,
    Angle rotation,
    DeserializationOptions deserializationOptions) : EntityEventArgs
{
    public Entity<MapComponent> Map { get; } = map;
    public ResPath Path { get; } = path;
    public Vector2 Offset { get; } = offset;
    public Angle Rotation { get; } = rotation;
    public DeserializationOptions DeserializationOptions { get; } = deserializationOptions;
}
