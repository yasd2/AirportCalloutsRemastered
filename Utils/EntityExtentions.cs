using Rage;
using System.Collections.Generic;
using System.Linq;

namespace AirportCalloutsRemastered.Utils;

internal static class EntityExtentions
{
    public static bool DeleteIfExists(this Entity entity)
    {
        if (entity)
        {
            entity.Delete();
            return true;
        }
        return false;
    }


    public static bool DismissIfExists(this Entity entity)
    {
        if (entity)
        {
            entity.Dismiss();
            return true;
        }
        return false;
    }


    public static bool DeleteIfExists(this Blip blip)
    {
        if (blip)
        {
            blip.Delete();
            return true;
        }
        return false;
    }


    public static void DeleteAll<T>(this List<T> list) where T : Entity
    {
        if (list != null && list.Any())
        {
            foreach (var e in list)
            {
                if (e.Exists())
                {
                    e.Delete();
                }
            }
            list.Clear();
        }
    }


    public static void DeleteAll(this List<Blip> list)
    {
        if (list != null && list.Any())
        {
            foreach (var e in list)
            {
                if (e.Exists())
                {
                    e.Delete();
                }
            }

            list.Clear();
        }
    }

    public static void DismissAll<T>(this List<T> list) where T : Entity
    {
        if (list != null && list.Any())
        {
            foreach (var e in list)
            {
                if (e.Exists())
                {
                    e.Dismiss();
                }
            }

            list.Clear();
        }
    }
}
