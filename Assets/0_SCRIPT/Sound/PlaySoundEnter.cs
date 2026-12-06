using UnityEngine;

public class PlaySoundEnter : StateMachineBehaviour
{

    [SerializeField] private SoundData sound;
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        SoundMngt.Play(sound);
    }

}
