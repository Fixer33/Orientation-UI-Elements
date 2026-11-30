using UnityEditor;
using UnityEngine;

#pragma warning disable CS0618 // The package is deprecated

namespace OrientationElements.Editor
{
    [System.Obsolete("Deprecated: use view variants (ViewEntry / ViewVariant with a LayoutCondition) from com.fixer33.ui-core 2.0.0 instead of prefabs with orientation snapshots. See this package's README.")]
    public static class Utilities
    {
        public static T LoadAssetAtPath<T>(string path) where T : Object
        {
#if PACKAGES_DEV
            path = "Assets/" + path;
#endif
            return AssetDatabase.LoadAssetAtPath<T>(path);
        }
    }
}