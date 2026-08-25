using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TMPro;
using Unity.Cinemachine;
using Unity.Cinemachine.TargetTracking;
using Moonmail;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.PackageManager;
using UnityEditor.PackageManager.Requests;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace Moonmail.Editor
{
    public sealed class MoonmailProjectSetupWindow : EditorWindow
    {
        [MenuItem("Tools/Moonmail/Project Setup")]
        public static void Open()
        {
            var window = GetWindow<MoonmailProjectSetupWindow>("Moonmail Project Setup");
            window.minSize = new Vector2(420f, 420f);
            window.Show();
        }

        private void OnGUI()
        {
            EditorGUILayout.LabelField("Moonmail Project Setup", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox("Safe, repeatable setup for the Moonmail prototype foundation.", MessageType.Info);

            if (GUILayout.Button("Validate Project", GUILayout.Height(28f)))
            {
                MoonmailProjectValidator.ValidateProject(true).LogToConsole();
            }

            if (GUILayout.Button("Install or Verify Packages", GUILayout.Height(28f)))
            {
                MoonmailProjectSetup.InstallOrVerifyPackages();
            }

            if (GUILayout.Button("Create Project Settings", GUILayout.Height(28f)))
            {
                MoonmailProjectSetup.CreateProjectSettings();
            }

            if (GUILayout.Button("Create Prototype Assets", GUILayout.Height(28f)))
            {
                MoonmailProjectSetup.CreatePrototypeAssets();
            }

            if (GUILayout.Button("Create Prototype Scene", GUILayout.Height(28f)))
            {
                MoonmailProjectSetup.CreatePrototypeScene();
            }

            if (GUILayout.Button("Add Scenes to Build Settings", GUILayout.Height(28f)))
            {
                MoonmailProjectSetup.AddScenesToBuildSettings();
            }

            if (GUILayout.Button("Create or Update Player and Camera", GUILayout.Height(28f)))
            {
                MoonmailProjectSetup.CreateOrUpdatePlayerAndCamera();
            }

            if (GUILayout.Button("Run Validation", GUILayout.Height(28f)))
            {
                MoonmailProjectValidator.ValidateProject(true).LogToConsole();
            }

            EditorGUILayout.Space(8f);

            if (GUILayout.Button("Setup Complete Prototype", GUILayout.Height(34f)))
            {
                MoonmailProjectSetup.SetupCompletePrototypeFromWindow();
            }
        }
    }

    public static class MoonmailProjectPaths
    {
        public const string Root = "Assets/Moonmail";
        public const string PrototypeScene = "Assets/Moonmail/Scenes/MoonmailPrototype.unity";
        public const string InputActions = "Assets/InputSystem_Actions.inputactions";
        public const string GameSettings = "Assets/Moonmail/Content/MoonmailGameSettings.asset";
        public const string VisualSettings = "Assets/Moonmail/Content/MoonmailVisualSettings.asset";
        public const string AudioSettings = "Assets/Moonmail/Content/MoonmailAudioSettings.asset";
        public const string InputSettings = "Assets/Moonmail/Content/MoonmailInputSettings.asset";
        public const string VolumeProfile = "Assets/Moonmail/Settings/MoonmailPrototypeVolumeProfile.asset";
        public const string MoonmailInputActions = "Assets/Moonmail/Settings/MoonmailInputActions.inputactions";
        public const string PlayerPrefab = "Assets/Moonmail/Prefabs/Characters/PLACEHOLDER_Player.prefab";

        public const string GameSystemsRootName = "PLACEHOLDER_GameSystems_Root";
        public const string EnvironmentRootName = "PLACEHOLDER_Environment_Root";
        public const string DayRootName = "PLACEHOLDER_DayEnvironment_Root";
        public const string NightRootName = "PLACEHOLDER_NightEnvironment_Root";
        public const string GhostRootName = "PLACEHOLDER_Ghost_Root";
        public const string SpawnRootName = "PLACEHOLDER_SpawnPoints_Root";
        public const string PlayerSpawnName = "PLACEHOLDER_PlayerSpawn";
        public const string PlayerName = "PLACEHOLDER_Player";
        public const string MainCameraName = "PLACEHOLDER_Main Camera";
        public const string CinemachineCameraName = "PLACEHOLDER_Cinemachine_IsometricCamera";
        public const string InteractionPromptName = "PLACEHOLDER_InteractionPrompt_UI";
    }

    public readonly struct MoonmailRequiredPackage
    {
        public MoonmailRequiredPackage(string label, string packageName, string typeName = null)
        {
            Label = label;
            PackageName = packageName;
            TypeName = typeName;
        }

        public string Label { get; }
        public string PackageName { get; }
        public string TypeName { get; }
    }

    public static class MoonmailProjectSetup
    {
        public static readonly MoonmailRequiredPackage[] RequiredPackages =
        {
            new("Input System", "com.unity.inputsystem", "UnityEngine.InputSystem.InputActionAsset, Unity.InputSystem"),
            new("Cinemachine", "com.unity.cinemachine"),
            new("TextMeshPro", "com.unity.ugui", "TMPro.TextMeshProUGUI, Unity.TextMeshPro"),
            new("AI Navigation", "com.unity.ai.navigation"),
            new("Test Framework", "com.unity.test-framework"),
            new("Localization", "com.unity.localization"),
            new("Timeline", "com.unity.timeline")
        };

        private static readonly string[] RequiredFolders =
        {
            "Assets/Moonmail/Art/Materials",
            "Assets/Moonmail/Art/Models",
            "Assets/Moonmail/Art/Textures",
            "Assets/Moonmail/Art/VFX",
            "Assets/Moonmail/Art/Placeholder",
            "Assets/Moonmail/Audio/Music",
            "Assets/Moonmail/Audio/Ambience",
            "Assets/Moonmail/Audio/SFX",
            "Assets/Moonmail/Audio/Voice",
            "Assets/Moonmail/Content/Characters",
            "Assets/Moonmail/Content/Dialogue",
            "Assets/Moonmail/Content/Letters",
            "Assets/Moonmail/Content/Quests",
            "Assets/Moonmail/Content/Locations",
            "Assets/Moonmail/Prefabs/Characters",
            "Assets/Moonmail/Prefabs/Environment",
            "Assets/Moonmail/Prefabs/Interactables",
            "Assets/Moonmail/Prefabs/UI",
            "Assets/Moonmail/Prefabs/VFX",
            "Assets/Moonmail/Runtime/Core",
            "Assets/Moonmail/Runtime/Input",
            "Assets/Moonmail/Runtime/Player",
            "Assets/Moonmail/Runtime/Camera",
            "Assets/Moonmail/Runtime/Interaction",
            "Assets/Moonmail/Runtime/Dialogue",
            "Assets/Moonmail/Runtime/Letters",
            "Assets/Moonmail/Runtime/Quests",
            "Assets/Moonmail/Runtime/Time",
            "Assets/Moonmail/Runtime/Ghosts",
            "Assets/Moonmail/Runtime/UI",
            "Assets/Moonmail/Runtime/Save",
            "Assets/Moonmail/Runtime/Audio",
            "Assets/Moonmail/Scenes",
            "Assets/Moonmail/Settings",
            "Assets/Moonmail/Editor",
            "Assets/Moonmail/Tests/EditMode",
            "Assets/Moonmail/Tests/PlayMode"
        };

        private static readonly Queue<MoonmailRequiredPackage> PackageInstallQueue = new();
        private static ListRequest listRequest;
        private static AddRequest addRequest;
        private static Action packageInstallCompleted;

        public static IReadOnlyList<string> FolderPaths => RequiredFolders;

        public static void SetupCompletePrototypeFromWindow()
        {
            CreateFolderStructure();
            InstallOrVerifyPackages(() =>
            {
                CreateProjectSettings();
                CreatePrototypeAssets();
                CreatePrototypeScene();
                AddScenesToBuildSettings();
                MoonmailProjectValidator.ValidateProject(true).LogToConsole();
            });
        }

        public static void SetupCompletePrototypeWithoutPackageInstall()
        {
            CreateFolderStructure();
            CreateProjectSettings();
            CreatePrototypeAssets();
            CreatePrototypeScene();
            CreateOrUpdatePlayerAndCamera();
            AddScenesToBuildSettings();
        }

        public static void CreateFolderStructure()
        {
            foreach (var folder in RequiredFolders)
            {
                if (AssetDatabase.IsValidFolder(folder))
                {
                    continue;
                }

                Directory.CreateDirectory(folder);
                Debug.Log($"[Moonmail Setup] Created folder: {folder}");
            }

            AssetDatabase.Refresh();
        }

        public static void InstallOrVerifyPackages(Action onComplete = null)
        {
            if (listRequest != null || addRequest != null)
            {
                Debug.LogWarning("[Moonmail Setup] Package operation already in progress.");
                return;
            }

            packageInstallCompleted = onComplete;
            Debug.Log("[Moonmail Setup] Checking required Unity packages through Package Manager.");
            listRequest = Client.List(true);
            EditorApplication.update += ContinuePackageOperation;
        }

        public static void CreateProjectSettings()
        {
            CreateFolderStructure();
            CreateMoonmailInputActionsAsset();
            CreateAssetIfMissing<MoonmailGameSettings>(MoonmailProjectPaths.GameSettings, "MoonmailGameSettings");
            CreateAssetIfMissing<MoonmailVisualSettings>(MoonmailProjectPaths.VisualSettings, "MoonmailVisualSettings");
            CreateAssetIfMissing<MoonmailAudioSettings>(MoonmailProjectPaths.AudioSettings, "MoonmailAudioSettings");

            if (!File.Exists(MoonmailProjectPaths.InputSettings))
            {
                var settings = ScriptableObject.CreateInstance<MoonmailInputSettings>();
                AssetDatabase.CreateAsset(settings, MoonmailProjectPaths.InputSettings);
                var serialized = new SerializedObject(settings);
                serialized.FindProperty("defaultInputActions").objectReferenceValue =
                    AssetDatabase.LoadAssetAtPath<InputActionAsset>(MoonmailProjectPaths.MoonmailInputActions);
                serialized.ApplyModifiedPropertiesWithoutUndo();
                Debug.Log($"[Moonmail Setup] Created settings asset: {MoonmailProjectPaths.InputSettings}");
            }
            else
            {
                Debug.LogWarning($"[Moonmail Setup] Preserving existing settings asset: {MoonmailProjectPaths.InputSettings}");
                UpdateInputSettingsReference();
            }

            AssetDatabase.SaveAssets();
        }

        public static void CreatePrototypeAssets()
        {
            CreateFolderStructure();
            CreatePrototypeMaterials();
            CreatePrototypeVolumeProfile();
            CreatePrototypePrefabs();
            CreatePlayerPrefabIfMissing();
            AssetDatabase.SaveAssets();
        }

        public static void CreatePrototypeScene()
        {
            CreateFolderStructure();
            CreatePrototypeAssets();

            var sceneExists = File.Exists(MoonmailProjectPaths.PrototypeScene);
            if (sceneExists && !ConfirmAssetModification(MoonmailProjectPaths.PrototypeScene, "add missing placeholder scene objects"))
            {
                Debug.LogWarning("[Moonmail Setup] Prototype scene update cancelled by user.");
                return;
            }

            var scene = sceneExists
                ? EditorSceneManager.OpenScene(MoonmailProjectPaths.PrototypeScene, OpenSceneMode.Single)
                : EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            if (sceneExists)
            {
                Debug.LogWarning($"[Moonmail Setup] Existing scene preserved; only missing placeholders will be added: {MoonmailProjectPaths.PrototypeScene}");
            }

            EnsurePrototypeSceneContents();
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, MoonmailProjectPaths.PrototypeScene);
            Debug.Log($"[Moonmail Setup] Prototype scene ready: {MoonmailProjectPaths.PrototypeScene}");
        }

        public static void AddScenesToBuildSettings()
        {
            var scenes = EditorBuildSettings.scenes.ToList();
            var existing = scenes.FirstOrDefault(scene => scene.path == MoonmailProjectPaths.PrototypeScene);

            if (existing != null)
            {
                if (!existing.enabled)
                {
                    existing.enabled = true;
                    EditorBuildSettings.scenes = scenes.ToArray();
                    Debug.Log($"[Moonmail Setup] Enabled build scene: {MoonmailProjectPaths.PrototypeScene}");
                }
                else
                {
                    Debug.Log($"[Moonmail Setup] Build scene already enabled: {MoonmailProjectPaths.PrototypeScene}");
                }

                return;
            }

            scenes.Add(new EditorBuildSettingsScene(MoonmailProjectPaths.PrototypeScene, true));
            EditorBuildSettings.scenes = scenes.ToArray();
            Debug.Log($"[Moonmail Setup] Added build scene: {MoonmailProjectPaths.PrototypeScene}");
        }

        public static void CreateOrUpdatePlayerAndCamera()
        {
            CreateFolderStructure();
            CreateProjectSettings();
            CreatePrototypeAssets();

            if (!File.Exists(MoonmailProjectPaths.PrototypeScene))
            {
                CreatePrototypeScene();
            }

            if (!ConfirmAssetModification(MoonmailProjectPaths.PrototypeScene, "add or update the player, camera, input, and interaction setup"))
            {
                Debug.LogWarning("[Moonmail Setup] Player and camera setup cancelled by user.");
                return;
            }

            var scene = EditorSceneManager.OpenScene(MoonmailProjectPaths.PrototypeScene, OpenSceneMode.Single);
            var systemsRoot = GetOrCreateRoot(MoonmailProjectPaths.GameSystemsRootName);
            var environmentRoot = GetOrCreateRoot(MoonmailProjectPaths.EnvironmentRootName);
            var player = EnsurePlayerInstance();
            var prompt = EnsureInteractionPromptUI(systemsRoot);
            EnsureCinemachineRig(systemsRoot, player);
            EnsureScenePlayerReferences(player, prompt);
            EnsurePlaceholderInteractables(environmentRoot);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, MoonmailProjectPaths.PrototypeScene);
            Debug.Log("[Moonmail Setup] Player, Cinemachine camera, input, and interaction setup ready.");
        }

        private static void ContinuePackageOperation()
        {
            if (listRequest != null && listRequest.IsCompleted)
            {
                if (listRequest.Status == StatusCode.Failure)
                {
                    Debug.LogError($"[Moonmail Setup] Package list failed: {listRequest.Error.message}");
                    FinishPackageOperation();
                    return;
                }

                var installed = new HashSet<string>(listRequest.Result.Select(package => package.name));
                PackageInstallQueue.Clear();
                foreach (var requiredPackage in RequiredPackages)
                {
                    if (installed.Contains(requiredPackage.PackageName))
                    {
                        var package = listRequest.Result.First(item => item.name == requiredPackage.PackageName);
                        Debug.Log($"[Moonmail Setup] Package verified: {requiredPackage.Label} ({package.name} {package.version})");
                    }
                    else
                    {
                        PackageInstallQueue.Enqueue(requiredPackage);
                    }
                }

                listRequest = null;
                InstallNextPackageOrFinish();
            }

            if (addRequest != null && addRequest.IsCompleted)
            {
                if (addRequest.Status == StatusCode.Failure)
                {
                    Debug.LogError($"[Moonmail Setup] Package install failed: {addRequest.Error.message}");
                    FinishPackageOperation();
                    return;
                }

                Debug.Log($"[Moonmail Setup] Package installed: {addRequest.Result.name} {addRequest.Result.version}");
                addRequest = null;
                InstallNextPackageOrFinish();
            }
        }

        private static void InstallNextPackageOrFinish()
        {
            if (PackageInstallQueue.Count == 0)
            {
                FinishPackageOperation();
                return;
            }

            var nextPackage = PackageInstallQueue.Dequeue();
            Debug.Log($"[Moonmail Setup] Installing official package: {nextPackage.Label} ({nextPackage.PackageName})");
            addRequest = Client.Add(nextPackage.PackageName);
        }

        private static void FinishPackageOperation()
        {
            EditorApplication.update -= ContinuePackageOperation;
            listRequest = null;
            addRequest = null;
            var callback = packageInstallCompleted;
            packageInstallCompleted = null;
            callback?.Invoke();
        }

        private static void CreateAssetIfMissing<T>(string path, string name) where T : ScriptableObject
        {
            if (File.Exists(path))
            {
                Debug.LogWarning($"[Moonmail Setup] Preserving existing settings asset: {path}");
                return;
            }

            var asset = ScriptableObject.CreateInstance<T>();
            asset.name = name;
            AssetDatabase.CreateAsset(asset, path);
            Debug.Log($"[Moonmail Setup] Created settings asset: {path}");
        }

        private static void CreatePrototypeMaterials()
        {
            CreateMaterial("Assets/Moonmail/Art/Materials/PLACEHOLDER_TownGround.mat", new Color(0.63f, 0.72f, 0.60f), false);
            CreateMaterial("Assets/Moonmail/Art/Materials/PLACEHOLDER_BuildingPastel.mat", new Color(0.72f, 0.62f, 0.72f), false);
            CreateMaterial("Assets/Moonmail/Art/Materials/PLACEHOLDER_PostOffice.mat", new Color(0.78f, 0.56f, 0.45f), false);
            CreateMaterial("Assets/Moonmail/Art/Materials/PLACEHOLDER_RoofMuted.mat", new Color(0.36f, 0.25f, 0.39f), false);
            CreateMaterial("Assets/Moonmail/Art/Materials/PLACEHOLDER_LanternEmissive.mat", new Color(1f, 0.76f, 0.34f), true);
            CreateMaterial("Assets/Moonmail/Art/Materials/PLACEHOLDER_NightGhost.mat", new Color(0.42f, 0.75f, 0.86f, 0.55f), true);
            CreateMaterial("Assets/Moonmail/Art/Materials/PLACEHOLDER_Mailbox.mat", new Color(0.27f, 0.43f, 0.58f), false);
            CreateMaterial("Assets/Moonmail/Art/Materials/PLACEHOLDER_PlayerPostie.mat", new Color(0.58f, 0.46f, 0.72f), false);
            CreateMaterial("Assets/Moonmail/Art/Materials/PLACEHOLDER_LetterPaper.mat", new Color(0.95f, 0.88f, 0.68f), false);
            CreateMaterial("Assets/Moonmail/Art/Materials/PLACEHOLDER_Resident.mat", new Color(0.58f, 0.67f, 0.66f), false);
        }

        private static void CreateMaterial(string path, Color color, bool emissive)
        {
            if (File.Exists(path))
            {
                Debug.LogWarning($"[Moonmail Setup] Preserving existing material: {path}");
                return;
            }

            var shader = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
            var material = new Material(shader)
            {
                name = Path.GetFileNameWithoutExtension(path)
            };

            SetMaterialColor(material, color);
            if (emissive)
            {
                material.EnableKeyword("_EMISSION");
                if (material.HasProperty("_EmissionColor"))
                {
                    material.SetColor("_EmissionColor", color * 1.5f);
                }
            }

            AssetDatabase.CreateAsset(material, path);
            Debug.Log($"[Moonmail Setup] Created material: {path}");
        }

        private static void SetMaterialColor(Material material, Color color)
        {
            if (material.HasProperty("_BaseColor"))
            {
                material.SetColor("_BaseColor", color);
            }

            if (material.HasProperty("_Color"))
            {
                material.SetColor("_Color", color);
            }
        }

        private static void CreatePrototypeVolumeProfile()
        {
            if (File.Exists(MoonmailProjectPaths.VolumeProfile))
            {
                Debug.LogWarning($"[Moonmail Setup] Preserving existing volume profile: {MoonmailProjectPaths.VolumeProfile}");
                return;
            }

            var profile = ScriptableObject.CreateInstance<VolumeProfile>();
            profile.name = "MoonmailPrototypeVolumeProfile";

            var colorAdjustments = profile.Add<ColorAdjustments>(true);
            colorAdjustments.postExposure.Override(-0.15f);
            colorAdjustments.contrast.Override(-12f);
            colorAdjustments.saturation.Override(-8f);
            colorAdjustments.colorFilter.Override(new Color(0.83f, 0.95f, 1f));

            var bloom = profile.Add<Bloom>(true);
            bloom.intensity.Override(0.22f);
            bloom.threshold.Override(1.1f);

            var vignette = profile.Add<Vignette>(true);
            vignette.intensity.Override(0.18f);
            vignette.smoothness.Override(0.55f);

            AssetDatabase.CreateAsset(profile, MoonmailProjectPaths.VolumeProfile);
            Debug.Log($"[Moonmail Setup] Created volume profile: {MoonmailProjectPaths.VolumeProfile}");
        }

        private static void CreatePrototypePrefabs()
        {
            CreatePrefabIfMissing("Assets/Moonmail/Prefabs/Environment/PLACEHOLDER_Building.prefab", CreateBuildingObject);
            CreatePrefabIfMissing("Assets/Moonmail/Prefabs/Environment/PLACEHOLDER_Lamp.prefab", CreateLampObject);
            CreatePrefabIfMissing("Assets/Moonmail/Prefabs/Interactables/PLACEHOLDER_Mailbox.prefab", CreateMailboxObject);
            CreatePrefabIfMissing("Assets/Moonmail/Prefabs/VFX/PLACEHOLDER_GhostMarker.prefab", CreateGhostMarkerObject);
        }

        private static void CreateMoonmailInputActionsAsset()
        {
            if (File.Exists(MoonmailProjectPaths.MoonmailInputActions))
            {
                Debug.LogWarning($"[Moonmail Setup] Preserving existing input actions asset: {MoonmailProjectPaths.MoonmailInputActions}");
                return;
            }

            var asset = ScriptableObject.CreateInstance<InputActionAsset>();
            var gameplay = asset.AddActionMap("Gameplay");

            var move = gameplay.AddAction("Move", InputActionType.Value, expectedControlLayout: "Vector2");
            move.AddCompositeBinding("2DVector")
                .With("Up", "<Keyboard>/w")
                .With("Up", "<Keyboard>/upArrow")
                .With("Down", "<Keyboard>/s")
                .With("Down", "<Keyboard>/downArrow")
                .With("Left", "<Keyboard>/a")
                .With("Left", "<Keyboard>/leftArrow")
                .With("Right", "<Keyboard>/d")
                .With("Right", "<Keyboard>/rightArrow");
            move.AddBinding("<Gamepad>/leftStick");

            gameplay.AddAction("Interact", InputActionType.Button)
                .AddBinding("<Keyboard>/e")
                .WithGroup("Keyboard&Mouse");
            gameplay.FindAction("Interact").AddBinding("<Gamepad>/buttonSouth").WithGroup("Gamepad");

            gameplay.AddAction("Journal", InputActionType.Button)
                .AddBinding("<Keyboard>/j")
                .WithGroup("Keyboard&Mouse");
            gameplay.FindAction("Journal").AddBinding("<Gamepad>/select").WithGroup("Gamepad");

            gameplay.AddAction("Pause", InputActionType.Button)
                .AddBinding("<Keyboard>/escape")
                .WithGroup("Keyboard&Mouse");
            gameplay.FindAction("Pause").AddBinding("<Gamepad>/start").WithGroup("Gamepad");

            gameplay.AddAction("Cancel", InputActionType.Button)
                .AddBinding("<Keyboard>/escape")
                .WithGroup("Keyboard&Mouse");
            gameplay.FindAction("Cancel").AddBinding("<Gamepad>/buttonEast").WithGroup("Gamepad");

            gameplay.AddAction("Submit", InputActionType.Button)
                .AddBinding("<Keyboard>/enter")
                .WithGroup("Keyboard&Mouse");
            gameplay.FindAction("Submit").AddBinding("<Gamepad>/buttonSouth").WithGroup("Gamepad");

            asset.AddControlScheme("Keyboard&Mouse")
                .WithRequiredDevice("<Keyboard>")
                .WithRequiredDevice("<Mouse>");
            asset.AddControlScheme("Gamepad")
                .WithRequiredDevice("<Gamepad>");

            File.WriteAllText(MoonmailProjectPaths.MoonmailInputActions, asset.ToJson());
            Object.DestroyImmediate(asset);
            AssetDatabase.ImportAsset(MoonmailProjectPaths.MoonmailInputActions);
            Debug.Log($"[Moonmail Setup] Created Moonmail input actions asset: {MoonmailProjectPaths.MoonmailInputActions}");
        }

        private static void UpdateInputSettingsReference()
        {
            var settings = AssetDatabase.LoadAssetAtPath<MoonmailInputSettings>(MoonmailProjectPaths.InputSettings);
            var inputActions = AssetDatabase.LoadAssetAtPath<InputActionAsset>(MoonmailProjectPaths.MoonmailInputActions);
            if (settings == null || inputActions == null)
            {
                return;
            }

            var serialized = new SerializedObject(settings);
            var defaultInputActions = serialized.FindProperty("defaultInputActions");
            if (defaultInputActions.objectReferenceValue == inputActions)
            {
                return;
            }

            if (!ConfirmAssetModification(MoonmailProjectPaths.InputSettings, "point MoonmailInputSettings to MoonmailInputActions"))
            {
                Debug.LogWarning("[Moonmail Setup] Input settings reference update cancelled by user.");
                return;
            }

            defaultInputActions.objectReferenceValue = inputActions;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(settings);
            Debug.Log($"[Moonmail Setup] Updated input settings reference: {MoonmailProjectPaths.InputSettings}");
        }

        private static void CreatePlayerPrefabIfMissing()
        {
            if (File.Exists(MoonmailProjectPaths.PlayerPrefab))
            {
                Debug.LogWarning($"[Moonmail Setup] Preserving existing player prefab: {MoonmailProjectPaths.PlayerPrefab}");
                return;
            }

            var player = CreatePlayerObject();
            try
            {
                PrefabUtility.SaveAsPrefabAsset(player, MoonmailProjectPaths.PlayerPrefab);
                Debug.Log($"[Moonmail Setup] Created player prefab: {MoonmailProjectPaths.PlayerPrefab}");
            }
            finally
            {
                Object.DestroyImmediate(player);
            }
        }

        private static void CreatePrefabIfMissing(string path, Func<GameObject> createObject)
        {
            if (File.Exists(path))
            {
                Debug.LogWarning($"[Moonmail Setup] Preserving existing prefab: {path}");
                return;
            }

            var instance = createObject();
            try
            {
                PrefabUtility.SaveAsPrefabAsset(instance, path);
                Debug.Log($"[Moonmail Setup] Created prefab: {path}");
            }
            finally
            {
                Object.DestroyImmediate(instance);
            }
        }

        private static void EnsurePrototypeSceneContents()
        {
            var systemsRoot = GetOrCreateRoot(MoonmailProjectPaths.GameSystemsRootName);
            var environmentRoot = GetOrCreateRoot(MoonmailProjectPaths.EnvironmentRootName);
            var dayRoot = GetOrCreateRoot(MoonmailProjectPaths.DayRootName);
            var nightRoot = GetOrCreateRoot(MoonmailProjectPaths.NightRootName);
            var ghostRoot = GetOrCreateRoot(MoonmailProjectPaths.GhostRootName);
            var spawnRoot = GetOrCreateRoot(MoonmailProjectPaths.SpawnRootName);

            CreateGround(environmentRoot);
            CreateBuilding("PLACEHOLDER_Building_01", new Vector3(-7f, 0f, 5f), new Vector3(2.6f, 2.5f, 2.2f), environmentRoot, false);
            CreateBuilding("PLACEHOLDER_Building_02", new Vector3(-2.5f, 0f, 6.5f), new Vector3(2.2f, 2.9f, 2f), environmentRoot, false);
            CreateBuilding("PLACEHOLDER_Building_03", new Vector3(3f, 0f, 6.2f), new Vector3(2.7f, 2.3f, 2.3f), environmentRoot, false);
            CreateBuilding("PLACEHOLDER_Building_04", new Vector3(7.2f, 0f, 4.8f), new Vector3(2.3f, 3.1f, 2.1f), environmentRoot, false);
            CreateBuilding("PLACEHOLDER_PostOffice", new Vector3(0f, 0f, -6f), new Vector3(3.6f, 2.7f, 2.7f), environmentRoot, true);

            CreateWell(environmentRoot);
            CreateLamps(dayRoot, nightRoot);
            CreateMailboxes(environmentRoot);
            CreateSpawnPoints(spawnRoot);
            CreateGhostMarkers(ghostRoot);
            CreateCamera(systemsRoot);
            CreateDirectionalLight(dayRoot);
            CreateGlobalVolume(systemsRoot);
            CreateEventSystem(systemsRoot);
            CreateCanvas(systemsRoot);
            ConfigureSceneAtmosphere();
        }

        private static GameObject GetOrCreateRoot(string name)
        {
            var existing = FindSceneObject(name);
            if (existing != null)
            {
                return existing;
            }

            var root = new GameObject(name);
            Debug.Log($"[Moonmail Setup] Created scene root: {name}");
            return root;
        }

        private static void CreateGround(GameObject parent)
        {
            var ground = GetOrCreatePrimitive("PLACEHOLDER_TownSquare_Ground", PrimitiveType.Cube, parent.transform);
            if (ground.transform.localScale == Vector3.one)
            {
                ground.transform.position = new Vector3(0f, -0.08f, 0f);
                ground.transform.localScale = new Vector3(18f, 0.16f, 18f);
                AssignMaterial(ground, "Assets/Moonmail/Art/Materials/PLACEHOLDER_TownGround.mat");
            }
        }

        private static void CreateBuilding(string name, Vector3 position, Vector3 scale, GameObject parent, bool isPostOffice)
        {
            if (FindSceneObject(name) != null)
            {
                return;
            }

            var body = GameObject.CreatePrimitive(PrimitiveType.Cube);
            body.name = name;
            body.transform.SetParent(parent.transform);
            body.transform.position = position + Vector3.up * (scale.y * 0.5f);
            body.transform.localScale = scale;
            body.transform.rotation = Quaternion.Euler(0f, position.x * 1.5f, position.x > 0f ? -2f : 2f);
            AssignMaterial(body, isPostOffice ? "Assets/Moonmail/Art/Materials/PLACEHOLDER_PostOffice.mat" : "Assets/Moonmail/Art/Materials/PLACEHOLDER_BuildingPastel.mat");

            var roof = GameObject.CreatePrimitive(PrimitiveType.Cube);
            roof.name = $"{name}_PLACEHOLDER_Roof";
            roof.transform.SetParent(body.transform);
            roof.transform.localPosition = new Vector3(0f, 0.66f, 0f);
            roof.transform.localScale = new Vector3(1.15f, 0.25f, 1.15f);
            roof.transform.localRotation = Quaternion.Euler(0f, 0f, 7f);
            AssignMaterial(roof, "Assets/Moonmail/Art/Materials/PLACEHOLDER_RoofMuted.mat");

            Debug.Log($"[Moonmail Setup] Created placeholder building: {name}");
        }

        private static void CreateWell(GameObject parent)
        {
            var well = GetOrCreatePrimitive("PLACEHOLDER_TownWell", PrimitiveType.Cylinder, parent.transform);
            if (well.transform.localScale == Vector3.one)
            {
                well.transform.position = new Vector3(-3.4f, 0.35f, -1.2f);
                well.transform.localScale = new Vector3(0.9f, 0.35f, 0.9f);
                AssignMaterial(well, "Assets/Moonmail/Art/Materials/PLACEHOLDER_RoofMuted.mat");
            }
        }

        private static void CreateLamps(GameObject dayRoot, GameObject nightRoot)
        {
            var positions = new[]
            {
                new Vector3(-6f, 0f, -3f),
                new Vector3(-2f, 0f, 2.6f),
                new Vector3(2f, 0f, -2.4f),
                new Vector3(6f, 0f, 1.5f),
                new Vector3(0f, 0f, 5f)
            };

            for (var i = 0; i < positions.Length; i++)
            {
                var lamp = FindSceneObject($"PLACEHOLDER_StreetLamp_{i + 1:00}");
                if (lamp == null)
                {
                    lamp = CreateLampObject();
                    lamp.name = $"PLACEHOLDER_StreetLamp_{i + 1:00}";
                    lamp.transform.SetParent(nightRoot.transform);
                    lamp.transform.position = positions[i];
                    Debug.Log($"[Moonmail Setup] Created placeholder street lamp: {lamp.name}");
                }
            }

            if (FindSceneObject("PLACEHOLDER_DayLighting_Note") == null)
            {
                var note = new GameObject("PLACEHOLDER_DayLighting_Note");
                note.transform.SetParent(dayRoot.transform);
            }
        }

        private static void CreateMailboxes(GameObject parent)
        {
            var positions = new[]
            {
                new Vector3(-5.5f, 0f, 3f),
                new Vector3(0f, 0f, 4.1f),
                new Vector3(5.5f, 0f, 3f)
            };

            for (var i = 0; i < positions.Length; i++)
            {
                var mailbox = FindSceneObject($"PLACEHOLDER_DeliveryMailbox_{i + 1:00}");
                if (mailbox == null)
                {
                    mailbox = CreateMailboxObject();
                    mailbox.name = $"PLACEHOLDER_DeliveryMailbox_{i + 1:00}";
                    mailbox.transform.SetParent(parent.transform);
                    mailbox.transform.position = positions[i];
                    Debug.Log($"[Moonmail Setup] Created placeholder delivery mailbox: {mailbox.name}");
                }
            }
        }

        private static void CreateSpawnPoints(GameObject parent)
        {
            var playerSpawn = FindSceneObject(MoonmailProjectPaths.PlayerSpawnName);
            if (playerSpawn == null)
            {
                playerSpawn = new GameObject(MoonmailProjectPaths.PlayerSpawnName);
                playerSpawn.transform.SetParent(parent.transform);
                playerSpawn.transform.position = new Vector3(0f, 0.1f, -2.25f);
                playerSpawn.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
                Debug.Log($"[Moonmail Setup] Created player spawn: {MoonmailProjectPaths.PlayerSpawnName}");
            }

            for (var i = 0; i < 3; i++)
            {
                var spawn = FindSceneObject($"PLACEHOLDER_GhostSpawn_{i + 1:00}");
                if (spawn != null)
                {
                    continue;
                }

                spawn = new GameObject($"PLACEHOLDER_GhostSpawn_{i + 1:00}");
                spawn.transform.SetParent(parent.transform);
                spawn.transform.position = new Vector3(-4f + (i * 4f), 0.1f, 7.5f);
                Debug.Log($"[Moonmail Setup] Created ghost spawn: {spawn.name}");
            }
        }

        private static void CreateGhostMarkers(GameObject parent)
        {
            for (var i = 0; i < 3; i++)
            {
                var ghost = FindSceneObject($"PLACEHOLDER_GhostMarker_{i + 1:00}");
                if (ghost != null)
                {
                    continue;
                }

                ghost = CreateGhostMarkerObject();
                ghost.name = $"PLACEHOLDER_GhostMarker_{i + 1:00}";
                ghost.transform.SetParent(parent.transform);
                ghost.transform.position = new Vector3(-4f + (i * 4f), 1.2f, 7.5f);
                Debug.Log($"[Moonmail Setup] Created ghost marker: {ghost.name}");
            }
        }

        private static void CreateCamera(GameObject parent)
        {
            var cameraObject = FindSceneObject("PLACEHOLDER_Main Camera");
            if (cameraObject == null)
            {
                cameraObject = new GameObject("PLACEHOLDER_Main Camera");
                cameraObject.transform.SetParent(parent.transform);
                cameraObject.transform.position = new Vector3(0f, 9.5f, -11f);
                cameraObject.transform.rotation = Quaternion.Euler(52f, 0f, 0f);
                cameraObject.tag = "MainCamera";
                cameraObject.AddComponent<Camera>().clearFlags = CameraClearFlags.Skybox;
                cameraObject.AddComponent<AudioListener>();
                Debug.Log("[Moonmail Setup] Created placeholder main camera.");
            }
            else if (cameraObject.GetComponent<Camera>() == null)
            {
                Debug.LogWarning("[Moonmail Setup] Existing placeholder camera lacked Camera component; adding one.");
                cameraObject.AddComponent<Camera>();
            }
        }

        private static void CreateDirectionalLight(GameObject parent)
        {
            var lightObject = FindSceneObject("PLACEHOLDER_Directional Light");
            if (lightObject == null)
            {
                lightObject = new GameObject("PLACEHOLDER_Directional Light");
                lightObject.transform.SetParent(parent.transform);
                lightObject.transform.rotation = Quaternion.Euler(48f, -32f, 0f);
                var light = lightObject.AddComponent<Light>();
                light.type = LightType.Directional;
                light.color = new Color(1f, 0.88f, 0.68f);
                light.intensity = 1.05f;
                Debug.Log("[Moonmail Setup] Created placeholder directional light.");
            }
        }

        private static void CreateGlobalVolume(GameObject parent)
        {
            var volumeObject = FindSceneObject("PLACEHOLDER_Global Volume");
            if (volumeObject == null)
            {
                volumeObject = new GameObject("PLACEHOLDER_Global Volume");
                volumeObject.transform.SetParent(parent.transform);
                var volume = volumeObject.AddComponent<Volume>();
                volume.isGlobal = true;
                volume.priority = 0f;
                volume.profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(MoonmailProjectPaths.VolumeProfile);
                Debug.Log("[Moonmail Setup] Created placeholder global volume.");
            }
            else if (volumeObject.GetComponent<Volume>() == null)
            {
                Debug.LogWarning("[Moonmail Setup] Existing placeholder volume lacked Volume component; adding one.");
                volumeObject.AddComponent<Volume>().profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(MoonmailProjectPaths.VolumeProfile);
            }
        }

        private static void CreateEventSystem(GameObject parent)
        {
            var eventSystem = FindSceneObject("PLACEHOLDER_EventSystem");
            if (eventSystem == null)
            {
                eventSystem = new GameObject("PLACEHOLDER_EventSystem");
                eventSystem.transform.SetParent(parent.transform);
                eventSystem.AddComponent<EventSystem>();
                eventSystem.AddComponent<InputSystemUIInputModule>();
                Debug.Log("[Moonmail Setup] Created placeholder EventSystem.");
            }
        }

        private static void CreateCanvas(GameObject parent)
        {
            var canvasObject = FindSceneObject("PLACEHOLDER_UI Canvas");
            if (canvasObject == null)
            {
                canvasObject = new GameObject("PLACEHOLDER_UI Canvas");
                canvasObject.transform.SetParent(parent.transform);
                var canvas = canvasObject.AddComponent<Canvas>();
                canvas.renderMode = RenderMode.ScreenSpaceOverlay;
                canvasObject.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
                canvasObject.AddComponent<GraphicRaycaster>();

                var label = new GameObject("PLACEHOLDER_UI_Title_Text");
                label.transform.SetParent(canvasObject.transform);
                var rect = label.AddComponent<RectTransform>();
                rect.anchorMin = new Vector2(0.5f, 1f);
                rect.anchorMax = new Vector2(0.5f, 1f);
                rect.pivot = new Vector2(0.5f, 1f);
                rect.anchoredPosition = new Vector2(0f, -24f);
                rect.sizeDelta = new Vector2(520f, 80f);
                AddTextComponent(label);
                Debug.Log("[Moonmail Setup] Created placeholder UI Canvas.");
            }
        }

        private static void AddTextComponent(GameObject target)
        {
            var tmpType = Type.GetType("TMPro.TextMeshProUGUI, Unity.TextMeshPro");
            if (tmpType != null)
            {
                var component = target.AddComponent(tmpType);
                tmpType.GetProperty("text")?.SetValue(component, "MOONMAIL PLACEHOLDER");
                tmpType.GetProperty("fontSize")?.SetValue(component, 36f);
                tmpType.GetProperty("color")?.SetValue(component, new Color(1f, 0.9f, 0.65f));
                return;
            }

            var text = target.AddComponent<Text>();
            text.text = "MOONMAIL PLACEHOLDER";
            text.fontSize = 32;
            text.color = new Color(1f, 0.9f, 0.65f);
            text.alignment = TextAnchor.MiddleCenter;
        }

        private static void ConfigureSceneAtmosphere()
        {
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.18f, 0.43f, 0.55f);
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogColor = new Color(0.33f, 0.22f, 0.47f);
            RenderSettings.fogDensity = 0.018f;
        }

        private static GameObject CreateBuildingObject()
        {
            var body = GameObject.CreatePrimitive(PrimitiveType.Cube);
            body.name = "PLACEHOLDER_Building";
            body.transform.localScale = new Vector3(2f, 2f, 2f);
            AssignMaterial(body, "Assets/Moonmail/Art/Materials/PLACEHOLDER_BuildingPastel.mat");
            return body;
        }

        private static GameObject CreateLampObject()
        {
            var root = new GameObject("PLACEHOLDER_Lamp");
            var post = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            post.name = "PLACEHOLDER_Lamp_Post";
            post.transform.SetParent(root.transform);
            post.transform.localPosition = new Vector3(0f, 1.1f, 0f);
            post.transform.localScale = new Vector3(0.09f, 1.1f, 0.09f);
            AssignMaterial(post, "Assets/Moonmail/Art/Materials/PLACEHOLDER_RoofMuted.mat");

            var bulb = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            bulb.name = "PLACEHOLDER_Lamp_Bulb";
            bulb.transform.SetParent(root.transform);
            bulb.transform.localPosition = new Vector3(0f, 2.25f, 0f);
            bulb.transform.localScale = Vector3.one * 0.32f;
            AssignMaterial(bulb, "Assets/Moonmail/Art/Materials/PLACEHOLDER_LanternEmissive.mat");

            var light = bulb.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = new Color(1f, 0.72f, 0.29f);
            light.intensity = 2.4f;
            light.range = 4.5f;
            return root;
        }

        private static GameObject CreateMailboxObject()
        {
            var mailbox = GameObject.CreatePrimitive(PrimitiveType.Cube);
            mailbox.name = "PLACEHOLDER_Mailbox";
            mailbox.transform.localScale = new Vector3(0.65f, 0.65f, 0.45f);
            AssignMaterial(mailbox, "Assets/Moonmail/Art/Materials/PLACEHOLDER_Mailbox.mat");
            return mailbox;
        }

        private static GameObject CreateGhostMarkerObject()
        {
            var ghost = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            ghost.name = "PLACEHOLDER_GhostMarker";
            ghost.transform.localScale = new Vector3(0.75f, 1.15f, 0.75f);
            AssignMaterial(ghost, "Assets/Moonmail/Art/Materials/PLACEHOLDER_NightGhost.mat");
            return ghost;
        }

        private static GameObject CreatePlayerObject()
        {
            var player = new GameObject(MoonmailProjectPaths.PlayerName);
            var characterController = player.AddComponent<CharacterController>();
            characterController.height = 1.65f;
            characterController.radius = 0.34f;
            characterController.center = new Vector3(0f, 0.82f, 0f);
            characterController.slopeLimit = 45f;
            characterController.stepOffset = 0.28f;

            var movement = player.AddComponent<PlayerMovementController>();
            var interaction = player.AddComponent<PlayerInteractionController>();
            var playerInput = player.AddComponent<PlayerInput>();
            var inputController = player.AddComponent<PlayerInputController>();
            var inputActions = AssetDatabase.LoadAssetAtPath<InputActionAsset>(MoonmailProjectPaths.MoonmailInputActions);
            playerInput.actions = inputActions;
            playerInput.defaultActionMap = "Gameplay";
            playerInput.neverAutoSwitchControlSchemes = false;

            SetObjectReference(movement, "characterController", characterController);
            SetObjectReference(interaction, "movementController", movement);
            SetObjectReference(inputController, "playerInput", playerInput);
            SetObjectReference(inputController, "movementController", movement);
            SetObjectReference(inputController, "interactionController", interaction);

            var body = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            body.name = "PLACEHOLDER_Player_Body";
            body.transform.SetParent(player.transform);
            body.transform.localPosition = new Vector3(0f, 0.85f, 0f);
            body.transform.localScale = new Vector3(0.65f, 0.78f, 0.65f);
            var bodyCollider = body.GetComponent<Collider>();
            if (bodyCollider != null)
            {
                Object.DestroyImmediate(bodyCollider);
            }

            AssignMaterial(body, "Assets/Moonmail/Art/Materials/PLACEHOLDER_PlayerPostie.mat");

            var satchel = GameObject.CreatePrimitive(PrimitiveType.Cube);
            satchel.name = "PLACEHOLDER_Player_MailSatchel";
            satchel.transform.SetParent(player.transform);
            satchel.transform.localPosition = new Vector3(-0.38f, 0.88f, -0.05f);
            satchel.transform.localScale = new Vector3(0.22f, 0.42f, 0.52f);
            var satchelCollider = satchel.GetComponent<Collider>();
            if (satchelCollider != null)
            {
                Object.DestroyImmediate(satchelCollider);
            }

            AssignMaterial(satchel, "Assets/Moonmail/Art/Materials/PLACEHOLDER_Mailbox.mat");
            return player;
        }

        private static GameObject EnsurePlayerInstance()
        {
            var existing = FindSceneObject(MoonmailProjectPaths.PlayerName);
            if (existing != null)
            {
                EnsurePlayerComponents(existing);
                return existing;
            }

            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(MoonmailProjectPaths.PlayerPrefab);
            var player = prefab != null
                ? (GameObject)PrefabUtility.InstantiatePrefab(prefab)
                : CreatePlayerObject();

            player.name = MoonmailProjectPaths.PlayerName;
            var spawn = FindSceneObject(MoonmailProjectPaths.PlayerSpawnName);
            player.transform.position = spawn != null ? spawn.transform.position : new Vector3(0f, 0.1f, -2.25f);
            player.transform.rotation = spawn != null ? spawn.transform.rotation : Quaternion.Euler(0f, 180f, 0f);
            EnsurePlayerComponents(player);
            Debug.Log("[Moonmail Setup] Player placed in prototype scene.");
            return player;
        }

        private static void EnsurePlayerComponents(GameObject player)
        {
            var characterController = GetOrAddComponent<CharacterController>(player);
            characterController.height = Mathf.Max(characterController.height, 1.65f);
            characterController.radius = Mathf.Max(characterController.radius, 0.34f);
            characterController.center = new Vector3(0f, 0.82f, 0f);

            var movement = GetOrAddComponent<PlayerMovementController>(player);
            var interaction = GetOrAddComponent<PlayerInteractionController>(player);
            var playerInput = GetOrAddComponent<PlayerInput>(player);
            var inputController = GetOrAddComponent<PlayerInputController>(player);
            var inputActions = AssetDatabase.LoadAssetAtPath<InputActionAsset>(MoonmailProjectPaths.MoonmailInputActions);

            playerInput.actions = inputActions;
            playerInput.defaultActionMap = "Gameplay";
            playerInput.neverAutoSwitchControlSchemes = false;

            SetObjectReference(movement, "characterController", characterController);
            SetObjectReference(interaction, "movementController", movement);
            SetObjectReference(inputController, "playerInput", playerInput);
            SetObjectReference(inputController, "movementController", movement);
            SetObjectReference(inputController, "interactionController", interaction);
        }

        private static void EnsureScenePlayerReferences(GameObject player, InteractionPromptUI prompt)
        {
            var cameraObject = FindSceneObject(MoonmailProjectPaths.MainCameraName);
            var movement = player.GetComponent<PlayerMovementController>();
            var interaction = player.GetComponent<PlayerInteractionController>();

            if (movement != null && cameraObject != null)
            {
                SetObjectReference(movement, "cameraTransform", cameraObject.transform);
            }

            if (interaction != null)
            {
                SetObjectReference(interaction, "promptUI", prompt);
            }
        }

        private static void EnsureCinemachineRig(GameObject systemsRoot, GameObject player)
        {
            var mainCamera = FindSceneObject(MoonmailProjectPaths.MainCameraName);
            if (mainCamera == null)
            {
                CreateCamera(systemsRoot);
                mainCamera = FindSceneObject(MoonmailProjectPaths.MainCameraName);
            }

            if (mainCamera == null)
            {
                Debug.LogError("[Moonmail Setup] Cannot create Cinemachine rig because the main camera is missing.");
                return;
            }

            mainCamera.tag = "MainCamera";
            var camera = GetOrAddComponent<Camera>(mainCamera);
            camera.orthographic = true;
            camera.orthographicSize = 7.4f;
            camera.clearFlags = CameraClearFlags.Skybox;
            GetOrAddComponent<AudioListener>(mainCamera);

            var brain = GetOrAddComponent<CinemachineBrain>(mainCamera);
            brain.DefaultBlend = new CinemachineBlendDefinition(CinemachineBlendDefinition.Styles.EaseInOut, 0.45f);
            brain.UpdateMethod = CinemachineBrain.UpdateMethods.SmartUpdate;
            brain.BlendUpdateMethod = CinemachineBrain.BrainUpdateMethods.LateUpdate;

            var rig = FindSceneObject(MoonmailProjectPaths.CinemachineCameraName);
            if (rig == null)
            {
                rig = new GameObject(MoonmailProjectPaths.CinemachineCameraName);
                rig.transform.SetParent(systemsRoot.transform);
                Debug.Log("[Moonmail Setup] Created Cinemachine isometric camera.");
            }

            rig.transform.position = player.transform.position + new Vector3(0f, 8.5f, -8.5f);
            rig.transform.rotation = Quaternion.Euler(55f, 0f, 0f);

            var cinemachineCamera = GetOrAddComponent<CinemachineCamera>(rig);
            cinemachineCamera.Follow = player.transform;
            cinemachineCamera.LookAt = player.transform;
            var lens = cinemachineCamera.Lens;
            lens.ModeOverride = LensSettings.OverrideModes.Orthographic;
            lens.OrthographicSize = 7.4f;
            lens.NearClipPlane = 0.1f;
            lens.FarClipPlane = 120f;
            cinemachineCamera.Lens = lens;

            var follow = GetOrAddComponent<CinemachineFollow>(rig);
            follow.FollowOffset = new Vector3(0f, 8.5f, -8.5f);
            follow.TrackerSettings = new TrackerSettings
            {
                BindingMode = BindingMode.WorldSpace,
                PositionDamping = new Vector3(0.55f, 0.75f, 0.55f),
                AngularDampingMode = AngularDampingMode.Euler,
                RotationDamping = new Vector3(0.35f, 0.35f, 0.35f),
                QuaternionDamping = 0.35f
            };

            var deoccluder = GetOrAddComponent<CinemachineDeoccluder>(rig);
            deoccluder.MinimumDistanceFromTarget = 1.2f;
            deoccluder.CollideAgainst = ~0;
            deoccluder.AvoidObstacles = new CinemachineDeoccluder.ObstacleAvoidance
            {
                Enabled = true,
                DistanceLimit = 12f,
                MinimumOcclusionTime = 0.08f,
                CameraRadius = 0.35f,
                Strategy = CinemachineDeoccluder.ObstacleAvoidance.ResolutionStrategy.PullCameraForward,
                MaximumEffort = 4,
                SmoothingTime = 0.1f,
                Damping = 0.65f,
                DampingWhenOccluded = 0.25f
            };
        }

        private static InteractionPromptUI EnsureInteractionPromptUI(GameObject systemsRoot)
        {
            var canvasObject = FindSceneObject("PLACEHOLDER_UI Canvas");
            if (canvasObject == null)
            {
                CreateCanvas(systemsRoot);
                canvasObject = FindSceneObject("PLACEHOLDER_UI Canvas");
            }

            var promptObject = FindSceneObject(MoonmailProjectPaths.InteractionPromptName);
            if (promptObject == null)
            {
                promptObject = new GameObject(MoonmailProjectPaths.InteractionPromptName);
                promptObject.transform.SetParent(canvasObject.transform);
                var rect = promptObject.AddComponent<RectTransform>();
                rect.anchorMin = new Vector2(0.5f, 0f);
                rect.anchorMax = new Vector2(0.5f, 0f);
                rect.pivot = new Vector2(0.5f, 0f);
                rect.anchoredPosition = new Vector2(0f, 56f);
                rect.sizeDelta = new Vector2(440f, 56f);

                var background = promptObject.AddComponent<Image>();
                background.color = new Color(0.08f, 0.09f, 0.12f, 0.72f);
                promptObject.AddComponent<CanvasGroup>();

                var textObject = new GameObject("PLACEHOLDER_InteractionPrompt_Text");
                textObject.transform.SetParent(promptObject.transform);
                var textRect = textObject.AddComponent<RectTransform>();
                textRect.anchorMin = Vector2.zero;
                textRect.anchorMax = Vector2.one;
                textRect.offsetMin = new Vector2(18f, 8f);
                textRect.offsetMax = new Vector2(-18f, -8f);
                var text = textObject.AddComponent<TextMeshProUGUI>();
                text.text = "Press E";
                text.fontSize = 24f;
                text.alignment = TextAlignmentOptions.Center;
                text.color = new Color(1f, 0.9f, 0.66f);
                Debug.Log("[Moonmail Setup] Created interaction prompt UI.");
            }

            var prompt = GetOrAddComponent<InteractionPromptUI>(promptObject);
            SetObjectReference(prompt, "canvasGroup", promptObject.GetComponent<CanvasGroup>());
            SetObjectReference(prompt, "promptText", promptObject.GetComponentInChildren<TextMeshProUGUI>(true));
            return prompt;
        }

        private static void EnsurePlaceholderInteractables(GameObject environmentRoot)
        {
            AddInteractableToObject("PLACEHOLDER_DeliveryMailbox_01", "mailbox_01", "Deliver letter");
            AddInteractableToObject("PLACEHOLDER_DeliveryMailbox_02", "mailbox_02", "Deliver letter");
            AddInteractableToObject("PLACEHOLDER_DeliveryMailbox_03", "mailbox_03", "Deliver letter");
            AddInteractableToObject("PLACEHOLDER_TownWell", "town_well", "Peer into the well");

            var letter = FindSceneObject("PLACEHOLDER_Letter_OnGround");
            if (letter == null)
            {
                letter = GameObject.CreatePrimitive(PrimitiveType.Cube);
                letter.name = "PLACEHOLDER_Letter_OnGround";
                letter.transform.SetParent(environmentRoot.transform);
                letter.transform.position = new Vector3(2.2f, 0.06f, -1.2f);
                letter.transform.localScale = new Vector3(0.72f, 0.04f, 0.48f);
                AssignMaterial(letter, "Assets/Moonmail/Art/Materials/PLACEHOLDER_LetterPaper.mat");
            }

            AddInteractableToObject(letter, "letter_ground", "Pick up letter");

            var resident = FindSceneObject("PLACEHOLDER_TownResident");
            if (resident == null)
            {
                resident = GameObject.CreatePrimitive(PrimitiveType.Capsule);
                resident.name = "PLACEHOLDER_TownResident";
                resident.transform.SetParent(environmentRoot.transform);
                resident.transform.position = new Vector3(-2.1f, 0.9f, 1.8f);
                resident.transform.localScale = new Vector3(0.65f, 0.9f, 0.65f);
                AssignMaterial(resident, "Assets/Moonmail/Art/Materials/PLACEHOLDER_Resident.mat");
            }

            AddInteractableToObject(resident, "town_resident", "Talk");

            var door = FindSceneObject("PLACEHOLDER_ClosedDoor");
            if (door == null)
            {
                door = GameObject.CreatePrimitive(PrimitiveType.Cube);
                door.name = "PLACEHOLDER_ClosedDoor";
                door.transform.SetParent(environmentRoot.transform);
                door.transform.position = new Vector3(0f, 0.75f, -4.6f);
                door.transform.localScale = new Vector3(0.8f, 1.5f, 0.12f);
                AssignMaterial(door, "Assets/Moonmail/Art/Materials/PLACEHOLDER_RoofMuted.mat");
            }

            AddInteractableToObject(door, "closed_door", "Inspect door");
        }

        private static void AddInteractableToObject(string objectName, string interactionId, string prompt)
        {
            var target = FindSceneObject(objectName);
            if (target != null)
            {
                AddInteractableToObject(target, interactionId, prompt);
            }
        }

        private static void AddInteractableToObject(GameObject target, string interactionId, string prompt)
        {
            var collider = target.GetComponent<Collider>();
            if (collider == null)
            {
                collider = target.AddComponent<BoxCollider>();
            }

            var interactable = GetOrAddComponent<PlaceholderInteractable>(target);
            var serialized = new SerializedObject(interactable);
            serialized.FindProperty("interactionId").stringValue = interactionId;
            serialized.FindProperty("prompt").stringValue = prompt;
            serialized.FindProperty("canInteract").boolValue = true;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }

        private static GameObject GetOrCreatePrimitive(string name, PrimitiveType primitiveType, Transform parent)
        {
            var existing = FindSceneObject(name);
            if (existing != null)
            {
                return existing;
            }

            var created = GameObject.CreatePrimitive(primitiveType);
            created.name = name;
            created.transform.SetParent(parent);
            Debug.Log($"[Moonmail Setup] Created placeholder object: {name}");
            return created;
        }

        private static void AssignMaterial(GameObject gameObject, string path)
        {
            var renderer = gameObject.GetComponent<Renderer>();
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (renderer != null && material != null)
            {
                renderer.sharedMaterial = material;
            }
        }

        private static T GetOrAddComponent<T>(GameObject gameObject) where T : Component
        {
            var component = gameObject.GetComponent<T>();
            if (component != null)
            {
                return component;
            }

            component = gameObject.AddComponent<T>();
            Debug.Log($"[Moonmail Setup] Added component {typeof(T).Name} to {gameObject.name}.");
            return component;
        }

        private static void SetObjectReference(Object target, string propertyName, Object value)
        {
            if (target == null)
            {
                return;
            }

            var serialized = new SerializedObject(target);
            var property = serialized.FindProperty(propertyName);
            if (property == null)
            {
                Debug.LogWarning($"[Moonmail Setup] Serialized property not found: {target.name}.{propertyName}");
                return;
            }

            property.objectReferenceValue = value;
            serialized.ApplyModifiedPropertiesWithoutUndo();
            EditorUtility.SetDirty(target);
        }

        private static GameObject FindSceneObject(string name)
        {
            return Object.FindObjectsByType<GameObject>(FindObjectsInactive.Include)
                .FirstOrDefault(item => item.scene.IsValid() && item.name == name);
        }

        private static bool ConfirmAssetModification(string path, string action)
        {
            if (Application.isBatchMode)
            {
                Debug.LogWarning($"[Moonmail Setup] Existing asset will be preserved while setup attempts to {action}: {path}");
                return true;
            }

            return EditorUtility.DisplayDialog(
                "Moonmail Setup",
                $"The asset already exists:\n{path}\n\nSetup will {action} without overwriting existing objects or user edits.",
                "Continue",
                "Cancel");
        }
    }

    public sealed class MoonmailValidationReport
    {
        public readonly List<string> Errors = new();
        public readonly List<string> Warnings = new();

        public bool HasErrors => Errors.Count > 0;

        public void Require(bool condition, string message)
        {
            if (!condition)
            {
                Errors.Add(message);
            }
        }

        public void WarnIf(bool condition, string message)
        {
            if (condition)
            {
                Warnings.Add(message);
            }
        }

        public void LogToConsole()
        {
            foreach (var warning in Warnings)
            {
                Debug.LogWarning($"[Moonmail Validator] {warning}");
            }

            foreach (var error in Errors)
            {
                Debug.LogError($"[Moonmail Validator] {error}");
            }

            if (HasErrors)
            {
                Debug.LogError($"[Moonmail Validator] Validation failed with {Errors.Count} error(s).");
            }
            else
            {
                Debug.Log($"[Moonmail Validator] Validation passed with {Warnings.Count} warning(s).");
            }
        }
    }

    public static class MoonmailProjectValidator
    {
        public static MoonmailValidationReport ValidateProject(bool openPrototypeScene)
        {
            var report = new MoonmailValidationReport();

            ValidatePackages(report);
            ValidateAssets(report);

            if (openPrototypeScene && File.Exists(MoonmailProjectPaths.PrototypeScene))
            {
                OpenPrototypeSceneForValidation();
            }

            ValidateScene(report);
            ValidateBuildSettings(report);
            return report;
        }

        private static void ValidatePackages(MoonmailValidationReport report)
        {
            var packages = UnityEditor.PackageManager.PackageInfo.GetAllRegisteredPackages();
            var installed = new HashSet<string>(packages.Select(package => package.name));

            foreach (var requiredPackage in MoonmailProjectSetup.RequiredPackages)
            {
                report.Require(installed.Contains(requiredPackage.PackageName), $"Required package missing: {requiredPackage.Label} ({requiredPackage.PackageName})");
                if (!string.IsNullOrEmpty(requiredPackage.TypeName))
                {
                    report.Require(Type.GetType(requiredPackage.TypeName) != null, $"Required package type missing: {requiredPackage.Label} ({requiredPackage.TypeName})");
                }
            }
        }

        private static void ValidateAssets(MoonmailValidationReport report)
        {
            report.Require(File.Exists(MoonmailProjectPaths.PrototypeScene), $"Prototype scene missing: {MoonmailProjectPaths.PrototypeScene}");
            report.Require(File.Exists(MoonmailProjectPaths.MoonmailInputActions), $"Input actions asset missing: {MoonmailProjectPaths.MoonmailInputActions}");
            report.Require(File.Exists(MoonmailProjectPaths.PlayerPrefab), $"Player prefab missing: {MoonmailProjectPaths.PlayerPrefab}");
            report.Require(File.Exists(MoonmailProjectPaths.GameSettings), $"Settings asset missing: {MoonmailProjectPaths.GameSettings}");
            report.Require(File.Exists(MoonmailProjectPaths.VisualSettings), $"Settings asset missing: {MoonmailProjectPaths.VisualSettings}");
            report.Require(File.Exists(MoonmailProjectPaths.AudioSettings), $"Settings asset missing: {MoonmailProjectPaths.AudioSettings}");
            report.Require(File.Exists(MoonmailProjectPaths.InputSettings), $"Settings asset missing: {MoonmailProjectPaths.InputSettings}");
            ValidateInputActions(report);
        }

        private static void ValidateInputActions(MoonmailValidationReport report)
        {
            var inputActions = AssetDatabase.LoadAssetAtPath<InputActionAsset>(MoonmailProjectPaths.MoonmailInputActions);
            if (inputActions == null)
            {
                return;
            }

            report.Require(inputActions.FindAction("Move", false) != null, "Input actions must include Move.");
            report.Require(inputActions.FindAction("Interact", false) != null, "Input actions must include Interact.");
            report.Require(inputActions.FindAction("Journal", false) != null, "Input actions must include Journal.");
            report.Require(inputActions.FindAction("Pause", false) != null, "Input actions must include Pause.");
            report.Require(inputActions.FindAction("Cancel", false) != null, "Input actions must include Cancel.");
            report.Require(inputActions.FindAction("Submit", false) != null, "Input actions must include Submit.");
        }

        private static void ValidateScene(MoonmailValidationReport report)
        {
            var scene = SceneManager.GetActiveScene();
            if (scene.path != MoonmailProjectPaths.PrototypeScene)
            {
                report.Errors.Add($"Active scene is not the prototype scene: {MoonmailProjectPaths.PrototypeScene}");
                return;
            }

            var sceneObjects = Object.FindObjectsByType<GameObject>(FindObjectsInactive.Include)
                .Where(item => item.scene == scene)
                .ToArray();

            report.Require(sceneObjects.Any(item => item.GetComponent<Camera>() != null && item.CompareTag("MainCamera")), "Main Camera missing or not tagged MainCamera.");
            report.Require(sceneObjects.Any(item => item.GetComponent<EventSystem>() != null), "EventSystem missing.");
            report.Require(sceneObjects.Any(item => item.name == MoonmailProjectPaths.PlayerSpawnName), "Player spawn missing.");
            report.Require(sceneObjects.Any(item => item.name == MoonmailProjectPaths.PlayerName && item.GetComponent<PlayerMovementController>() != null), "Player movement controller missing.");
            report.Require(sceneObjects.Any(item => item.name == MoonmailProjectPaths.PlayerName && item.GetComponent<PlayerInteractionController>() != null), "Player interaction controller missing.");
            report.Require(sceneObjects.Any(item => item.name == MoonmailProjectPaths.PlayerName && item.GetComponent<PlayerInput>() != null), "Player Input component missing.");
            report.Require(sceneObjects.Any(item => item.name == MoonmailProjectPaths.CinemachineCameraName && item.GetComponent<CinemachineCamera>() != null), "Cinemachine camera missing.");
            report.Require(sceneObjects.Any(item => item.name == MoonmailProjectPaths.InteractionPromptName && item.GetComponent<InteractionPromptUI>() != null), "Interaction prompt UI missing.");
            report.Require(sceneObjects.Count(item => item.name == MoonmailProjectPaths.GameSystemsRootName) == 1, "Duplicate or missing GameSystems root.");
            report.Require(sceneObjects.Count(item => item.GetComponent<EventSystem>() != null) == 1, "Duplicate EventSystem found.");
            report.Require(sceneObjects.Count(item => item.GetComponent<Camera>() != null && item.CompareTag("MainCamera")) == 1, "Duplicate Main Camera found.");
            report.Require(sceneObjects.Count(item => item.name == MoonmailProjectPaths.PlayerName) == 1, "Duplicate Player found.");
            report.Require(sceneObjects.Count(item => item.name == MoonmailProjectPaths.CinemachineCameraName) == 1, "Duplicate Cinemachine camera found.");
            report.Require(sceneObjects.Count(item => item.GetComponent<PlaceholderInteractable>() != null) >= 5, "Expected at least five placeholder interactables.");

            foreach (var gameObject in sceneObjects)
            {
                foreach (var component in gameObject.GetComponents<Component>())
                {
                    report.Require(component != null, $"Missing script found on GameObject: {gameObject.name}");
                }
            }
        }

        private static void ValidateBuildSettings(MoonmailValidationReport report)
        {
            var buildScene = EditorBuildSettings.scenes.FirstOrDefault(scene => scene.path == MoonmailProjectPaths.PrototypeScene);
            report.Require(buildScene != null && buildScene.enabled, $"Prototype scene is not enabled in Build Settings: {MoonmailProjectPaths.PrototypeScene}");
        }

        private static void OpenPrototypeSceneForValidation()
        {
            var activeScene = SceneManager.GetActiveScene();
            if (activeScene.path == MoonmailProjectPaths.PrototypeScene)
            {
                return;
            }

            if (activeScene.isDirty && !Application.isBatchMode)
            {
                var shouldContinue = EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo();
                if (!shouldContinue)
                {
                    Debug.LogWarning("[Moonmail Validator] Validation cancelled because the current scene has unsaved changes.");
                    return;
                }
            }

            EditorSceneManager.OpenScene(MoonmailProjectPaths.PrototypeScene, OpenSceneMode.Single);
        }
    }

    public static class MoonmailBatchCommands
    {
        public static void SetupCompletePrototype()
        {
            MoonmailProjectSetup.SetupCompletePrototypeWithoutPackageInstall();
            var report = MoonmailProjectValidator.ValidateProject(true);
            report.LogToConsole();
            EditorApplication.Exit(report.HasErrors ? 1 : 0);
        }

        public static void BuildWindowsDevelopment()
        {
            MoonmailProjectSetup.AddScenesToBuildSettings();
            var outputDirectory = "Builds/MoonmailPrototype";
            Directory.CreateDirectory(outputDirectory);

            var options = new BuildPlayerOptions
            {
                scenes = new[] { MoonmailProjectPaths.PrototypeScene },
                locationPathName = Path.Combine(outputDirectory, "Moonmail.exe"),
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.Development
            };

            var report = BuildPipeline.BuildPlayer(options);
            Debug.Log($"[Moonmail Build] Result: {report.summary.result}, Errors: {report.summary.totalErrors}, Warnings: {report.summary.totalWarnings}");
            EditorApplication.Exit(report.summary.result == BuildResult.Succeeded ? 0 : 1);
        }
    }
}
