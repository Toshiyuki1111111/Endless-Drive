using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WorldGenerator : MonoBehaviour
{
    [Header("网格设置")]
    public Material meshMaterial;
    public float scale = 1f;
    public Vector2 dimensions = new Vector2(20, 10);
    public float perlinScale = 0.1f;
    public float waveHeight = 0.5f;
    public float offset = 0f;

    [Header("世界生成")]
    public float globalSpeed = 5f;
    public float randomness = 10f;
    public int startTransitionLength = 3;

    [Header("物品生成")]
    public GameObject[] obstacles;
    public GameObject gate;
    public int gateChance = 10; // 1/10 的概率生成门
    public int startObstacleChance = 50; // 开始时生成概率
    public int obstacleChanceAcceleration = 1; // 概率加速

    [Header("性能优化")]
    public float showItemDistance = 30f; // 显示物品的距离
    public float shadowHeight = -1f; // 阴影高度阈值

    // 私有变量
    private Vector3[] beginPoints;
    private GameObject[] pieces = new GameObject[2];
    private GameObject currentCylinder;
    private BasicMovement lampMovement; // 可以从外部获取

    void Start()
    {
        beginPoints = new Vector3[(int)dimensions.x + 1];

        for (int i = 0; i < 2; i++)
        {
            GenerateWorldPiece(i);
        }

        // 尝试获取灯光移动组件
        GameObject directionalLight = GameObject.Find("Directional Light");
        if (directionalLight != null)
        {
            lampMovement = directionalLight.GetComponent<BasicMovement>();
        }
    }

    void LateUpdate()
    {
        // 优化：增加条件检查，避免不必要的协程启动
        if (pieces[1] != null && pieces[1].transform.position.z <= -15f)
        {
            StartCoroutine(UpdateWorldPieces());
        }

        // 添加物品管理（优化性能）
        UpdateAllItems();
    }

    // 优化物品显示和性能
    void UpdateAllItems()
    {
        if (showItemDistance <= 0) return;

        // 查找所有物品（假设有Item标签）
        GameObject[] items = GameObject.FindGameObjectsWithTag("Item");

        foreach (GameObject item in items)
        {
            MeshRenderer[] renderers = item.GetComponentsInChildren<MeshRenderer>();
            float distanceToOrigin = Mathf.Abs(item.transform.position.z);

            foreach (MeshRenderer renderer in renderers)
            {
                bool shouldShow = distanceToOrigin < showItemDistance;
                renderer.enabled = shouldShow;

                // 根据高度控制阴影
                if (shouldShow && shadowHeight != 0)
                {
                    renderer.shadowCastingMode = (item.transform.position.y < shadowHeight) ?
                        UnityEngine.Rendering.ShadowCastingMode.On :
                        UnityEngine.Rendering.ShadowCastingMode.Off;
                }
            }
        }
    }

    IEnumerator UpdateWorldPieces()
    {
        if (pieces[0] != null)
            Destroy(pieces[0]);

        pieces[0] = pieces[1];
        pieces[1] = CreateCylinder();

        if (pieces[0] != null && pieces[1] != null)
        {
            pieces[1].transform.position = pieces[0].transform.position +
                Vector3.forward * (dimensions.y * scale * Mathf.PI);
            pieces[1].transform.rotation = pieces[0].transform.rotation;

            UpdateSinglePiece(pieces[1]);
        }

        yield return null; // 更规范的写法
    }

    void GenerateWorldPiece(int i)
    {
        pieces[i] = CreateCylinder();

        // 计算正确的偏移量
        float offsetAmount = dimensions.y * scale * Mathf.PI * i;
        pieces[i].transform.Translate(Vector3.forward * offsetAmount);

        UpdateSinglePiece(pieces[i]);
    }

    public void UpdateSinglePiece(GameObject piece)
    {
        BasicMovement movement = piece.AddComponent<BasicMovement>();
        movement.moveSpeed = -globalSpeed;

        // 添加灯光旋转同步
        if (lampMovement != null)
        {
            movement.rotateSpeed = lampMovement.rotateSpeed;
        }

        // 创建终点标记
        GameObject endPoint = new GameObject("End Point");
        endPoint.transform.position = piece.transform.position +
            Vector3.forward * (dimensions.y * scale * Mathf.PI);
        endPoint.transform.parent = piece.transform;

        offset += randomness;

        // 动态调整障碍物生成概率
        if (startObstacleChance > 5)
            startObstacleChance -= obstacleChanceAcceleration;
    }

    public GameObject CreateCylinder()
    {
        GameObject newCylinder = new GameObject("World Piece");
        currentCylinder = newCylinder; // 修正变量名

        MeshFilter meshFilter = newCylinder.AddComponent<MeshFilter>();
        MeshRenderer meshRenderer = newCylinder.AddComponent<MeshRenderer>();

        meshRenderer.material = meshMaterial;
        meshFilter.mesh = GenerateMesh();

        // 添加碰撞器
        MeshCollider collider = newCylinder.AddComponent<MeshCollider>();
        collider.sharedMesh = meshFilter.mesh; // 明确指定碰撞器使用的mesh

        return newCylinder;
    }

    Mesh GenerateMesh()
    {
        Mesh mesh = new Mesh();
        mesh.name = "WorldMesh";

        CreateShape(out Vector3[] vertices, out Vector2[] uvs, out int[] triangles);

        mesh.vertices = vertices;
        mesh.uv = uvs;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();
        mesh.RecalculateBounds(); // 添加边界计算

        return mesh;
    }

    void CreateShape(out Vector3[] vertices, out Vector2[] uvs, out int[] triangles)
    {
        int xCount = (int)dimensions.x;
        int zCount = (int)dimensions.y;

        vertices = new Vector3[(xCount + 1) * (zCount + 1)];
        uvs = new Vector2[(xCount + 1) * (zCount + 1)];

        float radius = xCount * scale * 0.5f;
        int index = 0;

        for (int x = 0; x <= xCount; x++)
        {
            for (int z = 0; z <= zCount; z++)
            {
                float angle = x * Mathf.PI * 2f / xCount;
                Vector3 basePosition = new Vector3(
                    Mathf.Cos(angle) * radius,
                    Mathf.Sin(angle) * radius,
                    z * scale * Mathf.PI
                );

                // 应用柏林噪声
                float pX = (basePosition.x * perlinScale) + offset;
                float pZ = (basePosition.z * perlinScale) + offset;
                float perlinValue = Mathf.PerlinNoise(pX, pZ);

                Vector3 center = new Vector3(0, 0, basePosition.z);
                Vector3 normalizedDirection = (center - basePosition).normalized;
                vertices[index] = basePosition + normalizedDirection * perlinValue * waveHeight;

                // 处理过渡
                if (z < startTransitionLength && beginPoints[0] != Vector3.zero)
                {
                    float lerpFactor = z * (1f / startTransitionLength);
                    Vector3 beginPoint = new Vector3(beginPoints[x].x, beginPoints[x].y, vertices[index].z);
                    vertices[index] = Vector3.Lerp(beginPoint, vertices[index], lerpFactor);
                }
                else if (z == zCount)
                {
                    beginPoints[x] = vertices[index];
                }

                // 生成物品（添加边界检查）
                if (z > 0 && z < zCount - 1 &&
                    Random.Range(0, startObstacleChance) == 0 &&
                    HasValidItemsToSpawn())
                {
                    CreateItem(vertices[index], x);
                }

                uvs[index] = new Vector2(x * scale, z * scale);
                index++;
            }
        }

        // 生成三角形
        triangles = new int[xCount * zCount * 6];
        int triangleIndex = 0;

        for (int x = 0; x < xCount; x++)
        {
            for (int z = 0; z < zCount; z++)
            {
                int bottomLeft = x * (zCount + 1) + z;
                int bottomRight = (x + 1) * (zCount + 1) + z;
                int topLeft = bottomLeft + 1;
                int topRight = bottomRight + 1;

                // 第一个三角形
                triangles[triangleIndex++] = bottomLeft;
                triangles[triangleIndex++] = topLeft;
                triangles[triangleIndex++] = bottomRight;

                // 第二个三角形
                triangles[triangleIndex++] = topLeft;
                triangles[triangleIndex++] = topRight;
                triangles[triangleIndex++] = bottomRight;
            }
        }
    }

    bool HasValidItemsToSpawn()
    {
        return gate != null || (obstacles != null && obstacles.Length > 0);
    }

    void CreateItem(Vector3 vert, int x)
    {
        // 边界检查：避免在特定位置生成物品
        Vector3 zCenter = new Vector3(0, 0, vert.z);
        Vector3 direction = zCenter - vert;

        // 避免在圆柱体顶部/底部生成物品
        if (direction == Vector3.zero ||
            x == (int)dimensions.x / 4 ||
            x == (int)dimensions.x / 4 * 3)
            return;

        // 选择要生成的物品
        GameObject itemPrefab = null;
        if (gate != null && Random.Range(0, gateChance) == 0)
        {
            itemPrefab = gate;
        }
        else if (obstacles.Length > 0)
        {
            itemPrefab = obstacles[Random.Range(0, obstacles.Length)];
        }

        if (itemPrefab == null) return;

        // 实例化物品
        GameObject newItem = Instantiate(itemPrefab);
        newItem.transform.rotation = Quaternion.LookRotation(direction, Vector3.up);
        newItem.transform.position = vert;
        newItem.transform.SetParent(currentCylinder.transform, true);

        // 添加标签便于管理
        newItem.tag = "Item";
    }

    public Transform GetWorldPiece()
    {
        return pieces[0] != null ? pieces[0].transform : null;
    }
}