
using UnityEngine;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class PhysicalCable : MonoBehaviour
{
    [Header("Cable Endpoints")]
    public Rigidbody anchor;
    public Rigidbody endPlug;

    [Header("Cable Physics")]
    [Min(2)] public int segmentCount = 12;
    [Min(0.001f)] public float cableRadius = 0.008f;
    [Min(0.001f)] public float segmentMass = 0.03f;

    [Header("Cable Mesh")]
    [Range(6, 16)] public int radialSegments = 10;
    public Material cableMaterial;

    private Rigidbody[] segments;
    private Mesh cableMesh;
    private MeshFilter meshFilter;
    private MeshRenderer meshRenderer;

    private Vector3[] vertices;
    private Vector2[] uvs;
    private int[] triangles;

    private int ringCount;
    private int sideCount;

    private void Start()
    {

        meshFilter = GetComponent<MeshFilter>();
        meshRenderer = GetComponent<MeshRenderer>();

        if (cableMaterial != null)
            meshRenderer.sharedMaterial = cableMaterial;

        CreateCable();

        if (segments == null)
            return;

        CreateMesh();
        UpdateCableMesh();
    }

    private void CreateCable()
    {
        Vector3 start = anchor.position;
        Vector3 end = endPlug.position;

        float totalLength = Vector3.Distance(start, end);

        if (totalLength < 0.05f)
        {
            Debug.LogError("PhysicalCable: Kabel ist zu kurz!", this);
            enabled = false;
            return;
        }

        float segmentLength = totalLength / segmentCount;
        Vector3 direction = (end - start).normalized;

        segments = new Rigidbody[segmentCount];

        Rigidbody previousBody = anchor;

        for (int i = 0; i < segmentCount; i++)
        {
            float t = (i + 0.5f) / segmentCount;
            Vector3 position = Vector3.Lerp(start, end, t);

            GameObject segment = GameObject.CreatePrimitive(PrimitiveType.Capsule);

            segment.name = $"CableSegment_{i + 1:00}";
            segment.layer = LayerMask.NameToLayer("Cable");

            segment.transform.SetPositionAndRotation(position,Quaternion.FromToRotation(Vector3.up, direction));

            CapsuleCollider capsule = segment.GetComponent<CapsuleCollider>();

            capsule.direction = 1;
            capsule.height = segmentLength;
            capsule.radius = cableRadius;

            Destroy(segment.GetComponent<MeshRenderer>());

            Rigidbody body = segment.AddComponent<Rigidbody>();

            body.mass = segmentMass;
            body.useGravity = false;
            body.interpolation = RigidbodyInterpolation.Interpolate;
            body.collisionDetectionMode = CollisionDetectionMode.Continuous;

            body.solverIterations = 12;
            body.solverVelocityIterations = 4;

            ConfigurableJoint joint = segment.AddComponent<ConfigurableJoint>();

            joint.connectedBody = previousBody;
            joint.autoConfigureConnectedAnchor = false;

            joint.anchor = new Vector3(0f,-segmentLength * 0.5f,0f);

            if (i == 0)
            {
                joint.connectedAnchor = anchor.transform.InverseTransformPoint(start);
            }
            else
            {
                joint.connectedAnchor = new Vector3(0f, segmentLength * 0.5f, 0f);
            }

            SetJointSettings(joint);

            if (i == 0)
                LockJointRotation(joint);

            segments[i] = body;
            previousBody = body;
        }

        ConfigurableJoint plugJoint = endPlug.gameObject.AddComponent<ConfigurableJoint>();

        plugJoint.connectedBody = previousBody;
        plugJoint.autoConfigureConnectedAnchor = false;

        plugJoint.anchor = endPlug.transform.InverseTransformPoint(end);

        plugJoint.connectedAnchor = previousBody.transform.InverseTransformPoint(end);

        SetJointSettings(plugJoint);
        LockJointRotation(plugJoint);
    }

    private void SetJointSettings(ConfigurableJoint joint)
    {
        joint.xMotion = ConfigurableJointMotion.Locked;
        joint.yMotion = ConfigurableJointMotion.Locked;
        joint.zMotion = ConfigurableJointMotion.Locked;

        joint.angularXMotion = ConfigurableJointMotion.Free;
        joint.angularYMotion = ConfigurableJointMotion.Free;
        joint.angularZMotion = ConfigurableJointMotion.Free;

        joint.enableCollision = false;
        joint.projectionMode = JointProjectionMode.None;
        joint.massScale = 1f;
        joint.connectedMassScale = 1f;
    }

    private void LockJointRotation(ConfigurableJoint joint)
    {
        joint.angularXMotion = ConfigurableJointMotion.Locked;
        joint.angularYMotion = ConfigurableJointMotion.Locked;
        joint.angularZMotion = ConfigurableJointMotion.Locked;
    }

    private void CreateMesh()
    {
        ringCount = segmentCount + 2;
        sideCount = radialSegments;

        int sideVertexCount = ringCount * sideCount;

        vertices = new Vector3[sideVertexCount + 2];
        uvs = new Vector2[vertices.Length];

        triangles = new int[
            (ringCount - 1) * sideCount * 6 +
            sideCount * 6
        ];

        int triangleIndex = 0;

        for (int ring = 0; ring < ringCount - 1; ring++)
        {
            for (int side = 0; side < sideCount; side++)
            {
                int nextSide = (side + 1) % sideCount;

                int a = ring * sideCount + side;
                int b = ring * sideCount + nextSide;
                int c = (ring + 1) * sideCount + side;
                int d = (ring + 1) * sideCount + nextSide;

                triangles[triangleIndex++] = a;
                triangles[triangleIndex++] = b;
                triangles[triangleIndex++] = c;

                triangles[triangleIndex++] = b;
                triangles[triangleIndex++] = d;
                triangles[triangleIndex++] = c;
            }
        }

        int startCenter = sideVertexCount;
        int endCenter = sideVertexCount + 1;

        for (int side = 0; side < sideCount; side++)
        {
            int nextSide = (side + 1) % sideCount;

            triangles[triangleIndex++] = startCenter;
            triangles[triangleIndex++] = nextSide;
            triangles[triangleIndex++] = side;

            int lastRing = (ringCount - 1) * sideCount;

            triangles[triangleIndex++] = endCenter;
            triangles[triangleIndex++] = lastRing + side;
            triangles[triangleIndex++] = lastRing + nextSide;
        }

        for (int ring = 0; ring < ringCount; ring++)
        {
            for (int side = 0; side < sideCount; side++)
            {
                int index = ring * sideCount + side;

                uvs[index] = new Vector2((float)side / sideCount,(float)ring / (ringCount - 1));
            }
        }

        cableMesh = new Mesh();
        cableMesh.name = "Dynamic3DCable";
        cableMesh.MarkDynamic();

        meshFilter.sharedMesh = cableMesh;

        meshRenderer.enabled = true;

        if (cableMaterial != null)
        {
            meshRenderer.sharedMaterial = cableMaterial;
        }
            
        cableMesh.vertices = vertices;
        cableMesh.triangles = triangles;
        cableMesh.uv = uvs;

        cableMesh.RecalculateNormals();
        cableMesh.RecalculateBounds();
    }

    private void LateUpdate()
    {
        if (segments == null || cableMesh == null)
        {
            return;
        }

        UpdateCableMesh();
    }

    private void UpdateCableMesh()
    {
        Vector3 previousRight = Vector3.zero;

        for (int ring = 0; ring < ringCount; ring++)
        {
            Vector3 center = GetRingCenter(ring);

            Vector3 previousCenter =
                GetRingCenter(Mathf.Max(0, ring - 1));

            Vector3 nextCenter =
                GetRingCenter(Mathf.Min(ringCount - 1, ring + 1));

            Vector3 forward = nextCenter - previousCenter;

            if (forward.sqrMagnitude < 0.000001f)
            {
                forward = Vector3.forward;
            }

            forward.Normalize();

            Vector3 right;

            if (ring == 0)
            {
                right = Vector3.Cross(forward, Vector3.up);

                if (right.sqrMagnitude < 0.001f)
                    right = Vector3.Cross(forward, Vector3.right);
            }
            else
            {
                right = Vector3.ProjectOnPlane(
                    previousRight,
                    forward
                );

                if (right.sqrMagnitude < 0.001f)
                    right = Vector3.Cross(forward, Vector3.up);
            }

            right.Normalize();

            Vector3 up = Vector3.Cross(forward, right).normalized;

            previousRight = right;

            for (int side = 0; side < sideCount; side++)
            {
                float angle =
                    side * Mathf.PI * 2f / sideCount;

                Vector3 radial =
                    right * Mathf.Cos(angle) +
                    up * Mathf.Sin(angle);

                int index = ring * sideCount + side;

                Vector3 worldPosition =
                    center + radial * cableRadius;

                vertices[index] =
                    transform.InverseTransformPoint(worldPosition);
            }
        }

        vertices[ringCount * sideCount] =
            transform.InverseTransformPoint(anchor.position);

        vertices[ringCount * sideCount + 1] =
            transform.InverseTransformPoint(endPlug.position);

        cableMesh.vertices = vertices;
        cableMesh.RecalculateNormals();
        cableMesh.RecalculateBounds();
    }

    private Vector3 GetRingCenter(int ring)
    {
        if (ring == 0)
            return anchor.position;

        if (ring == ringCount - 1)
            return endPlug.position;

        return segments[ring - 1].position;
    }

    private void OnDestroy()
    {
        if (cableMesh != null)
            Destroy(cableMesh);
    }
}
