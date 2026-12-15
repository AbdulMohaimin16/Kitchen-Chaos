using UnityEngine;

public class PlayerSounds : MonoBehaviour
{
    private Player player;

    private float footstepTimer;
    private float footstepTimerMax = 0.2f;
    private void Awake()
    {
        player = GetComponent<Player>();
    }

    private void Update()
    {
        footstepTimer -= Time.deltaTime;

        if (footstepTimer < 0f)
        {
            footstepTimer = footstepTimerMax;
            if (Player.Instance.IsWalking())
            {
                float footstepVolume = 1.0f;

                SoundManager.Instance.PlayFootstepSound(player.transform.position, footstepVolume);
            }


        }

    }



}
