using UnityEngine;

public class DoorController : MonoBehaviour
{
    [SerializeField] private GameObject _open;
    [SerializeField] private GameObject _closed;

    void Start()
    {
        _open.SetActive(false);
        _closed.SetActive(true);
    }

    public void OpenDoor()
    {
        _open.SetActive(true);
        _closed.SetActive(false);
    }

    public void CloseDoor()
    {
        _open.SetActive(false);
        _closed.SetActive(true);
    }
}
