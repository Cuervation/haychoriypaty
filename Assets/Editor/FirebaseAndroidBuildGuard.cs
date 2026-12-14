using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using System.Xml;
using UnityEditor.Android;
using HayChoriYPaty.Cloud;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.SceneManagement;
using HayChoriYPaty;

public sealed class FirebaseAndroidBuildGuard : IPreprocessBuildWithReport, IProcessSceneWithReport, IPostGenerateGradleAndroidProject
{
    private const string AndroidNamespace = "http://schemas.android.com/apk/res/android";
    private const string ToolsNamespace = "http://schemas.android.com/tools";

    public int callbackOrder => -1000;
    public void OnPreprocessBuild(BuildReport report)
    {
        if (report.summary.platform != BuildTarget.Android) return;
        if ((report.summary.options & BuildOptions.Development) == 0)
            ValidateDistributionBuild(report.summary.outputPath);
        ValidateScriptBindings();
        const string file = "Assets/Resources/player-firebase-config.json";
        if (!File.Exists("Assets/google-services.json") || !File.Exists(file))
            throw new BuildFailedException("Real Firebase Android/Google configuration missing. Configure haychoriypaty before shipping the mandatory-login player.");
        var config = JsonUtility.FromJson<PlayerFirebaseConfig>(File.ReadAllText(file));
        if (config == null || config.projectId != FirebasePlayerSession.ProjectId || string.IsNullOrEmpty(config.webClientId) ||
            PlayerSettings.GetApplicationIdentifier(NamedBuildTarget.Android) != "com.haychoriypaty.game")
            throw new BuildFailedException("Refusing build with a different Firebase project, Android ID or absent Google OAuth client.");
    }
    private static void ValidateDistributionBuild(string outputPath)
    {
        if (!HasPatchedEditorVersion(Application.unityVersion))
            throw new BuildFailedException("Android distribution requires Unity 6000.6.8f1 or later in 6.6, or a final Unity 6.7 LTS build. Recheck Unity security advisories when adopting another release line.");
        if (!EditorUserBuildSettings.buildAppBundle || EditorUserBuildSettings.exportAsGoogleAndroidProject ||
            !string.Equals(Path.GetExtension(outputPath), ".aab", StringComparison.OrdinalIgnoreCase))
            throw new BuildFailedException("Android distribution requires a signed App Bundle built in Unity (.aab), not an APK or a Gradle export.");

        string keystore = PlayerSettings.Android.keystoreName;
        string alias = PlayerSettings.Android.keyaliasName;
        if (!PlayerSettings.Android.useCustomKeystore || string.IsNullOrWhiteSpace(keystore) || string.IsNullOrWhiteSpace(alias) ||
            string.Equals(Path.GetFileName(keystore.Trim()), "debug.keystore", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(alias.Trim(), "androiddebugkey", StringComparison.OrdinalIgnoreCase))
            throw new BuildFailedException("Android distribution requires an explicit Play upload keystore and alias, not the default debug signing settings. Verify the final artifact certificate separately.");
    }

    // The October 2026 Unity advisories fixed both issues in 6000.6.8f1 and before Unity 6.7 LTS went final.
    // Fail closed for pre-releases and unaudited branches.
    private static bool HasPatchedEditorVersion(string version)
    {
        Match match = Regex.Match(version ?? "", @"\A6000\.([67])\.([0-9]+)f([0-9]+)\z");
        return match.Success && int.TryParse(match.Groups[2].Value, out int patch) &&
            int.TryParse(match.Groups[3].Value, out int final) && final >= 1 &&
            (match.Groups[1].Value == "7" || patch >= 8);
    }

    // Compilation can succeed with a relocated Bee cache while MonoScript type bindings are empty.
    // Never let that become a "successful" APK with a generic login and no playable scene.
    public static void ValidateScriptBindings()
    {
        string[] paths = {
            "Assets/Scripts/Core/StreetGame.cs", "Assets/Scripts/UI/StreetView.cs",
            "Assets/Scripts/UI/StreetKitchenRenderer.cs" };
        System.Type[] expected = { typeof(StreetGame), typeof(StreetView), typeof(StreetKitchenRenderer) };
        for (int i = 0; i < paths.Length; i++)
        {
            var script = AssetDatabase.LoadAssetAtPath<MonoScript>(paths[i]);
            if (script == null || script.GetClass() != expected[i])
                throw new BuildFailedException("Invalid scene script binding: " + paths[i] +
                    ". Rebuild the isolated project's compiler caches for its current path; preserve asset GUIDs. APK not safe to ship.");
        }
    }

    public void OnProcessScene(Scene scene, BuildReport report)
    {
        if (report == null || report.summary.platform != BuildTarget.Android || scene.path != "Assets/Scenes/Main.unity") return;
        ValidateMainSceneBindings(scene);
    }

    public static void ValidateMainSceneBindings(Scene scene)
    {
        StreetGame game = null;
        StreetView view = null;
        StreetKitchenRenderer renderer = null;
        int games = 0, views = 0, renderers = 0;
        foreach (var root in scene.GetRootGameObjects())
        foreach (var transform in root.GetComponentsInChildren<Transform>(true))
        foreach (var component in transform.GetComponents<Component>())
        {
            // GetMonoBehavioursWithMissingScriptCount can report zero for cached invalid bindings.
            if (component == null)
                throw new BuildFailedException("Main scene contains an unresolved component on " + transform.name + ". APK not safe to ship.");
            if (component is StreetGame foundGame) { game = foundGame; games++; }
            if (component is StreetView foundView) { view = foundView; views++; }
            if (component is StreetKitchenRenderer foundRenderer) { renderer = foundRenderer; renderers++; }
        }
        if (games != 1 || views != 1 || renderers != 1 || !game.isActiveAndEnabled || !view.isActiveAndEnabled || !renderer.isActiveAndEnabled)
            throw new BuildFailedException("Main requires exactly one active StreetGame, StreetView and StreetKitchenRenderer. APK not safe to ship.");
    }

    public void OnPostGenerateGradleAndroidProject(string path)
    {
        string file = Path.Combine(path, "src", "main", "AndroidManifest.xml");
        var manifest = LoadManifest(file, out XmlElement application);
        // Firebase Auth brings an Analytics Android dependency transitively; this game does not opt in.
        foreach (var pair in new[] {
            new[] { "firebase_analytics_collection_deactivated", "true" },
            new[] { "google_analytics_adid_collection_enabled", "false" } })
        {
            var metadata = FindNamedElement(application, "meta-data", pair[0]);
            SetAttribute(metadata, "android", "value", AndroidNamespace, pair[1]);
        }
        manifest.Save(file);

        // The callback path is unityLibrary; launcher owns the highest-priority app manifest.
        string launcher = Path.Combine(Path.GetDirectoryName(Path.GetFullPath(path).TrimEnd(Path.DirectorySeparatorChar)), "launcher", "src", "main");
        ApplyLauncherPrivacyPolicy(launcher);
    }

    private static XmlDocument LoadManifest(string path, out XmlElement application)
    {
        if (!File.Exists(path)) throw new BuildFailedException("Expected Android manifest missing from the generated Gradle project.");
        var manifest = new XmlDocument();
        using (var reader = XmlReader.Create(path, new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit }))
            manifest.Load(reader);
        application = manifest.SelectSingleNode("/manifest/application") as XmlElement;
        if (application == null) throw new BuildFailedException("Android manifest has no application element.");
        return manifest;
    }

