// Copyright (c) STUDIO MeowToon. All rights reserved.
// Licensed under the MIT License. See LICENSE in the project root for license information.

#nullable enable

using System.Collections.Generic;
using System.Linq;
using Briko.Editor.Internal;
using Briko.Editor.Model;
using Newtonsoft.Json;
using NUnit.Framework;

namespace Briko.Tests.Internal {

    /// <summary>
    /// Tests for PartContainers: which list of a platform goes in which container of the scene.
    /// </summary>
    /// <author>h.adachi (STUDIO MeowToon)</author>
    [TestFixture]
    public class PartContainersTests {
        const string JSON = "{\"floor\":\"2f\",\"grounds\":[{\"prefab\":\"g\"}],\"blocks\":[{\"prefab\":\"b\"}],\"walls\":[{\"prefab\":\"w\"},{\"prefab\":\"x\"}],\"posts\":[{\"prefab\":\"p\"}]}";

        [Test, Description("each list of the JSON has its container")]
        public void Of_AllLists_GivesFourContainers() {
            List<(string name, List<Item> items)> found = PartContainers.Of(platform: JsonConvert.DeserializeObject<Platform>(JSON)!);
            Assert.That(found.Select(x => x.name), Is.EqualTo(new[] { "grounds_2f", "blocks_plain", "walls_2f", "posts_2f" }));
            Assert.That(found.SelectMany(x => x.items).Select(x => x.prefab), Is.EqualTo(new[] { "g", "b", "w", "x", "p" }));
        }

        [Test, Description("an old layout has no walls and no posts, and gives what it gave before")]
        public void Of_OnlyGrounds_GivesOneContainer() {
            Assert.That(PartContainers.Of(platform: new Platform { floor = "1f" }).Select(x => x.name), Is.EqualTo(new[] { "grounds_1f" }));
        }

        [TestCase("grounds_1f", "grounds_", "1f"), TestCase("walls_2f", "walls_", "2f"), TestCase("posts_b1f", "posts_", "b1f")]
        public void Read_Container_GivesPrefixAndFloor(string name, string prefix, string floor) {
            Assert.That(PartContainers.Read(name: name), Is.EqualTo((prefix, floor)));
        }

        [TestCase("blocks_plain"), TestCase("System")]
        public void Read_OtherName_GivesNull(string name) {
            Assert.That(PartContainers.Read(name: name), Is.Null);
        }

        [Test, Description("what is put in by the container comes out by the container")]
        public void ListOf_EachPrefix_GivesTheListThatOfReads() {
            Platform platform = new() { floor = "1f" };
            foreach (string prefix in new[] { PartContainers.GROUNDS, PartContainers.WALLS, PartContainers.POSTS }) {
                PartContainers.ListOf(platform: platform, prefix: prefix).Add(new Item { prefab = prefix });
            }
            Assert.That(PartContainers.Of(platform: platform).All(x => x.name == x.items.Single().prefab + "1f"), Is.True);
        }
    }
}
