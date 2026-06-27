using UnityEngine;

public class RoomResetTrigger : MonoBehaviour
{
    public ObstacleResetManager roomManager;
    public string playerTag = "Player";

    private bool _playerInside = false;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag(playerTag)) return;
        _playerInside = true;
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag(playerTag)) return;
        if (!_playerInside) return;

        _playerInside = false;
        roomManager.TriggerReset();
    }
}