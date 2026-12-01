using System.Collections.Generic;
using System.Linq;
using MiradorWorks.Settings.Editor;
using NUnit.Framework;
using UnityEditor;

namespace MiradorWorks.Settings.Tests.EditMode
{
    public sealed class GameSettingsTests
    {
        TestAssets assets;
        SettingsService service;

        [SetUp]
        public void SetUp() => assets = new TestAssets();

        [TearDown]
        public void TearDown()
        {
            service?.Dispose();
            service = null;
            assets.DestroyAll();
        }

        void Initialize(ISettingsStorage storage, params SettingDefinition[] settings)
        {
            service = new SettingsService(assets.Profile(settings), storage);
            service.Initialize();
        }

        void Initialize(params SettingDefinition[] settings) => Initialize(new InMemorySettingsStorage(), settings);

        GameChoiceSetting Choice(params string[] keys)
        {
            var choice = assets.Setting<GameChoiceSetting>("gameplay.difficulty");
            SetKeys(choice, keys);
            return choice;
        }

        // Edits the serialized list the way the inspector does: size first, then each element's field.
        void SetKeys(GameChoiceSetting choice, params string[] keys)
        {
            assets.Configure(choice, so =>
            {
                SerializedProperty list = so.FindProperty("options");
                list.arraySize = keys.Length;
                for (int i = 0; i < keys.Length; i++)
                    list.GetArrayElementAtIndex(i).FindPropertyRelative("key").stringValue = keys[i];
            });
        }

        static IEnumerable<string> Keys(GameChoiceSetting choice) =>
            choice.GetOptions(new SettingsContext()).Select(option => option.Key);

        List<string> Warnings(params SettingDefinition[] settings)
        {
            var warnings = new List<string>();
            new GameChoiceKeysCheck().Collect(assets.Profile(settings), warnings);
            return warnings;
        }

        // ---------- GameToggleSetting ----------

        [Test]
        public void Toggle_IsSavedAndLoaded()
        {
            var storage = new InMemorySettingsStorage();
            var toggle = assets.Setting<GameToggleSetting>("controls.invert-y");
            Initialize(storage, toggle);

            service.Set(toggle, true);
            service.Dispose();
            Initialize(storage, toggle);   // a second "launch" with the same saved data

            Assert.That(service.Get(toggle), Is.True);
        }

        // ---------- GameRangeSetting ----------

        [Test]
        public void Range_NewAsset_HasAUsableRange()
        {
            var range = assets.Setting<GameRangeSetting>("controls.mouse.sensitivity");

            Assert.That(range.Min, Is.EqualTo(0f));
            Assert.That(range.Max, Is.EqualTo(1f));
            Assert.That(range.GetDefault(new SettingsContext()), Is.EqualTo(1f));
        }

        [Test]
        public void Range_SetOutOfRange_IsClamped()
        {
            var range = assets.Setting<GameRangeSetting>("controls.mouse.sensitivity");
            Initialize(range);

            service.Set(range, 0.5f);
            service.Set(range, 5f);

            Assert.That(service.Get(range), Is.EqualTo(1f));
        }

        // ---------- GameChoiceSetting ----------

        [Test]
        public void Choice_GetOptions_ReturnsKeysInOrder()
        {
            GameChoiceSetting choice = Choice("easy", "normal", "hard");

            Assert.That(Keys(choice), Is.EqualTo(new[] { "easy", "normal", "hard" }));
        }

        [Test]
        public void Choice_SavesTheKey()
        {
            var storage = new InMemorySettingsStorage();
            GameChoiceSetting choice = Choice("easy", "normal", "hard");
            Initialize(storage, choice);

            service.Set(choice, "hard");

            Assert.That(storage.TryLoad(out SettingsData data), Is.True);
            Assert.That(data.TryGetValue("gameplay.difficulty", out string saved), Is.True);
            Assert.That(saved, Is.EqualTo("hard"));
        }

        [Test]
        public void Choice_UnknownKey_FallsBackToDefault()
        {
            GameChoiceSetting choice = Choice("easy", "normal", "hard");
            assets.Configure(choice, so => so.FindProperty("defaultKey").stringValue = "normal");
            Initialize(choice);
            service.Set(choice, "hard");

            service.Set(choice, "impossible");

            Assert.That(service.Get(choice), Is.EqualTo("normal"));
        }

        [Test]
        public void Choice_WithoutOptions_IsNotSupported()
        {
            GameChoiceSetting choice = Choice();
            Initialize(choice);

            Assert.That(service.IsSupported(choice), Is.False);
        }

        [Test]
        public void Choice_GetOptions_ReturnsTheSameListWhileUnchanged()
        {
            GameChoiceSetting choice = Choice("easy", "hard");
            var context = new SettingsContext();

            Assert.That(choice.GetOptions(context), Is.SameAs(choice.GetOptions(context)));
        }

        [Test]
        public void Choice_OnValidate_RebuildsTheOptions()
        {
            GameChoiceSetting choice = Choice("easy", "hard");
            Assert.That(Keys(choice), Is.EqualTo(new[] { "easy", "hard" }));   // fills the cache

            SetKeys(choice, "low", "mid", "high");
            choice.OnValidate();

            Assert.That(Keys(choice), Is.EqualTo(new[] { "low", "mid", "high" }));
        }

        // ---------- GameChoiceKeysCheck ----------

        [Test]
        public void Check_ValidKeys_ReportsNothing()
        {
            Assert.That(Warnings(Choice("easy", "normal", "hard")), Is.Empty);
        }

        [Test]
        public void Check_NoOptions_ReportsOnce()
        {
            List<string> warnings = Warnings(Choice());

            Assert.That(warnings, Has.Count.EqualTo(1));
            Assert.That(warnings[0], Does.Contain("no options"));
        }

        [Test]
        public void Check_EmptyKey_ReportsExactlyOneWarning()
        {
            List<string> warnings = Warnings(Choice("easy", ""));

            Assert.That(warnings, Has.Count.EqualTo(1));
            Assert.That(warnings[0], Does.Contain("empty key"));
        }

        [Test]
        public void Check_KeyThreeTimes_ReportsOnce()
        {
            List<string> warnings = Warnings(Choice("hard", "hard", "hard"));

            Assert.That(warnings, Has.Count.EqualTo(1));
            Assert.That(warnings[0], Does.Contain("'hard' more than once"));
        }

        [Test]
        public void Check_InvalidFormat_Reports()
        {
            List<string> warnings = Warnings(Choice("easy", "hard mode"));

            Assert.That(warnings, Has.Count.EqualTo(1));
            Assert.That(warnings[0], Does.Contain("invalid format"));
        }

        [Test]
        public void Check_IgnoresOtherSettings()
        {
            var toggle = assets.Setting<GameToggleSetting>("controls.invert-y");

            Assert.That(Warnings(toggle), Is.Empty);
        }
    }
}