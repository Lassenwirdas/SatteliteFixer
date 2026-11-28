using System.IO;
using System.Xml;
using UnityEditor.Android;
using UnityEngine;

namespace SatelliteFixer.EditorTools
{
    /// <summary>
    /// Adds the Android permissions the Quest app needs on top of what Unity and the XR packages generate.
    /// A build hook instead of a custom main manifest, so it does not fight with the manifest the
    /// Meta/OpenXR packages write.
    /// </summary>
    class AndroidManifestPermissions : IPostGenerateGradleAndroidProject
    {
        const string k_AndroidNamespace = "http://schemas.android.com/apk/res/android";

        static readonly string[] k_Permissions =
        {
            // LanDiscovery holds a Wi-Fi multicast lock so the Quest receives the host's UDP broadcasts.
            "android.permission.CHANGE_WIFI_MULTICAST_STATE",
        };

        public int callbackOrder => 0;

        public void OnPostGenerateGradleAndroidProject(string path)
        {
            var manifestPath = Path.Combine(path, "src", "main", "AndroidManifest.xml");
            if (!File.Exists(manifestPath))
            {
                Debug.LogWarning($"AndroidManifestPermissions: no manifest at {manifestPath}");
                return;
            }

            var document = new XmlDocument();
            document.Load(manifestPath);
            var manifest = document.DocumentElement;
            if (manifest == null)
                return;

            var changed = false;
            foreach (var permission in k_Permissions)
            {
                if (HasPermission(manifest, permission))
                    continue;

                var element = document.CreateElement("uses-permission");
                element.SetAttribute("name", k_AndroidNamespace, permission);
                manifest.PrependChild(element);
                changed = true;
            }

            if (changed)
                document.Save(manifestPath);
        }

        static bool HasPermission(XmlElement manifest, string permission)
        {
            foreach (XmlNode node in manifest.ChildNodes)
            {
                if (node is XmlElement element && element.Name == "uses-permission"
                    && element.GetAttribute("name", k_AndroidNamespace) == permission)
                    return true;
            }

            return false;
        }
    }
}
