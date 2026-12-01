// Minimal API stubs so mcs can type-check the RealityScan importer drill.
// These are NOT the Unity Engine. A successful compile is COMPILED_AGAINST_STUBS, never COMPILED_AGAINST_UNITY.
// Extended from the 2026-11-30 Cert Artist stub set.
using System;
using System.Collections.Generic;

namespace UnityEngine
{
    public class Object {
        public string name;
        public static void Destroy(Object o) {}
        public static void DestroyImmediate(Object o) {}
        public static implicit operator bool(Object o) { return o != null; }
    }
    public class Component : Object { public GameObject gameObject; public Transform transform; public T GetComponent<T>() where T : class { return null; } }
    public class Behaviour : Component { public bool enabled; }
    public class MonoBehaviour : Behaviour {
        public static void print(object o) {}
    }
    public class GameObject : Object {
        public Transform transform;
        public GameObject() {}
        public GameObject(string n) { name = n; }
        public GameObject(string n, params Type[] c) { name = n; }
        public T AddComponent<T>() where T : Component, new() { return new T(); }
        public T GetComponent<T>() where T : class { return null; }
        public static GameObject CreatePrimitive(PrimitiveType t) { return new GameObject(); }
        public static GameObject Find(string n) { return null; }
    }
    public class Transform : Component {
        public Vector3 position, localPosition, eulerAngles, localEulerAngles, localScale, forward, right, up;
        public Quaternion rotation, localRotation;
        public Transform parent;
        public int childCount { get { return 0; } }
        public void SetParent(Transform p, bool w) {}
        public Transform GetChild(int i) { return this; }
    }
    public struct Vector2 { public float x,y; public Vector2(float x,float y){this.x=x;this.y=y;} public static Vector2 one { get { return new Vector2(1,1); } } }
    public struct Vector3 {
        public float x,y,z;
        public Vector3(float x,float y,float z){this.x=x;this.y=y;this.z=z;}
        public static Vector3 zero { get { return new Vector3(); } }
        public static Vector3 one { get { return new Vector3(1,1,1); } }
    }
    public struct Vector4 {
        public float x,y,z,w;
        public Vector4(float x,float y,float z,float w){this.x=x;this.y=y;this.z=z;this.w=w;}
        public static Vector4 zero { get { return new Vector4(); } }
        public static Vector4 one { get { return new Vector4(1,1,1,1); } }
    }
    public struct Color {
        public float r,g,b,a;
        public Color(float r,float g,float b){this.r=r;this.g=g;this.b=b;this.a=1;}
        public Color(float r,float g,float b,float a){this.r=r;this.g=g;this.b=b;this.a=a;}
        public static Color white { get { return new Color(1,1,1); } }
        public static Color black { get { return new Color(0,0,0); } }
    }
    public struct Quaternion { public float x,y,z,w; }
    public struct Rect { public float x,y,width,height; public Rect(float x,float y,float w,float h){this.x=x;this.y=y;width=w;height=h;} }
    public struct LayerMask { public int value; public static implicit operator int(LayerMask m){return m.value;} public static implicit operator LayerMask(int v){return new LayerMask{value=v};} public static int operator ~(LayerMask m){return ~m.value;} }
    public class Texture : Object {}
    public class Texture2D : Texture {
        public int width, height;
        public Texture2D(int w,int h){width=w;height=h;}
        public Texture2D(int w,int h, TextureFormat f, bool m){width=w;height=h;}
        public void SetPixels(Color[] c){}
        public void Apply(){}
    }
    public enum TextureFormat { RGBA32 }
    public enum FilterMode { Point, Bilinear, Trilinear }
    public enum PrimitiveType { Sphere, Capsule, Cylinder, Cube, Plane, Quad }
    public enum Space { World, Self }
    public class Shader : Object { public static Shader Find(string n){ return new Shader(); } }
    public class Material : Object {
        public Shader shader;
        public Material(Shader s){shader=s;}
        public void SetColor(string n, Color c){}
        public void SetFloat(string n, float v){}
        public void SetTexture(string n, Texture t){}
        public void SetInt(string n, int v){}
        public void EnableKeyword(string n){}
        public void DisableKeyword(string n){}
        public void CopyPropertiesFromMaterial(Material m){}
        public int renderQueue;
    }
    public class Renderer : Component { public Material sharedMaterial; public Material material; public Material[] sharedMaterials; public bool enabled; }
    public class MeshRenderer : Renderer {}
    public class Mesh : Object {
        public int vertexCount; public int[] triangles = new int[0];
        public string name;
    }
    public class MeshFilter : Component { public Mesh sharedMesh; public Mesh mesh; }
    public class Camera : Behaviour {
        public static Camera main;
        public bool orthographic; public float fieldOfView, orthographicSize, nearClipPlane, farClipPlane, depth;
        public int cullingMask; public CameraClearFlags clearFlags; public Color backgroundColor;
    }
    public enum CameraClearFlags { Skybox, SolidColor, Depth, Nothing }
    public class Light : Behaviour {
        public LightType type; public Color color; public float intensity, range, spotAngle, innerSpotAngle, shadowStrength;
        public Vector2 areaSize; public LightShadows shadows; public LightmapBakeType lightmapBakeType;
    }
    public enum LightType { Spot, Directional, Point, Area, Rectangle, Disc }
    public enum LightShadows { None, Hard, Soft }
    public enum LightmapBakeType { Realtime, Baked, Mixed }
    public class Terrain : Behaviour {
        public TerrainData terrainData;
        public static GameObject CreateTerrainGameObject(TerrainData d){ return new GameObject("Terrain"); }
    }
    public class TerrainData : Object {
        public int heightmapResolution, alphamapResolution, alphamapWidth, alphamapHeight;
        public Vector3 size;
        public TerrainLayer[] terrainLayers;
        public void SetHeights(int x,int y,float[,] h){}
        public float GetHeight(int x,int y){return 0;}
        public void SetAlphamaps(int x,int y,float[,,] a){}
        public float[,,] GetAlphamaps(int x,int y,int w,int h){return new float[0,0,0];}
    }
    public class TerrainLayer : Object {
        public Texture2D diffuseTexture, normalMapTexture, maskMapTexture;
        public Vector2 tileSize, tileOffset;
        public Color specular; public float metallic, smoothness, normalScale;
        public Vector4 maskMapRemapMin, maskMapRemapMax;
    }
    public class Sprite : Object { public Vector4 border; }
    public class SpriteRenderer : Renderer {
        public Sprite sprite; public SpriteDrawMode drawMode; public Vector2 size;
    }
    public enum SpriteDrawMode { Simple, Sliced, Tiled }
    public enum SpriteMeshType { FullRect, Tight }
    public enum SpriteAlignment { Center, TopLeft, TopCenter, TopRight, LeftCenter, RightCenter, BottomLeft, BottomCenter, BottomRight, Custom }
    public class Motion : Object {}
    public class AnimationClip : Motion { public float frameRate; }
    public class AnimationCurve {
        public Keyframe[] keys = new Keyframe[0];
        public void AddKey(Keyframe k){ }
        public int MoveKey(int i, Keyframe k){ return i; }
    }
    public struct Keyframe {
        public float time, value, inTangent, outTangent;
        public Keyframe(float t,float v){time=t;value=v;inTangent=0;outTangent=0;}
    }
    public partial class Animator : Behaviour {
        public void SetFloat(int h, float v, float d, float dt){}
        public void SetTrigger(int h){}
        public static int StringToHash(string n){ return n.GetHashCode(); }
    }
    public class AudioSource : Behaviour { public void Play(){} }
    public class ParticleSystem : Component {
        public MainModule main { get { return new MainModule(); } }
        public EmissionModule emission { get { return new EmissionModule(); } }
        public ShapeModule shape { get { return new ShapeModule(); } }
        public struct MainModule {
            public float duration, startLifetime, startSpeed, startSize; public bool loop; public int maxParticles;
            public ParticleSystemSimulationSpace simulationSpace;
        }
        public struct EmissionModule {
            public bool enabled; public float rateOverTime;
            public void SetBursts(Burst[] b){}
        }
        public struct ShapeModule { public ParticleSystemShapeType shapeType; public float angle; }
        public struct Burst { public Burst(float t, short c){} public Burst(float t, int c){} }
    }
    public enum ParticleSystemSimulationSpace { Local, World, Custom }
    public enum ParticleSystemShapeType { Cone, Sphere, Hemisphere, Box }
    public class ScriptableObject : Object { public static T CreateInstance<T>() where T : ScriptableObject, new() { return new T(); } public static ScriptableObject CreateInstance(Type t){ return (ScriptableObject)Activator.CreateInstance(t); } public HideFlags hideFlags; }
    public enum HideFlags { None, HideInHierarchy, HideInInspector }
    public class Debug {
        public static void Log(object o){}
        public static void LogWarning(object o){}
        public static void LogError(object o){}
    }
    public class Application { public static bool isPlaying { get { return false; } } public static string unityVersion { get { return "stub"; } } }
    public class Time { public static float deltaTime { get { return 0.016f; } } }
    public class Mathf {
        public static int Max(int a,int b){ return a>b?a:b; }
        public static float Exp(float f){ return (float)Math.Exp(f); }
        public static float Max(float a,float b){ return a>b?a:b; }
    }
    public class RequireComponent : Attribute { public RequireComponent(Type t){} }
    public class SerializeField : Attribute {}
    public class ContextMenu : Attribute { public ContextMenu(string n){} }
    public class HeaderAttribute : Attribute { public HeaderAttribute(string n){} }
    public class RangeAttribute : Attribute { public RangeAttribute(float a,float b){} }

