using System;
using NUnit.Framework;

namespace MiradorWorks.Settings.Tests.EditMode
{
    public sealed class SettingsServiceByIdTests
    {
        const string Id = "controls.invert-y";

        TestAssets assets;
        SettingsService service;
        FakeToggleSetting toggle;

        [SetUp]
        public void SetUp()
        {
            assets = new TestAssets();
            toggle = assets.Setting<FakeToggleSetting>(Id, applyMode: ApplyMode.Deferred);
        }

        [TearDown]
        public void TearDown()
        {
            service?.Dispose();
            service = null;
            assets.DestroyAll();
        }

        void Initialize()
        {
            service = new SettingsService(assets.Profile(toggle), new InMemorySettingsStorage());
            service.Initialize();
        }

        [Test]
        public void Get_ReturnsTheCurrentValueAndGetApplied_TheAppliedOne()
        {
            Initialize();
            service.Set(toggle, true);   // deferred: pending, not applied yet

            Assert.That(service.Get<bool>(Id), Is.True);
            Assert.That(service.GetApplied<bool>(Id), Is.False);
        }

        [Test]
        public void Get_UnknownId_ThrowsWithTheId()
        {
            Initialize();

            var error = Assert.Throws<ArgumentException>(() => service.Get<bool>("missing.id"));
            Assert.That(error.Message, Does.Contain("missing.id"));
        }

        [Test]
        public void Get_WrongType_ThrowsWithBothTypes()
        {
            Initialize();

            var error = Assert.Throws<ArgumentException>(() => service.Get<float>(Id));
            Assert.That(error.Message, Does.Contain(nameof(Boolean)).And.Contain(nameof(Single)));
        }

        [Test]
        public void Get_NullId_Throws()
        {
            Initialize();

            Assert.Throws<ArgumentNullException>(() => service.Get<bool>((string)null));
        }

        [Test]
        public void TryGet_KnownIdAndType_ReturnsTheValue()
        {
            Initialize();
            service.Set(toggle, true);

            Assert.That(service.TryGet(Id, out bool value), Is.True);
            Assert.That(value, Is.True);
        }

        [TestCase("missing.id")]
        [TestCase(null)]
        public void TryGet_UnknownOrNullId_ReturnsFalse(string id)
        {
            Initialize();

            Assert.That(service.TryGet(id, out bool value), Is.False);
            Assert.That(value, Is.False);   // default(bool)
        }

        [Test]
        public void TryGet_WrongType_ReturnsFalse()
        {
            Initialize();

            Assert.That(service.TryGet(Id, out float _), Is.False);
        }

        [Test]
        public void BeforeInitialize_Throws()
        {
            service = new SettingsService(assets.Profile(toggle), new InMemorySettingsStorage());

            Assert.Throws<InvalidOperationException>(() => service.Get<bool>(Id));
            Assert.Throws<InvalidOperationException>(() => service.TryGet(Id, out bool _));
        }
    }
}