using Godot;

namespace App1.App1Code.Extensions;

public static class StringExtensions
{
    static string GodotPath(params string[] parts)
        => string.Join("/", parts).Replace('\\', '/');

    public static string ImagePath(this string path)
        => GodotPath(MainFile.ResPath, "images", path);

    public static string CardImagePath(this string path)
    {
        path = GodotPath(MainFile.ResPath, "images", "card_portraits", path);
        if (ResourceLoader.Exists(path)) return path;
        MainFile.Logger.Info("Could not find card image path: " + path);
        return GodotPath(MainFile.ResPath, "images", "card_portraits", "card.png");
    }

    public static string BigCardImagePath(this string path)
    {
        path = GodotPath(MainFile.ResPath, "images", "card_portraits", "big", path);
        if (ResourceLoader.Exists(path)) return path;
        MainFile.Logger.Info("Could not find big card image path: " + path);
        return GodotPath(MainFile.ResPath, "images", "card_portraits", "big", "card.png");
    }

    public static string PowerImagePath(this string path)
    {
        path = GodotPath(MainFile.ResPath, "images", "powers", path);
        if (ResourceLoader.Exists(path)) return path;
        MainFile.Logger.Info("Could not find power image path: " + path);
        return GodotPath(MainFile.ResPath, "images", "powers", "power.png");
    }

    public static string BigPowerImagePath(this string path)
    {
        path = GodotPath(MainFile.ResPath, "images", "powers", "big", path);
        if (ResourceLoader.Exists(path)) return path;
        MainFile.Logger.Info("Could not find big power image path: " + path);
        return GodotPath(MainFile.ResPath, "images", "powers", "big", "power.png");
    }

    public static string RelicImagePath(this string path)
    {
        path = GodotPath(MainFile.ResPath, "images", "relics", path);
        if (ResourceLoader.Exists(path)) return path;
        MainFile.Logger.Info("Could not find relic image path: " + path);
        var fallback = GodotPath(MainFile.ResPath, "images", "relics", "relic.png");
        return ResourceLoader.Exists(fallback) ? fallback : path;
    }

    public static string BigRelicImagePath(this string path)
    {
        path = GodotPath(MainFile.ResPath, "images", "relics", "big", path);
        if (ResourceLoader.Exists(path)) return path;
        MainFile.Logger.Info("Could not find big relic image path: " + path);
        var fallback = GodotPath(MainFile.ResPath, "images", "relics", "big", "relic.png");
        return ResourceLoader.Exists(fallback) ? fallback : path;
    }

    public static string CharacterUiPath(this string path)
        => GodotPath(MainFile.ResPath, "images", "charui", path);
}