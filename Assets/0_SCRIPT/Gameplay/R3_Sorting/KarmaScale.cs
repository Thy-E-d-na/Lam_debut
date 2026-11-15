using UnityEngine;

public class KarmaScale : MonoBehaviour
{
    //karma ratio
    [SerializeField] private int goodMax = 10;
    [SerializeField] private int midMax = 20;
    [SerializeField] private int badMax = 100;
    [SerializeField] private Room3Controller room3;
    [SerializeField] private GameObject player;

    private void Start()
    {
        room3.GetComponent<Room3Controller>();
        player = GameObject.FindWithTag("Player");
        
    }
    private void Update()
    {
        if (room3.currentPhase == SortingPhase.Weigh && Input.GetKeyDown(KeyCode.Return))
        {
            Weigh();
        }
    }
    public SoulData Weigh()
    {
        var bag = player.GetComponent<SoulBag>();
        if (bag.souls.Count == 0) return null;
        else
        {
            var soul = bag.TakeNext();
            int roll = Random.Range(0, 3);
            if (roll == 0)
            {
                soul.SetData(new SortedSoul(SoulTag.Good, Random.Range(1, goodMax + 1)));
                return soul;
            }
            else if (roll == 1)
            {
                soul.SetData(new SortedSoul(SoulTag.Mid, Random.Range(goodMax + 1, midMax + 1)));
                return soul;
            }
            else
            {
                soul.SetData(new SortedSoul(SoulTag.Bad, Random.Range(midMax + 1, badMax + 1)));
                return soul;
            }
        }
        
    }



}