    private static void ApplyLauncherPrivacyPolicy(string launcher)
    {
        string path = Path.Combine(launcher, "AndroidManifest.xml");
        var manifest = LoadManifest(path, out XmlElement application);
        XmlElement root = manifest.DocumentElement;
        root.SetAttribute("xmlns:android", AndroidNamespace);
        root.SetAttribute("xmlns:tools", ToolsNamespace);

        SetAttribute(application, "android", "allowBackup", AndroidNamespace, "false");
        SetAttribute(application, "android", "fullBackupContent", AndroidNamespace, "@xml/hcyp_backup_rules");
        SetAttribute(application, "android", "dataExtractionRules", AndroidNamespace, "@xml/hcyp_data_extraction_rules");
        SetAttribute(application, "android", "usesCleartextTraffic", AndroidNamespace, "false");
        // Preserve any other directives and make the policy take precedence over library defaults.
        var replacements = new List<string>();
        foreach (string token in application.GetAttribute("replace", ToolsNamespace).Split(','))
            if (!string.IsNullOrWhiteSpace(token)) replacements.Add(token.Trim());
        foreach (string name in new[] { "android:allowBackup", "android:fullBackupContent",
            "android:dataExtractionRules", "android:usesCleartextTraffic" })
            if (!replacements.Contains(name)) replacements.Add(name);
        SetAttribute(application, "tools", "replace", ToolsNamespace, string.Join(",", replacements));

        // Ads are requested child-safe for everyone (no advertising ID): strip both permission declaration variants.
        foreach (string permission in new[] { "com.google.android.gms.permission.AD_ID", "android.permission.ACCESS_ADSERVICES_AD_ID",
            "android.permission.ACCESS_ADSERVICES_ATTRIBUTION", "android.permission.ACCESS_ADSERVICES_TOPICS" })
        foreach (string tag in new[] { "uses-permission", "uses-permission-sdk-23" })
            SetAttribute(FindNamedElement(root, tag, permission), "tools", "node", ToolsNamespace, "remove");

        string resources = Path.Combine(launcher, "res", "xml");
        Directory.CreateDirectory(resources);
        WriteBackupRules(resources);
        manifest.Save(path);
    }

