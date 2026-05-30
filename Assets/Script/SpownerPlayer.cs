using UnityEngine;

public class SpownerPlayer : MonoBehaviour
{
    [SerializeField] private GameObject playerPrefab;

    private void Start()
    {
        Instantiate(
            playerPrefab,
            transform.position,
            transform.rotation
        );
    }
}