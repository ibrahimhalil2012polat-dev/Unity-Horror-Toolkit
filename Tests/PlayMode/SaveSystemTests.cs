using System.Collections.Generic;
using System.IO;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace HorrorToolkit.Tests
{
    public sealed class SaveSystemTests
    {
        private readonly List<GameObject> objects = new List<GameObject>();
        private string slot;

        private GameObject NewObject(string name)
        {
            var go = new GameObject(name);
            objects.Add(go);
            return go;
        }

        private static void SetField(object target, string name, object value)
        {
            var field = target.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic);
            Assert.IsNotNull(field, name);
            field.SetValue(target, value);
        }

        [SetUp]
        public void Setup() => slot = "horror_toolkit_test_" + System.Guid.NewGuid().ToString("N");

        [TearDown]
        public void Cleanup()
        {
            foreach (GameObject go in objects)
                if (go != null) Object.DestroyImmediate(go);
            objects.Clear();
            string path = Path.Combine(Application.persistentDataPath, slot + ".json");
            if (File.Exists(path)) File.Delete(path);
            if (File.Exists(path + ".tmp")) File.Delete(path + ".tmp");
        }

        [Test]
        public void SavesAndRestoresKeyInventory()
        {
            var player = NewObject("Player");
            var inventory = player.AddComponent<KeyInventory>();
            inventory.AddKey("basement");
            inventory.AddKey("office");
            var saveable = player.AddComponent<HorrorSaveable>();
            SetField(saveable, "saveId", "player-inventory");
            SetField(saveable, "keyInventory", inventory);
            var manager = NewObject("SaveManager").AddComponent<SaveSystem>();

            Assert.IsTrue(manager.Save(slot));
            inventory.SetKeys(new[] { "temporary" });
            Assert.IsTrue(manager.Load(slot));
            CollectionAssert.AreEquivalent(new[] { "basement", "office" }, inventory.GetKeys());
        }

        [Test]
        public void SavesAndRestoresDoorState()
        {
            var doorObject = NewObject("Door");
            var door = doorObject.AddComponent<DoorController>();
            var saveable = doorObject.AddComponent<HorrorSaveable>();
            SetField(saveable, "saveId", "front-door");
            SetField(saveable, "door", door);
            var manager = NewObject("SaveManager").AddComponent<SaveSystem>();

            door.Unlock();
            door.Open();
            Assert.IsTrue(manager.Save(slot));
            door.Close();
            door.TryLock();
            Assert.IsTrue(manager.Load(slot));
            Assert.IsTrue(door.IsOpen);
            Assert.IsFalse(door.IsLocked);
        }

        [Test]
        public void RejectsUnsafeSlotNamesAndDuplicateIds()
        {
            var manager = NewObject("SaveManager").AddComponent<SaveSystem>();
            Assert.IsFalse(manager.Save(""));
            Assert.IsFalse(manager.Save("../outside"));
            Assert.IsFalse(manager.Load("../outside"));

            var first = NewObject("First").AddComponent<HorrorSaveable>();
            var second = NewObject("Second").AddComponent<HorrorSaveable>();
            SetField(first, "saveId", "duplicate");
            SetField(second, "saveId", "duplicate");
            LogAssert.Expect(LogType.Error, "Horror Toolkit Save: every active or inactive HorrorSaveable needs a unique, non-empty Save ID.");
            Assert.IsFalse(manager.Save(slot));
        }
    }
}
