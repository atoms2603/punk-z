using Cainos.PixelArtTopDown_Basic;
using DG.Tweening;
using UnityEngine;

public class CharacterSpawner : MonoBehaviour
{
    public static CharacterSpawner Instance { get; private set; }

    [SerializeField] private CharacterConfig _characterConfig;
    [SerializeField] private Transform _spawnPoint;
    [SerializeField] private Vector3 offset = new Vector3(0, 3f, 0);

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        DoSpawn();
    }

    public void Respawn(Transform objectTranform, Transform spawnPosition)
    {
        objectTranform.position = spawnPosition.position + offset;
        PlayAnimation(objectTranform);
    }

    private void DoSpawn()
    {
        Transform character = SpawnCharacter();
        PlayAnimation(character);
    }

    private Transform SpawnCharacter()
    {
        GameObject prefab = _characterConfig.prefab;
        GameObject instance = Instantiate(prefab, _spawnPoint.position + offset, Quaternion.identity);
        return instance.transform;
    }

    private void PlayAnimation(Transform target)
    {
        // Start off-screen (higher)
        Vector3 toPos = target.position - offset;

        // Initial state
        target.localScale = Vector3.zero;

        // Animate fall + scale
        target.DOMove(toPos, 0.35f).SetEase(Ease.Linear);
        target.DOScale(Vector3.one, 0.3f).SetEase(Ease.Linear);

        CameraFollow.SetTarget(target);
    }
}