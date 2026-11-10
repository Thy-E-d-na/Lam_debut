using UnityEngine;

public class KarmaScale : MonoBehaviour
{
    //karma ratio
    [SerializeField] private int goodMax = 10;
    [SerializeField] private int midMax = 20;
    [SerializeField] private int badMax = 100;

    [SerializeField] private Basket testBatsket;
    public SortedSoul Weigh()
    {
        
        int roll = Random.Range(0,3);
        if (roll == 0)
        {
            return new SortedSoul(SoulRank.Good, Random.Range(1,goodMax + 1));
        }
        else if (roll == 1)
        {
            return new SortedSoul(SoulRank.Mid, Random.Range(goodMax + 1, midMax + 1));
        }
        else
        {
            return new SortedSoul(SoulRank.Bad, Random.Range(midMax + 1, badMax + 1));

        }
    }

    private void Update()
    {
        if(Input.GetKeyDown(KeyCode.K))
        {
            var soul = Weigh();
            Debug.Log($"Soul Rank: {soul.tag}, Karma: {soul.karma}");
            testBatsket.Place(soul);
        }
    }
}
