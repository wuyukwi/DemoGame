using Unity.Entities;
using Unity.Transforms;
using Unity.Mathematics;
using Unity.Collections;
using Unity.Burst;

[BurstCompile]
public partial struct SpawnSystem : ISystem
{
    [BurstCompile]
    readonly public void OnUpdate(ref SystemState state)
    {
        if (!SystemAPI.TryGetSingleton<SpawnerConfig>(out var config)) return;
        state.Enabled = false;

        int count = 100000;
        var entities = state.EntityManager.Instantiate(config.Prefab, count, Allocator.Temp);

        var rand = new Unity.Mathematics.Random(123);

        foreach (var entity in entities)
        {
            // --- 视觉一致性：模拟 Random.insideUnitSphere * 50f ---
            float3 dir = rand.NextFloat3Direction(); // 随机单位向量
            float radius = 50f * math.pow(rand.NextFloat(), 1f / 3f); // 立方根分布确保球内均匀
            float3 pos = config.SpawnPosition + (dir * radius);

            state.EntityManager.SetComponentData(entity, LocalTransform.FromPosition(pos));

            // --- 视觉一致性：绑定旋转轴 ---
            // 对应之前的 Random.onUnitSphere
            state.EntityManager.AddComponentData(entity, new RotationAxis
            {
                Value = rand.NextFloat3Direction()
            });
        }
    }
}