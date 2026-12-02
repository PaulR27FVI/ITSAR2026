using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class TowerPlacer : MonoBehaviour
{
    GameControls gameControls;
    GemCollector gemCollectior;
    [SerializeField] LayerMask obstacleMask;
    [SerializeField] GameObject tower;
    [SerializeField] int costToPlace = 10;

    private void Awake()
    {
        gameControls = new GameControls();
        gemCollectior = GetComponent<GemCollector>();
    }

    private void OnEnable()
    {
        gameControls.Enable();
        gameControls.Player.PlaceTower.performed += PlaceTower;
    }

    private void OnDisable()
    {
        gameControls.Disable();
        gameControls.Player.PlaceTower.performed -= PlaceTower;
    }

    void PlaceTower(InputAction.CallbackContext context)
    {
        Vector3 castingPoint = transform.position + transform.forward * 2f + Vector3.up * 5f;
        Vector3 spawnPoint = transform.position + transform.forward * 2f;

        bool cantPlace = Physics.Linecast(castingPoint, spawnPoint, obstacleMask);

        if (cantPlace)
        {
            Debug.Log($"Can't place tower, obstacle is hit");
            return;
        }

        if(gemCollectior.TrySpend(costToPlace))
        {
            Instantiate(tower, spawnPoint, Quaternion.identity);
        }
    }
}
