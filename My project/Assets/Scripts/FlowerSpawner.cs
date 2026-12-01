using UnityEngine;
using System.Collections;

public class FlowerSpawner : MonoBehaviour
{
    [Header("References")]
    public Transform player;
    public SpriteRenderer flowerPrefab;

    [Header("Animation")]
    public Sprite[] flowerFrames;

    [Min(0.01f)]
    public float frameDuration = 0.3f;

    [Header("Placement")]
    public float surfaceOffset = 0.05f;
    public float heightOffset = 0f;
    public bool followPlayerRotation = true;

    private SpriteRenderer spawnedFlower;

    public void SpawnFlower()
    {
        if (spawnedFlower != null)
            return;

        if (player == null || flowerPrefab == null ||
            flowerFrames == null || flowerFrames.Length == 0)
        {
            Debug.LogWarning("FlowerSpawner is missing references.");
            return;
        }

        GameObject[] trees =
            GameObject.FindGameObjectsWithTag("Tree");

        BoxCollider nearestTree = null;
        float nearestDistance = Mathf.Infinity;

        foreach (GameObject tree in trees)
        {
            BoxCollider treeCollider = tree.GetComponent<BoxCollider>();

            if (treeCollider == null || !treeCollider.enabled)
                continue;

            Vector3 closestPoint =
                treeCollider.ClosestPoint(player.position);

            float distance = Vector3.Distance(
                player.position, closestPoint);

            if (distance < nearestDistance)
            {
                nearestDistance = distance;
                nearestTree = treeCollider;
            }
        }

        if (nearestTree == null)
        {
            Debug.LogWarning("No trees found.");
            return;
        }

        Vector3 targetPosition =
            player.position + Vector3.up * heightOffset;

        Vector3 surfacePoint =
            nearestTree.ClosestPoint(targetPosition);

        Vector3 direction =
            player.position - surfacePoint;

        direction.y = 0f;

        if (direction.sqrMagnitude < 0.0001f)
            direction = Vector3.forward;

        direction.Normalize();

        Vector3 spawnPosition =
            surfacePoint + direction * surfaceOffset;

        spawnedFlower = Instantiate(
            flowerPrefab,
            spawnPosition,
            Quaternion.identity
        );

        FacePlayer();

        StartCoroutine(PlayFlowerAnimation());
    }

    private IEnumerator PlayFlowerAnimation()
    {
        for (int i = 0; i < flowerFrames.Length; i++)
        {
            spawnedFlower.sprite = flowerFrames[i];

            if (i < flowerFrames.Length - 1)
                yield return new WaitForSeconds(frameDuration);
        }
    }

    private void LateUpdate()
    {
        if (spawnedFlower != null && followPlayerRotation)
            FacePlayer();
    }

    private void FacePlayer()
    {
        Vector3 direction =
            player.position - spawnedFlower.transform.position;

        direction.y = 0f;

        if (direction.sqrMagnitude > 0.0001f)
        {
            spawnedFlower.transform.rotation =
                Quaternion.LookRotation(-direction, Vector3.up);
        }
    }
}