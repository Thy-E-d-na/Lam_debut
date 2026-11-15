
using UnityEngine;


public class Basket : MonoBehaviour
{
    [SerializeField] private Gate _gate;
    private void Start()
    {
        _gate = GetComponent<Gate>();
    }
    
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Soul"))
        {
            var soul = other.gameObject.GetComponent<SoulData>();
            if(soul != null && soul.isThrown) 
            _gate.Place(soul);
            
        }
    }
    //private void OnTriggerExit(Collider other)
    //{
    //    if (other.gameObject.CompareTag("Soul"))
    //    {
    //       _gate.TakeOut();
    //    }
    //}
}