    public static class GraphicsSettings {
        public static RenderPipelineAsset defaultRenderPipeline;
        public static RenderPipelineAsset currentRenderPipeline;
    }
    public class RenderPipelineAsset : ScriptableObject {}
}

namespace UnityEngine.Rendering
{
    public enum BlendMode { Zero, One, SrcAlpha, OneMinusSrcAlpha }
    public class Volume : UnityEngine.Behaviour { public bool isGlobal; public float priority; public VolumeProfile profile; }
    public class VolumeProfile : UnityEngine.ScriptableObject { public List<VolumeComponent> components = new List<VolumeComponent>(); }
    public class VolumeComponent : UnityEngine.ScriptableObject { public bool active; }
    public class VolumeManager {}
}

namespace UnityEngine.UI
{
    public class Graphic : UnityEngine.Component {}
    public class MaskableGraphic : Graphic {}
    public class Image : MaskableGraphic {
        public UnityEngine.Sprite sprite; public Type type; public bool fillCenter; public UnityEngine.Color color;
        public enum Type { Simple, Sliced, Tiled, Filled }
    }
    public class Canvas : UnityEngine.Behaviour { public RenderMode renderMode; }
    public class CanvasScaler : UnityEngine.Behaviour {
        public ScaleMode uiScaleMode; public UnityEngine.Vector2 referenceResolution;
        public enum ScaleMode { ConstantPixelSize, ScaleWithScreenSize, ConstantPhysicalSize }
    }
    public class GraphicRaycaster : UnityEngine.Behaviour {}
    public class RectTransform : UnityEngine.Transform {
        public UnityEngine.Vector2 anchorMin, anchorMax, sizeDelta, anchoredPosition, pivot;
    }
}

