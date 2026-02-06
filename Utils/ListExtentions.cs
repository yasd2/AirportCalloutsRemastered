using Rage;
using Rage.Native;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;

namespace AirportCalloutsRemastered.Utils;

internal static class ListExtentions
{
    // all use random
    public static T UseRandom<T>(this IList<T> list)
    {
        if (list == null || list.Count == 0)
            throw new ArgumentException("The list can't be null or empty.");

        return list[RandomNumberGenerator1.Next(list.Count)];
    }

    public static T UseRandom<T>(this T enumValue) where T : Enum
    {
        var values = Enum.GetValues(typeof(T)).Cast<T>().ToArray();
        return values[RandomNumberGenerator1.Next(values.Length)];
    }

    public static string UseRandom(this Model[] list)
        => list[RandomNumberGenerator1.Next(list.Length)].Name;

    public static Vector4 UseRandom(this List<Vector4> list)
        => list[RandomNumberGenerator1.Next(list.Count)];

    public static Model UseRandom(this List<Model> list)
        => list[RandomNumberGenerator1.Next(list.Count)];

    public static string UseRandom(this List<string> list)
        => list[RandomNumberGenerator1.Next(list.Count)];

    public static Color UseRandom(this List<Color> list)
        => list[RandomNumberGenerator1.Next(list.Count)];



    public static Vector3 ToVector3(this Vector4 v)
        => new Vector3(v.X, v.Y, v.Z);

    public static Vector2 ToVector2(this Vector3 v)
        => new Vector2(v.X, v.Y);

    public static float ToFloat(this int value)
        => NativeFunction.Natives.TO_FLOAT<float>(value);

    public static Vector3 HeightToGround(this Vector3 position)
    {
        var groundValue = World.GetGroundZ(position, false, false);
        if (groundValue.HasValue)
        {
            return new Vector3(position.X, position.Y, groundValue.Value);
        }

        Game.LogTrivial("SetPosToGround failed, probably too far away.");
        return position;
    }
}
