// Lessons: addr.address-load-and-release. Status: NOT_RUN.
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
namespace CageSamples.AddressablesDemo
{
    public class AddressLoader : MonoBehaviour
    {
        [SerializeField] string address = "NightVariant";
        AsyncOperationHandle<GameObject> _h;
        async void Start() { _h = Addressables.InstantiateAsync(address); await _h.Task; if (_h.Status != AsyncOperationStatus.Succeeded) Debug.LogError($"load failed: {address}"); }
        void OnDestroy() { if (_h.IsValid()) Addressables.ReleaseInstance(_h); }   // release what you load
    }
}
