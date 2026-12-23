#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEditor.Callbacks;
using UnityEngine;

namespace BidinfluenceSDK.LevelPlay.Editor.iOS
{
    /// <summary>
    /// Merges IronSource / LevelPlay SKAdNetwork identifiers into Info.plist without duplicates.
    /// PrivacyInfo.xcprivacy is owned by peer <c>com.bidinfluence.sdk</c> (<c>BidinfluenceIosPrivacyPostProcess</c>).
    /// Does not strip Objective-C adapter symbols.
    /// </summary>
    public static class BidinfluenceLevelPlayIosSkAdNetworkPostProcess
    {
        // IronSource / Unity LevelPlay common SKAdNetwork IDs (merge-safe; skip if already present).
        static readonly string[] LevelPlaySkAdNetworkIds =
        {
            "su67r6k2v3.skadnetwork", // ironSource
            "4fzdc2evr5.skadnetwork",
            "v9wttpbfk9.skadnetwork",
            "n38lu8286q.skadnetwork",
            "v4nxqhlyqp.skadnetwork",
            "ludvb6z3bs.skadnetwork"
        };

        [PostProcessBuild(55)]
        public static void OnPostProcessBuild(BuildTarget buildTarget, string path)
        {
            if (buildTarget != BuildTarget.iOS)
                return;

            try
            {
                MergeSkAdNetworkItems(path);
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[Bidinfluence LevelPlay] iOS SKAdNetwork post-process: " + ex.Message);
            }
        }

        static void MergeSkAdNetworkItems(string buildPath)
        {
            var plistPath = Path.Combine(buildPath, "Info.plist");
            if (!File.Exists(plistPath))
                return;

            var plistType = Type.GetType("UnityEditor.iOS.Xcode.PlistDocument, UnityEditor.iOS.Extensions.Xcode");
            var elementDictType = Type.GetType("UnityEditor.iOS.Xcode.PlistElementDict, UnityEditor.iOS.Extensions.Xcode");
            var elementArrayType = Type.GetType("UnityEditor.iOS.Xcode.PlistElementArray, UnityEditor.iOS.Extensions.Xcode");
            if (plistType == null || elementDictType == null || elementArrayType == null)
                return;

            var plist = plistType.GetConstructor(Type.EmptyTypes).Invoke(null);
            plistType.GetMethod("ReadFromFile").Invoke(plist, new object[] { plistPath });
            var root = plistType.GetProperty("root").GetValue(plist);

            var valuesProp = elementDictType.GetProperty("values");
            var values = (IDictionary<string, object>)valuesProp.GetValue(root);

            object skArray;
            if (values.ContainsKey("SKAdNetworkItems"))
            {
                skArray = values["SKAdNetworkItems"];
            }
            else
            {
                skArray = elementArrayType.GetConstructor(Type.EmptyTypes).Invoke(null);
                values["SKAdNetworkItems"] = skArray;
            }

            var existing = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var arrayValuesProp = elementArrayType.GetProperty("values");
            var arrayList = (System.Collections.IList)arrayValuesProp.GetValue(skArray);
            foreach (var item in arrayList)
            {
                if (item == null || item.GetType() != elementDictType)
                    continue;
                var itemValues = (IDictionary<string, object>)valuesProp.GetValue(item);
                if (itemValues != null && itemValues.TryGetValue("SKAdNetworkIdentifier", out var idEl))
                {
                    var idStr = idEl?.GetType().GetProperty("value")?.GetValue(idEl)?.ToString();
                    if (!string.IsNullOrEmpty(idStr))
                        existing.Add(idStr);
                }
            }

            int added = 0;
            foreach (var id in LevelPlaySkAdNetworkIds)
            {
                if (existing.Contains(id))
                    continue;

                var dict = elementDictType.GetConstructor(Type.EmptyTypes).Invoke(null);
                var setString = elementDictType.GetMethod("SetString", new[] { typeof(string), typeof(string) });
                if (setString != null)
                {
                    setString.Invoke(dict, new object[] { "SKAdNetworkIdentifier", id });
                }
                else
                {
                    var itemValues = (IDictionary<string, object>)valuesProp.GetValue(dict);
                    var strType = Type.GetType("UnityEditor.iOS.Xcode.PlistElementString, UnityEditor.iOS.Extensions.Xcode");
                    var str = strType.GetConstructor(new[] { typeof(string) }).Invoke(new object[] { id });
                    itemValues["SKAdNetworkIdentifier"] = str;
                }

                arrayList.Add(dict);
                existing.Add(id);
                added++;
            }

            plistType.GetMethod("WriteToFile").Invoke(plist, new object[] { plistPath });
            Debug.Log($"[Bidinfluence LevelPlay] SKAdNetworkItems merge complete (+{added} new, {existing.Count} total unique).");
        }
    }
}
#endif
