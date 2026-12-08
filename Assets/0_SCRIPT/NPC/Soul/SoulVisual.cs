using UnityEngine;

public class SoulVisual : MonoBehaviour
{
    private void Awake()
    {
        PickRandomModel();
        ShowSphere(false);
    }
    [SerializeField] GameObject[] randomModels;
    [SerializeField] GameObject modelVisual;
    [SerializeField] GameObject sphereVisual;

    [SerializeField] float satMin = 0.2f, satMax = 0.6f, valMin = 0.6f, valMax = 1f;
    GameObject activeModel;
    void PickRandomModel()
    {
        int i = Random.Range(0, randomModels.Length);
        activeModel = randomModels[i];
        activeModel.SetActive(true);
        RandomizeColor();
    }
    void RandomizeColor()
    {
        Color c = Random.ColorHSV(0f, 1f, satMin, satMax, valMin, valMax);

        MaterialPropertyBlock block = new MaterialPropertyBlock();
        block.SetColor("_BaseColor", c);

        Renderer[] renderers = activeModel.GetComponentsInChildren<Renderer>();
        foreach (Renderer r in renderers)
        {
            r.SetPropertyBlock(block);
        }
    }

    public void ShowSphere(bool sphere)
    {
        sphereVisual.SetActive(sphere);
        modelVisual.SetActive(!sphere);
    }
}