namespace UnityEngine
{
    public enum RenderMode { ScreenSpaceOverlay, ScreenSpaceCamera, WorldSpace }
}

namespace Unity.Cinemachine
{
    public class CinemachineBrain : UnityEngine.Behaviour {}
    public class CinemachineCamera : UnityEngine.Behaviour {
        public int Priority; public UnityEngine.Transform Follow, LookAt;
    }
    public class CinemachineFollow : UnityEngine.Behaviour { public UnityEngine.Vector3 FollowOffset; }
    public class CinemachineSplineDolly : UnityEngine.Behaviour { public float CameraPosition; }
}

namespace UnityEngine.Playables
{
    public class PlayableDirector : UnityEngine.Behaviour { public void Play(){} }
}

namespace UnityEditor
{
    public class AssetDatabase {
        public static string GetAssetPath(UnityEngine.Object o){ return ""; }
        public static bool IsValidFolder(string p){ return true; }
        public static string CreateFolder(string p, string n){ return p+"/"+n; }
        public static UnityEngine.Object CreateAsset(UnityEngine.Object a, string p){ return a; }
        public static T LoadAssetAtPath<T>(string p) where T : class { return null; }
        public static string[] FindAssets(string f, string[] folders){ return new string[0]; }
        public static string GUIDToAssetPath(string g){ return ""; }
        public static void SaveAssets(){}
        public static void Refresh(){}
        public static UnityEngine.Object[] LoadAllAssetsAtPath(string p){ return new UnityEngine.Object[0]; }
        public static void ImportAsset(string p){}
        public static void SetLabels(UnityEngine.Object o, string[] labels){}
        public static string[] GetLabels(UnityEngine.Object o){ return new string[0]; }
    }
    public class Selection { public static UnityEngine.Object activeObject; }
    public class AssetImporter : UnityEngine.Object {
        public static AssetImporter GetAtPath(string p){ return null; }
        public void SaveAndReimport(){}
    }
    public class ModelImporter : AssetImporter {
        public float globalScale; public bool useFileScale, useFileUnits, isReadable, importBlendShapes, importVisibility, importCameras, importLights;
        public ModelImporterMeshCompression meshCompression;
        public ModelImporterNormals importNormals; public ModelImporterTangents importTangents;
        public ModelImporterMaterialImportMode materialImportMode;
        public ModelImporterMaterialLocation materialLocation;
        public ModelImporterMaterialName materialName;
        public void SearchAndRemapMaterials(ModelImporterMaterialName n, ModelImporterMaterialSearch s){}
        public void ExtractTextures(string folder){}
    }
    public enum ModelImporterMeshCompression { Off, Low, Medium, High }
    public enum ModelImporterNormals { Import, Calculate, None }
    public enum ModelImporterTangents { Import, CalculateLegacy, CalculateLegacyWithSplitTangents, CalculateMikk, None }
    public enum ModelImporterMaterialImportMode { None, Standard, ImportViaMaterialDescription }
    public enum ModelImporterMaterialLocation { External, InPrefab }
    public enum ModelImporterMaterialName { BasedOnTextureName, BasedOnMaterialName, BasedOnModelNameAndMaterialName }
    public enum ModelImporterMaterialSearch { Local, RecursiveUp, Everywhere }
    public class TextureImporter : AssetImporter {
        public TextureImporterType textureType; public SpriteImportMode spriteImportMode;
        public UnityEngine.FilterMode filterMode; public bool mipmapEnabled;
        public UnityEngine.SpriteMeshType spriteMeshType; public UnityEngine.Vector4 spriteBorder;
        public SpriteMetaData[] spritesheet;
        public int maxTextureSize;
        public TextureImporterCompression textureCompression;
        public bool sRGBTexture;
        public int compressionQuality;
        public bool streamingMipmaps;
        public TextureImporterFormat textureFormat;
        public bool alphaIsTransparency;
    }
    public enum TextureImporterCompression { Uncompressed, Compressed, CompressedHQ, CompressedLQ }
    public enum TextureImporterFormat { Automatic, RGBA32, DXT5, BC7, BC5 }
    public enum TextureImporterType { Default, Sprite, NormalMap, MaskMap }
    public enum SpriteImportMode { None, Single, Multiple }
    public struct SpriteMetaData {
        public string name; public UnityEngine.Rect rect; public int alignment;
        public UnityEngine.Vector2 pivot; public UnityEngine.Vector4 border;
    }
    public class MenuItem : Attribute { public MenuItem(string n){} }
    public class EditorUtility { public static void SetDirty(UnityEngine.Object o){} }
    public class PrefabUtility {
        public static UnityEngine.GameObject SaveAsPrefabAsset(UnityEngine.GameObject go, string p){ return go; }
        public static UnityEngine.Object InstantiatePrefab(UnityEngine.Object a){ return a; }
        public static UnityEngine.GameObject CreateVariant(UnityEngine.Object a, string p){ return new UnityEngine.GameObject(); }
        public static void ApplyPrefabInstance(UnityEngine.GameObject go, InteractionMode m){}
    }
    public enum InteractionMode { AutomatedAction, UserAction }
    public class AnimationUtility {
        public enum TangentMode { Auto, Linear, Constant, Free }
        public static void SetKeyLeftTangentMode(UnityEngine.AnimationCurve c, int i, TangentMode m){}
        public static void SetKeyRightTangentMode(UnityEngine.AnimationCurve c, int i, TangentMode m){}
        public static void SetEditorCurve(UnityEngine.AnimationClip clip, EditorCurveBinding b, UnityEngine.AnimationCurve c){}
    }
    public struct EditorCurveBinding {
        public static EditorCurveBinding FloatCurve(string p, Type t, string prop){ return new EditorCurveBinding(); }
    }
}

