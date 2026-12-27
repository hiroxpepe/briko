// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Briko.Editor.Internal;
using Briko.Editor.Model;

namespace Briko.Editor {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// Imports a Briko JSON layout into a new Unity scene (briko_spec.md §7.2).
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public static class Importer {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public static Methods [verb]

        /// <summary>
        /// Creates a new empty scene, builds the Level/System/Platform/Entity hierarchy,
        /// instantiates prefabs from <paramref name="layout"/>, and saves to <paramref name="scene_path"/>.
        /// </summary>
        /// <author>h.adachi (STUDIO MeowToon)</author>
        public static void ImportToNewScene(Root layout, string scene_path) {
            BrikoLog.Write(message: $"[Briko] ImportToNewScene start: layout_id={layout.layout_id} scene_path={scene_path}");
            BrikoLog.Write(message: $"[Briko] platforms count={layout.platforms.Count}");

            var new_scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene);
            BrikoLog.Write(message: $"[Briko] NewScene created.");

            GameObject level_root = new("Level");
            GameObject system_go = new("System");
            GameObject platform_go = new("Platform");
            GameObject entity_go = new("Entity");

            system_go.transform.SetParent(level_root.transform);
            platform_go.transform.SetParent(level_root.transform);
            entity_go.transform.SetParent(level_root.transform);
            BrikoLog.Write(message: $"[Briko] Hierarchy built: Level > System / Platform / Entity");

            Build(layout: layout, platform_parent: platform_go.transform, entity_parent: entity_go.transform);

            string directory = Path.GetDirectoryName(scene_path) ?? "";
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory)) {
                Directory.CreateDirectory(directory);
                BrikoLog.Write(message: $"[Briko] Directory created: {directory}");
            }
            EditorSceneManager.SaveScene(new_scene, scene_path);
            BrikoLog.Write(message: $"[Briko] Scene saved: {scene_path}");
            AssetDatabase.Refresh();
            BrikoLog.Write(message: $"[Briko] ImportToNewScene complete.");
        }

        /// <summary>
        /// Puts all parts of <paramref name="layout"/> under <paramref name="platform_parent"/> and all zones under
        /// <paramref name="entity_parent"/>, in the scene that is open. Nothing is saved.
        /// </summary>
        /// <returns>The names of the prefabs that were not found.</returns>
        /// <author>h.adachi (STUDIO MeowToon)</author>
        public static List<string> Build(Root layout, Transform platform_parent, Transform entity_parent) {
            List<string> lost = new();
            // Dump all prefab names once for diagnostics
            string[] all_guids = AssetDatabase.FindAssets("t:Prefab");
            BrikoLog.Write(message: $"[Briko] Total prefabs in project: {all_guids.Length}");
            foreach (string asset_guid in all_guids) {
                BrikoLog.Write(message: $"[Briko] available prefab: {Path.GetFileNameWithoutExtension(AssetDatabase.GUIDToAssetPath(asset_guid))}");
            }

            foreach (Platform platform in layout.platforms) {
                BrikoLog.Write(message: $"[Briko] Processing platform: floor={platform.floor} grounds={platform.grounds.Count} blocks={platform.blocks.Count} walls={platform.walls.Count} posts={platform.posts.Count} zones={platform.zones.Count}");

                foreach ((string name, List<Item> items) in PartContainers.Of(platform: platform)) {
                    GameObject container = getOrCreateChild(parent: platform_parent, child_name: name);
                    BrikoLog.Write(message: $"[Briko] Container created: {name}");

                    foreach (Item item in items) {
                        if (!placeItem(item: item, parent: container.transform, all_guids: all_guids) && !lost.Contains(item.prefab)) {
                            lost.Add(item.prefab);
                        }
                    }
                }

                foreach (Zone zone in platform.zones) {
                    placeZone(zone: zone, parent: entity_parent);
                }
            }
            return lost;
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        /// <summary>
        /// Instantiates a prefab for <paramref name="item"/> under <paramref name="parent"/>.
        /// Logs a warning and skips if the prefab is not found.
        /// </summary>
        /// <returns>False when it was skipped.</returns>
        /// <author>h.adachi (STUDIO MeowToon)</author>
        static bool placeItem(Item item, Transform parent, string[] all_guids) {
            string prefab_name = item.prefab;
            BrikoLog.Write(message: $"[Briko] placeItem: searching prefab_name={prefab_name}");

            string? asset_path = null;
            foreach (string guid in all_guids) {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                string file_name = Path.GetFileNameWithoutExtension(path);
                if (file_name == prefab_name) {
                    asset_path = path;
                    BrikoLog.Write(message: $"[Briko] placeItem: found at path={asset_path}");
                    break;
                }
            }

            if (asset_path == null) {
                BrikoLog.Write(message: $"[Briko] placeItem: NOT FOUND prefab_name={prefab_name} (skipped)");
                return false;
            }

            GameObject? prefab = AssetDatabase.LoadAssetAtPath<GameObject>(asset_path);
            if (prefab == null) {
                BrikoLog.Write(message: $"[Briko] placeItem: load failed asset_path={asset_path} (skipped)");
                return false;
            }

            GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
            float[] snapped = GridSnapper.Snap(raw: item.position, grid_unit: 0.25f);
            instance.transform.position = new Vector3(snapped[0], snapped[1], snapped[2]);
            instance.transform.rotation = Quaternion.Euler(0f, item.rotation_y, 0f);
            BrikoLog.Write(message: $"[Briko] placeItem: placed {prefab_name} at ({snapped[0]}, {snapped[1]}, {snapped[2]}) rotation_y={item.rotation_y}");
            return true;
        }

        /// <summary>
        /// Creates an empty zone GameObject under <paramref name="parent"/>.
        /// </summary>
        /// <author>h.adachi (STUDIO MeowToon)</author>
        static void placeZone(Zone zone, Transform parent) {
            BrikoLog.Write(message: $"[Briko] placeZone: zone_id={zone.zone_id}");
            GameObject zone_go = new(zone.zone_id);
            zone_go.transform.SetParent(parent);
            float[] snapped = GridSnapper.Snap(raw: zone.position, grid_unit: 0.25f);
            zone_go.transform.position = new Vector3(snapped[0], snapped[1], snapped[2]);
            BrikoLog.Write(message: $"[Briko] placeZone: placed {zone.zone_id} at ({snapped[0]}, {snapped[1]}, {snapped[2]})");
        }

        /// <summary>
        /// Gets or creates a child GameObject with the given name under <paramref name="parent"/>.
        /// </summary>
        /// <author>h.adachi (STUDIO MeowToon)</author>
        static GameObject getOrCreateChild(Transform parent, string child_name) {
            Transform? existing = parent.Find(child_name);
            if (existing != null) {
                BrikoLog.Write(message: $"[Briko] getOrCreateChild: reused existing {child_name}");
                return existing.gameObject;
            }
            GameObject child = new(child_name);
            child.transform.SetParent(parent);
            BrikoLog.Write(message: $"[Briko] getOrCreateChild: created {child_name}");
            return child;
        }
    }
}
