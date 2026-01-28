using UnityEngine;
using System.Collections;

public class Turret : MonoBehaviour
{
    Transform turretObject;
    Transform target;

    public float rotationSpeed = 5f;
    public float detectionRange = 20f;
    public float detectionAngle = 60f;
    public float fireRate = 1f;

    public bool isFoundTarget = false;
    public LayerMask enemyLayer;
    public GameObject bullet;

    [Header("Detection Area Visual")]
    public Color detectionAreaColor = new Color(0f, 0.5f, 1f, 0.3f);
    public int meshSegments = 30;

    private GameObject detectionArea;
    private MeshFilter meshFilter;
    private MeshRenderer meshRenderer;
    private float fireTimer;
    private bool isFiring = false;

    private void Awake()
    {
        turretObject = transform.Find("TurretObject");
        DetectionVisualize();
    }

    private void Update()
    {
        DetectEnemy();
        
        detectionAreaColor = isFoundTarget ? new Color(1f, 0f, 0f, 0.3f) : new Color(0f, 0.5f, 1f, 0.3f);
        meshRenderer.material.color = detectionAreaColor;

        if (!isFoundTarget)
        {
            //rotate object automatically
            turretObject.Rotate(Vector3.up * rotationSpeed * Time.deltaTime);
        }
        else
        {
            turretObject.eulerAngles = Vector3.Lerp(turretObject.eulerAngles, new Vector3(0, Quaternion.LookRotation(target.position - turretObject.position).eulerAngles.y, 0), Time.deltaTime * rotationSpeed);
            

            fireTimer -= Time.deltaTime;
            if (fireTimer <= 0f && !isFiring)
            {
                StartCoroutine(FireBurst());
                fireTimer = fireRate;
            }
        }
    }

    private IEnumerator FireBurst()
    {
        isFiring = true;
        
        for (int i = 0; i < 3; i++)
        {
            if (target != null)
            {
                Vector3 spawnPosition = turretObject.position;
                Vector3 direction = (target.position - spawnPosition).normalized;
                
                GameObject bulletInstance = Instantiate(bullet, spawnPosition, Quaternion.identity);
                bulletInstance.GetComponent<Bullet>().Initialize(direction);
            }
            
            yield return new WaitForSeconds(0.1f);
        }
        
        isFiring = false;
    }

    private void DetectEnemy()
    {
        isFoundTarget = false;
        target = null;

        Collider[] colliders = Physics.OverlapSphere(transform.position, detectionRange, enemyLayer);

        foreach (Collider col in colliders)
        {
            Vector3 directionToTarget = (col.transform.position - transform.position).normalized;

            //ignore Y axis
            Vector3 flatDirection = new Vector3(directionToTarget.x, 0, directionToTarget.z).normalized;

            //check angle is smaller than detection angle
            float angle = Vector3.Angle(Vector3.forward, flatDirection);

            //compare to half of detection angle, cause we check from center
            if (angle <= detectionAngle * 0.5f)
            {
                isFoundTarget = true;
                target = col.transform;
                break;
            }
        }
    }

    #region cop
    private void DetectionVisualize()
    {
        detectionArea = new GameObject("DetectionArea");
        detectionArea.transform.SetParent(transform);
        detectionArea.transform.localPosition = new Vector3(0, -2, 0);
        detectionArea.transform.localRotation = Quaternion.identity;


        meshFilter = detectionArea.AddComponent<MeshFilter>();
        meshRenderer = detectionArea.AddComponent<MeshRenderer>();

        Material material = new Material(Shader.Find("Sprites/Default"));
        material.color = detectionAreaColor;
        meshRenderer.material = material;


        meshFilter.mesh = CreateFanMesh();
    }

    private Mesh CreateFanMesh()
    {
        Mesh mesh = new Mesh();
        mesh.name = "DetectionAreaMesh";

        int vertexCount = meshSegments + 2;
        Vector3[] vertices = new Vector3[vertexCount];
        int[] triangles = new int[meshSegments * 3];
        Color[] colors = new Color[vertexCount];



        colors[0] = detectionAreaColor;

        float halfAngle = detectionAngle * 0.5f;
        float angleStep = detectionAngle / meshSegments;

        // 월드 전방(Z+) 기준으로 외곽 정점 생성
        for (int i = 0; i <= meshSegments; i++)
        {
            float currentAngle = -halfAngle + (angleStep * i);
            float radian = currentAngle * Mathf.Deg2Rad;

            // Y축 기준 회전 (XZ 평면에서 부채꼴)
            float x = Mathf.Sin(radian) * detectionRange;
            float z = Mathf.Cos(radian) * detectionRange;

            vertices[i + 1] = new Vector3(x, -1, z);
            colors[i + 1] = detectionAreaColor;
        }

        // 삼각형 인덱스 생성
        for (int i = 0; i < meshSegments; i++)
        {
            triangles[i * 3] = 0;
            triangles[i * 3 + 1] = i + 1;
            triangles[i * 3 + 2] = i + 2;
        }

        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.colors = colors;
        mesh.RecalculateNormals();

        return mesh;
    }

    private void OnValidate() // call when value changed in inspector
    {
        if (meshFilter != null && meshFilter.mesh != null)
        {
            meshFilter.mesh = CreateFanMesh();
            if (meshRenderer != null && meshRenderer.material != null)
            {
                meshRenderer.material.color = detectionAreaColor;
            }
        }
    }
    #endregion
}
