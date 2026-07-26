using System.IO;
using DG.Tweening;
using NUnit.Framework;

namespace AshenEcho.Tests.EditMode
{
    public sealed class M9DotweenEditModeTests
    {
        [Test]
        public void DotweenRuntime_IsInstalledInsideProductionRoot()
        {
            Assert.That(DOTween.Version, Is.Not.Null.And.Not.Empty);
            TestContext.WriteLine($"DOTween runtime version: {DOTween.Version}");
            Assert.That(
                File.Exists(
                    "Assets/AshenEcho/ThirdParty/DOTween/DOTween.dll"),
                Is.True);
            Assert.That(
                File.Exists(
                    "Assets/Plugins/Demigiant/DOTween/DOTween.dll"),
                Is.False);
        }

        [Test]
        public void DotweenSourcePackage_HasRecordedVerifiedHash()
        {
            const string expected =
                "62A0ECECD274E1587EB0DEA15F3AFAB392FBDA5A0F8CAC7287FBF7F64925A1BA";
            string record = File.ReadAllText(
                "Assets/AshenEcho/ThirdParty/DOTween/ASHEN_ECHO_INSTALL.md");
            Assert.That(record, Does.Contain("DOTween_1_3_030.zip"));
            Assert.That(record, Does.Contain(expected));
        }
    }
}
