using Cainos.PixelArtTopDown_Basic;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class Teleporter : MonoBehaviour
{
    [SerializeField] private Transform targetLocation;
    [SerializeField] private float teleportDelay = 3f;
    [SerializeField] private AudioClip teleportSound;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Invoke(nameof(TeleportPlayer), teleportDelay);
            if (teleportSound != null)
            {
                AudioSource.PlayClipAtPoint(teleportSound, other.transform.position);
            }
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            CancelInvoke(nameof(TeleportPlayer));
        }
    }

    private void TeleportPlayer()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null && targetLocation != null)
        {
            CameraFollow.SetTarget(targetLocation);
            CharacterSpawner.Instance.Respawn(player.transform, targetLocation);
        }
    }
}