using BepInEx;
using R2API;
using RoR2;
using RoR2.ContentManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering.PostProcessing;
using UnityEngine.AddressableAssets;

namespace ArtifactOfDarkness
{
  [BepInPlugin(PluginGUID, PluginName, PluginVersion)]
  public class Main : BaseUnityPlugin
  {
    public const string PluginGUID = PluginAuthor + "." + PluginName;
    public const string PluginAuthor = "Nuxlar";
    public const string PluginName = "ArtifactOfDarkness";
    public const string PluginVersion = "1.0.0";

    internal static Main Instance { get; private set; }
    public static string PluginDirectory { get; private set; }

    private Material matSkybox = Addressables.LoadAssetAsync<Material>("RoR2/Base/mysteryspace/matSkyboxMysterySpace.mat").WaitForCompletion();

    private static ArtifactDef artifactDef = ScriptableObject.CreateInstance<ArtifactDef>();
    private AssetBundleCreateRequest artifactAssets;
    private Sprite artifactIconOn;
    private Sprite artifactIconOff;

    public void Awake()
    {
      Instance = this;

      Log.Init(Logger);
      // LoadAssets();

      /*
      this.artifactAssets = AssetBundle.LoadFromFileAsync(System.IO.Path.Combine(System.IO.Path.GetDirectoryName(this.Info.Location), "artifactofdarkness.bundle"));
      this.artifactIconOff = this.artifactAssets.assetBundle.LoadAssetAsync<Sprite>("assets/darknessartifactoff.png").asset as Sprite;
      this.artifactIconOn = this.artifactAssets.assetBundle.LoadAssetAsync<Sprite>("assets/darknessartifacton.png").asset as Sprite;
  
      SetupArtifact();
*/
      On.RoR2.SceneDirector.Start += DarkenScene;
      On.RoR2.CharacterMaster.OnBodyStart += AddFlashlight;
    }
    private void SetupArtifact()
    {
      artifactDef.cachedName = "GupArtifact";
      artifactDef.nameToken = "Artifact of Gup";
      artifactDef.descriptionToken = "Enemies split on death.";
      artifactDef.smallIconSelectedSprite = artifactIconOn;
      artifactDef.smallIconDeselectedSprite = artifactIconOff;
      ContentAddition.AddArtifactDef(artifactDef);
    }

    private void AddFlashlight(On.RoR2.CharacterMaster.orig_OnBodyStart orig, CharacterMaster self, CharacterBody body)
    {
      orig(self, body);
      if (body && body.isPlayerControlled)
      {
        string sceneName = SceneManager.GetActiveScene().name;
        //  
        GameObject flashlight = new GameObject(body.name + "Flashlight");
        // flashlight.transform.parent = body.modelLocator.modelTransform;
        flashlight.transform.parent = body.transform;
        flashlight.transform.localPosition = new Vector3(0, 10, 0);
        flashlight.AddComponent<FlashlightRotator>();
        Light light = flashlight.AddComponent<Light>();
        light.type = LightType.Spot;
        light.range = 100;
        light.spotAngle = 80;
        if (sceneName == "snowyforest" || sceneName == "frozenwall")
          light.intensity = 5;
        else
          light.intensity = 10;
        light.color = Color.white;
      }
    }

    private void DarkenScene(On.RoR2.SceneDirector.orig_Start orig, SceneDirector self)
    {
      string sceneName = SceneManager.GetActiveScene().name;
      SceneInfo currentScene = SceneInfo.instance;
      if (currentScene)
      {
        PostProcessVolume volume = currentScene.GetComponent<PostProcessVolume>();
        if (!volume || !volume.isActiveAndEnabled)
        {
          GameObject alt = GameObject.Find("PP + Amb");
          if (!alt || (!alt?.GetComponent<PostProcessVolume>()?.isActiveAndEnabled ?? true))
            alt = GameObject.Find("PP, Global");
          if (!alt || (!alt?.GetComponent<PostProcessVolume>()?.isActiveAndEnabled ?? true))
            alt = GameObject.Find("GlobalPostProcessVolume, Base");
          if (!alt || (!alt?.GetComponent<PostProcessVolume>()?.isActiveAndEnabled ?? true))
            alt = GameObject.Find("PP+Amb");
          if (!alt || (!alt?.GetComponent<PostProcessVolume>()?.isActiveAndEnabled ?? true))
            alt = GameObject.Find("MapZones")?.transform?.Find("PostProcess Zones")?.Find("SandOvercast")?.gameObject;
          if (alt)
            volume = alt.GetComponent<PostProcessVolume>();
          if (sceneName == "moon2")
          {
            volume = currentScene.gameObject.AddComponent<PostProcessVolume>();
            volume.profile.AddSettings<RampFog>();

            volume.enabled = true;
            volume.isGlobal = true;
            volume.priority = 9999f;
          }
        }
        if (volume)
        {
          volume.enabled = false;
          if (sceneName == "snowyforest")
            GameObject.Find("PP + Amb").SetActive(false);
          if (sceneName == "ancientloft")
            GameObject.Find("Sun").SetActive(false);
          GameObject sun = GameObject.Find("Directional Light (SUN)");
          if (sun)
            sun.SetActive(false);
          SetAmbientLight ambLight = new GameObject("Darkness").AddComponent<SetAmbientLight>();
          ambLight.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
          ambLight.skyboxMaterial = matSkybox;
          ambLight.setSkyboxMaterial = true;
          ambLight.setAmbientLightColor = true;
          ambLight.ambientIntensity = 1f;
          ambLight.ambientSkyColor = Color.black;
          ambLight.ApplyLighting();
        }
      }
      orig(self);
    }
    private static void LoadAssets()
    {
      // Example for how to properly load in assets to be used later
      // AssetAsyncReferenceManager<Material>.LoadAsset(new AssetReferenceT<Material>(RoR2BepInExPack.GameAssetPaths.RoR2_Base_moon.matMoonTerrain_mat)).Completed += (x) => variableName = x.Result;
    }

    /*
        private static void TweakAssets()
        {
          Example for how to edit an asset once it finishes loading
          AssetAsyncReferenceManager<GameObject>.LoadAsset(new AssetReferenceT<Material>(RoR2BepInExPack.GameAssetPaths.RoR2_DLC2_Items_LowerPricedChests.PickupSaleStar_prefab)).Completed += delegate (AsyncOperationHandle<GameObject> obj)
          {
            MeshCollider collider = obj.Result.transform.find("SaleStar")?.GetComponent<MeshCollider>();
            if (collider)
            {
              collider.convex = true;
            }
          };
        }
    */
  }
}
