using Unity.Burst;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;

[BurstCompile]
public partial struct RotateSystem : ISystem
{
    [BurstCompile]
    readonly public void OnUpdate(ref SystemState state)
    {
        float speed = math.radians(100f);
        float dt = SystemAPI.Time.DeltaTime;

        // 同时获取 Transform(读写) 和 RotationAxis(只读)
        foreach (var (transform, axis) in SystemAPI.Query<RefRW<LocalTransform>, RefRO<RotationAxis>>())
        {
            quaternion deltaRotation = quaternion.AxisAngle(axis.ValueRO.Value, speed * dt);
            transform.ValueRW.Rotation = math.mul(math.normalize(deltaRotation), transform.ValueRO.Rotation);
        }
    }
}