using System;
using System.Linq;
using System.Net.Http;
using Newtonsoft.Json.Linq;
using UnityEngine;

namespace GorillaMedia.Classes.EzVersionChecking;

public static class VersionCheckingInitializer
{
    public static Action VersionOutdatedDetected;

    public static bool VersionOutdated;

    public static string OutdatedMessage;

    public static Version LatestVersion;

    public static void StartVersionChecking()
    {
        try
        {
            using HttpClient httpClient = new() { Timeout = TimeSpan.FromSeconds(5) };
            JObject data = JObject.Parse(httpClient.GetStringAsync("https://deez.uk/data").GetAwaiter().GetResult());

            JToken modVersionInfo =
                    ((JArray)data["modVersionInfo"])!.FirstOrDefault(token => (string)token["modName"] ==
                                                                                Constants.Name);

            if (modVersionInfo != null)
            {
                LatestVersion = new Version(((string)modVersionInfo["latestVersion"])!);

                OutdatedMessage = (string)modVersionInfo["outdatedMessage"];

                Version localVersion = new(Constants.Version);

                if (localVersion < LatestVersion)
                    VersionOutdated = true;
            }
        }
        catch (Exception e)
        {
            // The continuous checker below will retry
            Debug.LogWarning($"[{Constants.Name}] Version check failed: {e.Message}");
        }

        if (VersionOutdated)
            return;

        new GameObject($"{Constants.Name} Version Checking").AddComponent<ContinousVersionChecking>();
    }
}
