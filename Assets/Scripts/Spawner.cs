using UnityEngine;
using Unity.Collections;
using Unity.Jobs;
using UnityEngine.Jobs;
using Unity.Burst;
using System.Collections.Generic;

public class Spawner : MonoBehaviour
{
    public GameObject prefab;
    public int spawnCount = 5000;
    public bool useJobSystem = false; // 在 Inspector 面板一键切换开关

    private TransformAccessArray transformAccessArray;
    private NativeArray<Vector3> rotationAxes;
    private JobHandle jobHandle;
    private List<Transform> transforms = new List<Transform>();

    void Start()
    {
        // 预分配 NativeArray，持久化存储旋转轴
        var root = new GameObject("CubeRoot").transform;
        rotationAxes = new NativeArray<Vector3>(spawnCount, Allocator.Persistent);
        Transform[] transformArray = new Transform[spawnCount];

        for (int i = 0; i < spawnCount; i++)
        {
            var go = Instantiate(prefab, Random.insideUnitSphere * 50f, Quaternion.identity, root);
            transformArray[i] = go.transform;
            transforms.Add(go.transform);

            rotationAxes[i] = Random.onUnitSphere;
        }

        // 将 Transform 引用包装进 Job System 专用的容器
        transformAccessArray = new TransformAccessArray(transformArray);
    }

    void Update()
    {
        if (useJobSystem)
        {
            // --- 实验组：Job System + Burst ---
            var job = new RotateJob
            {
                DeltaTime = Time.deltaTime,
                Axes = rotationAxes
            };

            // 调度并行 Job
            jobHandle = job.Schedule(transformAccessArray);

        }
    }

    // 在每一帧，如果没有开启 JobSystem，就跑传统的 MonoBehaviour 逻辑
    // 为了公平对比，我们手动模拟 Update 循环
    void LateUpdate()
    {
        if (!useJobSystem)
        {
            float dt = Time.deltaTime;
            for (int i = 0; i < transforms.Count; i++)
            {
                transforms[i].Rotate(rotationAxes[i], 100f * dt);
            }
        }
        else
            jobHandle.Complete(); // 确保 Job 完成，才能安全访问 TransformAccessArray
    }

    private void OnDestroy()
    {
        // 记得清理 Native 内存，否则 Unity 会报内存泄露错误
        if (rotationAxes.IsCreated) rotationAxes.Dispose();
        if (transformAccessArray.isCreated) transformAccessArray.Dispose();
    }
}

// --- 定义 Job 结构体 ---
[BurstCompile] // 开启 Burst 编译，性能起飞的关键
struct RotateJob : IJobParallelForTransform
{
    public float DeltaTime;
    [ReadOnly] public NativeArray<Vector3> Axes;

    public void Execute(int index, TransformAccess transform)
    {
        // 注意：Job System 里不能直接用 transform.Rotate
        // 必须操作 localRotation
        Quaternion currentRot = transform.localRotation;
        Quaternion angleVel = Quaternion.AngleAxis(100f * DeltaTime, Axes[index]);
        transform.localRotation = angleVel * currentRot;
    }
}