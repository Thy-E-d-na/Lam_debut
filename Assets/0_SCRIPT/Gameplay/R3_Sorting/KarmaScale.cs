using TMPro;
using UnityEngine;

public class KarmaScale : MonoBehaviour
{
    //karma ratio
    [SerializeField] private int goodMax = 10;
    [SerializeField] private int midMax = 20;
    [SerializeField] private int badMax = 100;

    [SerializeField] private TMP_Text karmaCount;
   
    public void Weigh(SoulData soul)
    {
        if (soul == null)
        {
            karmaCount.text = "";
            return;
        }
        if (!soul.IsWeighed) soul.SetData(RandomRoll());
        karmaCount.text = soul.Data.karma.ToString();
    }

    private SortedSoul RandomRoll()
    {
        int roll = Random.Range(0, 3);
        if (roll == 0)
        {
            return new SortedSoul(SoulTag.Good, Random.Range(1, goodMax + 1));

        }
        else if (roll == 1)
        {
            return new SortedSoul(SoulTag.Mid, Random.Range(goodMax + 1, midMax + 1));
            
        }
        else
        {
            return new SortedSoul(SoulTag.Bad, Random.Range(midMax + 1, badMax + 1));
            
        }
    }

    public void ClearDisplay() => karmaCount.text = "";

}
