// UCU Artist objective 1.1 (deeper drill) — Model tab (scale, normals, tangents) and Materials tab (extract / remap).
// Status: NOT_RUN. Editor-only. Has not been compiled in a Unity Editor.
// Official: https://docs.unity3d.com/6000.1/Documentation/Manual/FBXImporter-Model.html
//           https://docs.unity3d.com/6000.2/Documentation/Manual/FBXImporter-Materials.html
#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace CageSamples.CertArtist
{
    // Select an FBX or OBJ. Applies the Model and Materials importer fields the exam and the
    // Manual name, extracts embedded textures next to the model, and remaps local materials.
    public static class Obj11_ImporterSettingsDrill
    {
        [MenuItem("CAGE/Cert Artist/1.1 Drill Model And Materials Tabs")]
        static void Apply()
        {
            var path = AssetDatabase.GetAssetPath(Selection.activeObject);
            var importer = AssetImporter.GetAtPath(path) as ModelImporter;
            if (importer == null)
            {
                Debug.LogWarning("Select an FBX or OBJ in the Project window.");
                return;
            }

            // Model / Scene: Unity physics expects 1 unit = 1 metre.
            importer.globalScale = 1f;
            importer.useFileScale = true;
            importer.useFileUnits = true; // Convert Units
            importer.meshCompression = ModelImporterMeshCompression.Off;
            importer.isReadable = false;
            importer.importBlendShapes = true;
            importer.importVisibility = true;
            importer.importCameras = false;
            importer.importLights = false;

            // Geometry: tangents are required for normal maps. Mikktspace is the usual calculate path.
            importer.importNormals = ModelImporterNormals.Import;
            importer.importTangents = ModelImporterTangents.CalculateMikk;

            // Materials: Import via MaterialDescription is the current recommended mode in the Manual.
            importer.materialImportMode = ModelImporterMaterialImportMode.ImportViaMaterialDescription;
            importer.materialLocation = ModelImporterMaterialLocation.InPrefab; // embedded / with the model
            importer.materialName = ModelImporterMaterialName.BasedOnTextureName;
            importer.SearchAndRemapMaterials(ModelImporterMaterialName.BasedOnTextureName,
                ModelImporterMaterialSearch.Local);

            var texFolder = System.IO.Path.GetDirectoryName(path).Replace('\\', '/') + "/Textures";
            if (!AssetDatabase.IsValidFolder(texFolder))
            {
                var parent = System.IO.Path.GetDirectoryName(texFolder).Replace('\\', '/');
                AssetDatabase.CreateFolder(parent, "Textures");
            }
            try
            {
                importer.ExtractTextures(texFolder);
            }
            catch (System.Exception e)
            {
                Debug.Log("ExtractTextures: " + e.Message + " (the file may have no embedded textures — still check associated maps next to the mesh).");
            }

            importer.SaveAndReimport();
            Debug.Log("1.1 drill applied on " + path + ": Scale Factor 1, Convert Units / file scale on, Mikktspace tangents, Import via MaterialDescription, textures extracted if embedded. If the mesh was 100x too big or normal maps were flat, these are the tabs to check first.");
        }
    }
}
#endif