    private static XmlElement FindNamedElement(XmlElement parent, string tag, string name)
    {
        foreach (XmlNode child in parent.ChildNodes)
            if (child is XmlElement element && element.Name == tag && element.GetAttribute("name", AndroidNamespace) == name)
                return element;
        XmlElement created = parent.OwnerDocument.CreateElement(tag);
        SetAttribute(created, "android", "name", AndroidNamespace, name);
        parent.AppendChild(created);
        return created;
    }

    private static void SetAttribute(XmlElement element, string prefix, string name, string ns, string value)
    {
        XmlAttribute attribute = element.GetAttributeNode(name, ns);
        if (attribute == null)
        {
            attribute = element.OwnerDocument.CreateAttribute(prefix, name, ns);
            element.SetAttributeNode(attribute);
        }
        attribute.Value = value;
    }

    private static void WriteBackupRules(string resources)
    {
        // Do not restore credential caches or pending operations through the OS; synced progress is restored by Firebase.
        var fullBackup = new XmlDocument();
        var fullBackupRoot = fullBackup.CreateElement("full-backup-content");
        fullBackup.AppendChild(fullBackupRoot);
        AddBackupExclusions(fullBackupRoot);
        fullBackup.Save(Path.Combine(resources, "hcyp_backup_rules.xml"));

        var extraction = new XmlDocument();
        var extractionRoot = extraction.CreateElement("data-extraction-rules");
        extraction.AppendChild(extractionRoot);
        foreach (string mode in new[] { "cloud-backup", "device-transfer", "cross-platform-transfer" })
        {
            var rules = extraction.CreateElement(mode);
            if (mode == "cross-platform-transfer") rules.SetAttribute("platform", "ios");
            extractionRoot.AppendChild(rules);
            AddBackupExclusions(rules);
        }
        extraction.Save(Path.Combine(resources, "hcyp_data_extraction_rules.xml"));
    }

    private static void AddBackupExclusions(XmlElement root)
    {
        foreach (string domain in new[] { "root", "file", "database", "sharedpref", "external",
            "device_root", "device_file", "device_database", "device_sharedpref" })
        {
            XmlElement exclude = root.OwnerDocument.CreateElement("exclude");
            exclude.SetAttribute("domain", domain);
            exclude.SetAttribute("path", ".");
            root.AppendChild(exclude);
        }
    }
}
