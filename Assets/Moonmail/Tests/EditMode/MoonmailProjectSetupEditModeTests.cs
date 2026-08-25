using System.IO;
using System.Linq;
using Moonmail.Editor;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Moonmail.Tests
{
    public sealed class MoonmailProjectSetupEditModeTests
    {
        [Test]
        public void RequiredFolderListContainsMoonmailRuntimeEditorAndTests()
        {
            CollectionAssert.Contains(MoonmailProjectSetup.FolderPaths.ToArray(), "Assets/Moonmail/Runtime/Core");
            CollectionAssert.Contains(MoonmailProjectSetup.FolderPaths.ToArray(), "Assets/Moonmail/Editor");
            CollectionAssert.Contains(MoonmailProjectSetup.FolderPaths.ToArray(), "Assets/Moonmail/Tests/EditMode");
        }

        [Test]
        public void RequiredPackageListContainsOnlyUnityPackages()
        {
            foreach (var package in MoonmailProjectSetup.RequiredPackages)
            {
                StringAssert.StartsWith("com.unity.", package.PackageName);
            }
        }

        [Test]
        public void SettingsTypesCanBeCreated()
        {
            Assert.IsNotNull(ScriptableObject.CreateInstance<MoonmailGameSettings>());
            Assert.IsNotNull(ScriptableObject.CreateInstance<MoonmailVisualSettings>());
            Assert.IsNotNull(ScriptableObject.CreateInstance<MoonmailAudioSettings>());
            Assert.IsNotNull(ScriptableObject.CreateInstance<MoonmailInputSettings>());
        }

        [Test]
        public void SetupCompletePrototypeIsIdempotentAndValidates()
        {
            MoonmailProjectSetup.SetupCompletePrototypeWithoutPackageInstall();
            MoonmailProjectSetup.SetupCompletePrototypeWithoutPackageInstall();

            var report = MoonmailProjectValidator.ValidateProject(true);
            Assert.IsFalse(report.HasErrors, string.Join("\n", report.Errors));
            Assert.IsTrue(File.Exists(MoonmailProjectPaths.PrototypeScene));
            Assert.IsTrue(File.Exists(MoonmailProjectPaths.MoonmailInputActions));
            Assert.IsTrue(File.Exists(MoonmailProjectPaths.PlayerPrefab));
            Assert.IsNotNull(AssetDatabase.LoadAssetAtPath<MoonmailGameSettings>(MoonmailProjectPaths.GameSettings));
        }

        [Test]
        public void MoonmailInputActionsContainRequiredGameplayActions()
        {
            MoonmailProjectSetup.SetupCompletePrototypeWithoutPackageInstall();
            var inputActions = AssetDatabase.LoadAssetAtPath<UnityEngine.InputSystem.InputActionAsset>(MoonmailProjectPaths.MoonmailInputActions);

            Assert.IsNotNull(inputActions);
            Assert.IsNotNull(inputActions.FindAction("Move", false));
            Assert.IsNotNull(inputActions.FindAction("Interact", false));
            Assert.IsNotNull(inputActions.FindAction("Journal", false));
            Assert.IsNotNull(inputActions.FindAction("Pause", false));
            Assert.IsNotNull(inputActions.FindAction("Cancel", false));
            Assert.IsNotNull(inputActions.FindAction("Submit", false));
        }
    }
}
