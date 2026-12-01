// Lessons: ue.webgl-build-then-verify-in-browser, web.autoconnect-profiler-and-hosting, build.profiles-as-assets, ul.review.port-breaks-assumptions. Status: NOT_RUN.
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;
namespace CageSamples.EditorTools
{
    static class BuildProfilesWeb
    {
        // A Web build is build + serve + browser check. Serve with: python3 -m http.server 8000 --directory Builds/Web, then open http://localhost:8000.
        [MenuItem("CAGE/Build Web (dev, autoconnect profiler)")]
        static void BuildWeb()
        {
            var o = new BuildPlayerOptions
            {
                scenes = System.Array.ConvertAll(EditorBuildSettings.scenes, s => s.path),
                locationPathName = "Builds/Web", target = BuildTarget.WebGL,
                options = BuildOptions.Development | BuildOptions.ConnectWithProfiler
            };
            var r = BuildPipeline.BuildPlayer(o);
            Debug.Log($"Web build {r.summary.result} in {r.summary.totalTime}. Now check startup, input, UI, audio (needs a click) and reload in a browser.");
            if (r.summary.result != BuildResult.Succeeded) EditorApplication.Exit(1);
        }
        // Build Profiles (Unity 6) are assets: File > Build Profiles > add a Web profile and commit it, rather than one-off Build Settings edits.
    }
}
