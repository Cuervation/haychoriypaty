#if UNITY_IOS
using System.IO;
using HayChoriYPaty.Cloud;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.iOS.Xcode;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>iOS counterpart of FirebaseAndroidBuildGuard: refuses an iOS player without the real Firebase iOS
/// app/OAuth client and registers the Google Sign-In redirect scheme and privacy flags in Info.plist.</summary>
public sealed class FirebaseIOSBuildGuard : IPreprocessBuildWithReport, IProcessSceneWithReport, IPostprocessBuildWithReport
{
    private const string ConfigFile = "Assets/Resources/player-firebase-config.json";
    private const string BundleId = "com.haychoriypaty.game";
    private const string ClientSuffix = ".apps.googleusercontent.com";

    public int callbackOrder => -1000;

    public void OnPreprocessBuild(BuildReport report)
    {
        if (report.summary.platform != BuildTarget.iOS) return;
        FirebaseAndroidBuildGuard.ValidateScriptBindings();
        var config = LoadConfig();
        if (PlayerSettings.GetApplicationIdentifier(NamedBuildTarget.iOS) != BundleId)
            throw new BuildFailedException("Refusing iOS build with a Bundle ID other than " + BundleId + ".");
        if (!File.Exists("Assets/GoogleService-Info.plist"))
            throw new BuildFailedException("Assets/GoogleService-Info.plist from the Firebase iOS app is missing.");
        ReversedClientId(config.iosClientId);
    }

    public void OnProcessScene(Scene scene, BuildReport report)
    {
        if (report == null || report.summary.platform != BuildTarget.iOS || scene.path != "Assets/Scenes/Main.unity") return;
        FirebaseAndroidBuildGuard.ValidateMainSceneBindings(scene);
    }

    public void OnPostprocessBuild(BuildReport report)
    {
        if (report.summary.platform != BuildTarget.iOS) return;
        string plistPath = Path.Combine(report.summary.outputPath, "Info.plist");
        var plist = new PlistDocument();
        plist.ReadFromFile(plistPath);
        PlistElementDict root = plist.root;

        // GoogleSignIn refuses to start unless the reversed iOS client ID is a registered URL scheme.
        string scheme = ReversedClientId(LoadConfig().iosClientId);
        PlistElementArray types = root["CFBundleURLTypes"] as PlistElementArray ?? root.CreateArray("CFBundleURLTypes");
        bool present = false;
        foreach (var entry in types.values)
        {
            var schemes = entry.AsDict()?["CFBundleURLSchemes"] as PlistElementArray;
            if (schemes == null) continue;
            foreach (var value in schemes.values)
                if (value.AsString() == scheme) present = true;
        }
        if (!present)
        {
            var type = types.AddDict();
            type.SetString("CFBundleURLName", "google-sign-in");
            type.CreateArray("CFBundleURLSchemes").AddString(scheme);
        }

        // Same opt-out as Android: the game does not use Analytics nor the advertising identifier.
        root.SetBoolean("FIREBASE_ANALYTICS_COLLECTION_DEACTIVATED", true);
        root.SetBoolean("GOOGLE_ANALYTICS_IDFA_COLLECTION_ENABLED", false);
        // Only standard HTTPS/TLS from the OS and SDKs: exempt from export-compliance documentation.
        root.SetBoolean("ITSAppUsesNonExemptEncryption", false);
        plist.WriteToFile(plistPath);
    }

    private static PlayerFirebaseConfig LoadConfig()
    {
        if (!File.Exists(ConfigFile)) throw new BuildFailedException("Firebase configuration missing: " + ConfigFile);
        var config = JsonUtility.FromJson<PlayerFirebaseConfig>(File.ReadAllText(ConfigFile));
        if (config == null || config.projectId != FirebasePlayerSession.ProjectId ||
            string.IsNullOrEmpty(config.iosAppId) || !config.iosAppId.Contains(":ios:") || string.IsNullOrEmpty(config.iosApiKey))
            throw new BuildFailedException("Real Firebase iOS app (iosAppId/iosApiKey) for haychoriypaty is not configured.");
        return config;
    }

    private static string ReversedClientId(string clientId)
    {
        if (string.IsNullOrEmpty(clientId) || !clientId.EndsWith(ClientSuffix) || clientId.Length <= ClientSuffix.Length)
            throw new BuildFailedException("iOS OAuth client ID (iosClientId) for Google Sign-In is missing or malformed.");
        return "com.googleusercontent.apps." + clientId.Substring(0, clientId.Length - ClientSuffix.Length);
    }
}
#endif
