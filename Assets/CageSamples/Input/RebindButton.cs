// Lessons: inp.input-system-with-uitk-and-rebinding, uitk.uxml-uss-builder-document. Status: NOT_RUN.
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;
namespace CageSamples.InputRebind
{
    // UI Toolkit button (UIDocument) starts an interactive rebind on an Input Actions asset and saves overrides as JSON.
    [RequireComponent(typeof(UIDocument))]
    public class RebindButton : MonoBehaviour
    {
        [SerializeField] InputActionReference action; [SerializeField] string buttonName = "rebind-jump";
        const string Key = "cage.rebinds";
        void OnEnable()
        {
            if (PlayerPrefs.HasKey(Key)) action.action.actionMap.asset.LoadBindingOverridesFromJson(PlayerPrefs.GetString(Key));
            var b = GetComponent<UIDocument>().rootVisualElement.Q<Button>(buttonName);
            if (b == null) { Debug.LogError($"No Button named {buttonName} in the UXML"); return; }
            b.text = action.action.GetBindingDisplayString(0);
            b.clicked += () => Rebind(b);
        }
        void Rebind(Button b)
        {
            action.action.Disable(); b.text = "press a key...";
            action.action.PerformInteractiveRebinding(0).WithCancelingThrough("<Keyboard>/escape").OnComplete(op =>
            {
                op.Dispose(); action.action.Enable(); b.text = action.action.GetBindingDisplayString(0);
                PlayerPrefs.SetString(Key, action.action.actionMap.asset.SaveBindingOverridesAsJson());
            }).Start();
        }
    }
}
