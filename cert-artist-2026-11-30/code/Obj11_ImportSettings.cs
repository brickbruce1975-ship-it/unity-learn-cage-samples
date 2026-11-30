// UCU Artist objective 1.1 — Import assets including but not limited to settings for FBX, OBJ and associated textures.
// Status: NOT_RUN. Editor-only menu. Has not been compiled in a Unity Editor.
#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace CageSamples.CertArtist
{
    // Menu: CAGE/Cert Artist/1.1 Apply Model Import Settings
    // Select an FBX or OBJ in the Project window, then run the menu. Logs the importer settings
    // that matter on the exam: scale, normals, materials, and embedded textures.
    public static class Obj11_ImportSettings
    {
        const float MetersScale = 1f;

        [MenuItem("CAGE/Cert Artist/1.1 Apply Model Import Settings")]
        static void Apply()
        {
            var path = AssetDatabase.GetAssetPath(Selection.activeObject);
            var importer = AssetImporter.GetAtPath(path) as ModelImporter;
            if (importer == null)
            {
                Debug.LogWarning("Select an FBX or OBJ (a ModelImporter asset) in the Project window.");
                return;
            }

            importer.globalScale = MetersScale;                 // FBX/OBJ unit scale into Unity metres
            importer.useFileScale = true;                       // honour the file's own scale factor when present
            importer.meshCompression = ModelImporterMeshCompression.Off;
            importer.isReadable = false;                        // leave off unless a script must read the mesh
            importer.importNormals = ModelImporterNormals.Import;
            importer.importTangents = ModelImporterTangents.CalculateMikk; // needed for normal maps
            importer.materialImportMode = ModelImporterMaterialImportMode.ImportViaMaterialDescription;
            importer.materialLocation = ModelImporterMaterialLocation.External;
            importer.materialName = ModelImporterMaterialName.BasedOnTextureName;
            importer.SearchAndRemapMaterials(ModelImporterMaterialName.BasedOnTextureName,
                ModelImporterMaterialSearch.Local);
            importer.SaveAndReimport();
            Debug.Log($"1.1 applied to {path}: scale={importer.globalScale}, materials={importer.materialImportMode}. Associated textures should sit next to the mesh or be remapped in the Materials tab.");
        }
    }
}
#endif
