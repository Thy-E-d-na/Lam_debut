using UnityEngine;
using UnityEngine.UI;

public class BtnController : MonoBehaviour
{
    public KeyCode keyToPress;
    public Image keyImage;
    public void SetSuccess(bool x)
    {
        if (x)
        {
            Color c = keyImage.color;
            c.r = 0;
            keyImage.color = c;
        }
        else
        {
            keyImage.color = Color.white;
        }
    }
  
}
