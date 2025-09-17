using UnityEngine;
using System.Collections.Generic;

public class GroundRepeater : MonoBehaviour
{
    [Tooltip("مرجع اللاعب (Transform)")]
    public Transform player;

    [Tooltip("Prefab لقطعة الأرض (يجب أن يحتوي على SpriteRenderer و BoxCollider2D)")]
    public GameObject groundPrefab;

    [Tooltip("كم عدد القطع في البِرول (pool)")]
    public int poolSize = 4;

    [Tooltip("كم يبعد عن اللاعب قبل إعادة التدوير")]
    public float recycleOffset = 5f;

    private List<GameObject> tiles = new List<GameObject>();
    private float tileWidth;
    private float nextX; // الإحداثي x الذي سنضع عنده القطعة التالية

    void Start()
    {
        if (groundPrefab == null || player == null)
        {
            Debug.LogError("GroundRepeater: set groundPrefab and player in inspector.");
            enabled = false;
            return;
        }

        // حساب عرض التايل من الـ SpriteRenderer (يشمل الـ scale)
        SpriteRenderer sr = groundPrefab.GetComponent<SpriteRenderer>();
        if (sr != null) tileWidth = sr.bounds.size.x;
        if (tileWidth <= 0.01f) tileWidth = 10f; // احتياط

        float startX = Mathf.Floor(player.position.x); // البداية قُرب اللاعب
        float y = groundPrefab.transform.position.y;

        for (int i = 0; i < poolSize; i++)
        {
            Vector3 pos = new Vector3(startX + i * tileWidth, y, 0f);
            GameObject go = Instantiate(groundPrefab, pos, Quaternion.identity, transform);
            tiles.Add(go);
            nextX = pos.x + tileWidth;
        }
    }

    void Update()
    {
        if (player == null) return;

        for (int i = 0; i < tiles.Count; i++)
        {
            // إذا أصبح التايل خلف اللاعب (خارج الشاشة) نعيده للأمام
            if (tiles[i].transform.position.x + (tileWidth / 2f) < player.position.x - recycleOffset)
            {
                Vector3 p = tiles[i].transform.position;
                p.x = nextX;
                tiles[i].transform.position = p;

                nextX += tileWidth;
            }
        }
    }
}
