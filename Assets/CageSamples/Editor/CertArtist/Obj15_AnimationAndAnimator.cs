// UCU Artist objective 1.5 — Create key frames and change tangents in the Curve Editor using the Animation window.
// Status: NOT_RUN. Editor menu writes a clip + Animator Controller. Has not been compiled in a Unity Editor.
#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace CageSamples.CertArtist
{
    // Menu: CAGE/Cert Artist/1.5 Create Bob Clip And Animator
    // Writes an AnimationClip whose Y position curve has Auto, Linear, and Broken/Free tangents —
    // the same tangent modes you change in the Animation window's Curve Editor — then hooks it
    // to a simple Animator Controller. In the Editor, open the clip in the Animation window
    // (Window > Animation > Animation) to see the keys and drag tangent handles.
    public static class Obj15_AnimationAndAnimator
    {
        const string Folder = "Assets/CageSamples/CertArtist/Generated";

        [MenuItem("CAGE/Cert Artist/1.5 Create Bob Clip And Animator")]
        static void Create()
        {
            if (!AssetDatabase.IsValidFolder("Assets/CageSamples"))
                Debug.LogWarning("This menu writes under Assets/CageSamples/CertArtist/Generated. Create that folder or run it inside unity-learn-cage-samples.");
            EnsureFolder(Folder);

            var clip = new AnimationClip { name = "CertArtist_Bob", frameRate = 60f };
            var curve = new AnimationCurve();
            // Key 0: Auto (smooth). Key 1: Linear. Key 2: Free / broken (different in and out tangents).
            curve.AddKey(new Keyframe(0f, 0f));
            curve.AddKey(new Keyframe(0.5f, 1f));
            curve.AddKey(new Keyframe(1f, 0f));
            AnimationUtility.SetKeyLeftTangentMode(curve, 0, AnimationUtility.TangentMode.Auto);
            AnimationUtility.SetKeyRightTangentMode(curve, 0, AnimationUtility.TangentMode.Auto);
            AnimationUtility.SetKeyLeftTangentMode(curve, 1, AnimationUtility.TangentMode.Linear);
            AnimationUtility.SetKeyRightTangentMode(curve, 1, AnimationUtility.TangentMode.Linear);
            AnimationUtility.SetKeyLeftTangentMode(curve, 2, AnimationUtility.TangentMode.Free);
            AnimationUtility.SetKeyRightTangentMode(curve, 2, AnimationUtility.TangentMode.Free);
            var k2 = curve.keys[2];
            k2.inTangent = 2f;
            k2.outTangent = -0.25f;
            curve.MoveKey(2, k2);
            AnimationUtility.SetEditorCurve(
                clip,
                EditorCurveBinding.FloatCurve("", typeof(Transform), "m_LocalPosition.y"),
                curve);

            var clipPath = Folder + "/CertArtist_Bob.anim";
            AssetDatabase.CreateAsset(clip, clipPath);

            var controller = AnimatorController.CreateAnimatorControllerAtPath(Folder + "/CertArtist_Bob.controller");
            controller.AddParameter("Speed", AnimatorControllerParameterType.Float);
            var root = controller.layers[0].stateMachine;
            var state = root.AddState("Bob");
            state.motion = clip;
            root.defaultState = state;

            AssetDatabase.SaveAssets();
            Debug.Log($"1.5 wrote {clipPath} and an Animator Controller. Open the clip in the Animation window / Curve Editor to inspect Auto, Linear, and Free tangents.");
        }

        static void EnsureFolder(string path)
        {
            var parts = path.Split('/');
            var cur = parts[0];
            for (int i = 1; i < parts.Length; i++)
            {
                var next = cur + "/" + parts[i];
                if (!AssetDatabase.IsValidFolder(next)) AssetDatabase.CreateFolder(cur, parts[i]);
                cur = next;
            }
        }
    }
}
#endif