namespace UnityEditor.Animations
{
    public class AnimatorController : UnityEngine.Object {
        public AnimatorControllerLayer[] layers = new AnimatorControllerLayer[]{ new AnimatorControllerLayer() };
        public static AnimatorController CreateAnimatorControllerAtPath(string p){ return new AnimatorController(); }
        public void AddParameter(string n, UnityEngine.AnimatorControllerParameterType t){}
    }
    public class AnimatorControllerLayer { public AnimatorStateMachine stateMachine = new AnimatorStateMachine(); }
    public class AnimatorStateMachine {
        public AnimatorState defaultState;
        public AnimatorState AddState(string n){ return new AnimatorState(); }
    }
    public class AnimatorState { public UnityEngine.Motion motion; }
}

namespace UnityEngine
{
    public enum AnimatorControllerParameterType { Float, Int, Bool, Trigger }
}


namespace UnityEngine
{
    public struct Bounds {
        public Vector3 center, size, extents, min, max;
    }
    public struct LOD {
        public float screenRelativeTransitionHeight;
        public float fadeTransitionWidth;
        public Renderer[] renderers;
        public LOD(float screenRelativeTransitionHeight, Renderer[] renderers) {
            this.screenRelativeTransitionHeight = screenRelativeTransitionHeight;
            this.renderers = renderers;
            this.fadeTransitionWidth = 0f;
        }
    }
    public class LODGroup : Component {
        public void SetLODs(LOD[] lods) {}
        public LOD[] GetLODs() { return new LOD[0]; }
        public void RecalculateBounds() {}
        public void ForceLOD(int i) {}
        public int lodCount { get { return 0; } }
    }
}

namespace UnityEditor
{
    public static class EditorGUIUtility {
        public static void PingObject(UnityEngine.Object o) {}
    }
}
