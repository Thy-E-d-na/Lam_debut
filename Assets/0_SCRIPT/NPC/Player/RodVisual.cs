using UnityEngine;
using UnityEngine.XR;

public class RodVisual : MonoBehaviour
{
    [SerializeField] private GameObject rodModel;

    private void Start()
    {
        CoreMngt.CoreInstance.OnRodInHand += Handle;
        Handle(CoreMngt.CoreInstance.RodInHand);   // sync once at start
    }

    private void Handle(bool inHand)
    {
        rodModel.SetActive(inHand);
        Debug.Log($"[RodVisual] inHand {inHand}, model {rodModel.name}");
    }

    private void OnDestroy()
    {
        if (CoreMngt.CoreInstance != null) CoreMngt.CoreInstance.OnRodInHand -= Handle;
    }
}
