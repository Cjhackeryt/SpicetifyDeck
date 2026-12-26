namespace SpicetifyDeck.Bridge;

public sealed record FlatpakSpotifyFlagsResult(bool Succeeded, bool Changed, string? Message);

public static class FlatpakSpotifyFlags
{
	public const string AppId = "com.spotify.Client";
	public const string FileName = "spotify-flags.conf";

	public static readonly string[] ChromiumFlags =
	[
		"--disable-renderer-backgrounding",
		"--disable-backgrounding-occluded-windows",
		"--disable-background-timer-throttling",
	];

	public static FlatpakSpotifyFlagsResult Ensure()
	{
		if (!OperatingSystem.IsLinux())
		{
			return new FlatpakSpotifyFlagsResult(true, false, null);
		}

		var home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
		if (string.IsNullOrWhiteSpace(home))
		{
			return new FlatpakSpotifyFlagsResult(true, false, null);
		}

		return EnsureAt(Path.Combine(home, ".var", "app", AppId, "config"));
	}

	internal static FlatpakSpotifyFlagsResult EnsureAt(string configDirectory)
	{
		if (string.IsNullOrWhiteSpace(configDirectory) || !Directory.Exists(configDirectory))
		{
			return new FlatpakSpotifyFlagsResult(true, false, null);
		}

		var path = Path.Combine(configDirectory, FileName);
		var lines = File.Exists(path)
			? File.ReadAllLines(path).ToList()
			: [];
		var existing = new HashSet<string>(
			lines.Select(line => line.Trim()),
			StringComparer.Ordinal);
		var changed = false;

		foreach (var flag in ChromiumFlags)
		{
			if (existing.Add(flag))
			{
				lines.Add(flag);
				changed = true;
			}
		}

		if (!changed)
		{
			return new FlatpakSpotifyFlagsResult(true, false, path);
		}

		try
		{
			Directory.CreateDirectory(configDirectory);
			File.WriteAllLines(path, lines);
			return new FlatpakSpotifyFlagsResult(true, true, path);
		}
		catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
		{
			return new FlatpakSpotifyFlagsResult(false, false, exception.Message);
		}
	}
}
