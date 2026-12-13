using UnityEngine;

public static class PlayerData
{
    /// <summary>Oyuncunun girdiği isim.</summary>
    public static string playername;

    /// <summary>Ekranda gösterilecek isim; isim girilmediyse dile uygun "Oyuncu" yazısı.</summary>
    public static string DisplayName =>
        string.IsNullOrWhiteSpace(playername) ? Loc.Get("common.player") : playername.Trim();
}
