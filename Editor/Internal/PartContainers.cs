// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System.Collections.Generic;
using Briko.Editor.Model;

namespace Briko.Editor.Internal {
    ///////////////////////////////////////////////////////////////////////////////////////////////////
    // public Classes

    /// <summary>
    /// Says in which container of the scene each list of a platform goes (briko_spec.md §4.1).
    /// Pure static methods — no Unity dependencies, fully testable with dotnet test.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    public static class PartContainers {
        ///////////////////////////////////////////////////////////////////////////////////////////////
        // Const [nouns]

        /// <summary>How the name of each container starts. The floor comes after it.</summary>
        public const string GROUNDS = "grounds_", WALLS = "walls_", POSTS = "posts_";

        /// <summary>The one container of all blocks.</summary>
        public const string BLOCKS = "blocks_plain";

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // public static Methods [verb]

        /// <summary>
        /// Gives the containers of a platform with their items, in the order in which they are made.
        /// The container of the grounds is always there. The others are there only when they have an item.
        /// </summary>
        /// <author>h.adachi (STUDIO MeowToon)</author>
        public static List<(string name, List<Item> items)> Of(Platform platform) {
            List<(string name, List<Item> items)> containers = new() { (GROUNDS + platform.floor, platform.grounds) };
            add(containers: containers, name: BLOCKS, items: platform.blocks);
            add(containers: containers, name: WALLS + platform.floor, items: platform.walls);
            add(containers: containers, name: POSTS + platform.floor, items: platform.posts);
            return containers;
        }

        /// <summary>
        /// Gives the list of a platform for a container whose name holds the floor, and the floor.
        /// Gives null when the name is that of no such container.
        /// </summary>
        /// <author>h.adachi (STUDIO MeowToon)</author>
        public static (string prefix, string floor)? Read(string name) {
            foreach (string prefix in new[] { GROUNDS, WALLS, POSTS }) {
                if (name.StartsWith(prefix)) {
                    return (prefix, name.Substring(prefix.Length));
                }
            }
            return null;
        }

        /// <summary>
        /// Gives the list of a platform that a container with this prefix is made from.
        /// </summary>
        /// <author>h.adachi (STUDIO MeowToon)</author>
        public static List<Item> ListOf(Platform platform, string prefix) {
            return prefix switch {
                WALLS => platform.walls,
                POSTS => platform.posts,
                _ => platform.grounds,
            };
        }

        ///////////////////////////////////////////////////////////////////////////////////////////////
        // private static Methods [verb]

        /// <summary>
        /// Adds a container when it has an item.
        /// </summary>
        /// <author>h.adachi (STUDIO MeowToon)</author>
        static void add(List<(string name, List<Item> items)> containers, string name, List<Item> items) {
            if (items.Count > 0) {
                containers.Add((name, items));
            }
        }
    }
}
