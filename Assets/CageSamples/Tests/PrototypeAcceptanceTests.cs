// Lessons: cc.prototype-validation, devops.source-control-and-automated-tests, cc.camera-readability, proc.no-tested-claims-without-a-run. Status: NOT_RUN.
// Acceptance cases are written down as tests; nobody may say "tested" until the Test Runner has actually run them.
using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
public class PrototypeAcceptanceTests
{
    [UnityTest]
    public IEnumerator CubeFallsUnderGravity()
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube); var rb = go.AddComponent<Rigidbody>(); float y0 = go.transform.position.y;
        yield return new WaitForSeconds(0.5f);
        Assert.Less(go.transform.position.y, y0); Object.Destroy(go);
    }
    [Test]
    public void TargetIsInsideCameraView()
    {
        var cam = new GameObject("cam").AddComponent<Camera>(); cam.transform.position = new Vector3(0, 2, -10);
        var vp = cam.WorldToViewportPoint(Vector3.zero);
        Assert.IsTrue(vp.z > 0 && vp.x > 0 && vp.x < 1 && vp.y > 0 && vp.y < 1, "the route target should be readable on screen");
        Object.DestroyImmediate(cam.gameObject);
    }
}
