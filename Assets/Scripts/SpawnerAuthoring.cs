using UnityEngine;
using Unity.Entities;
using Unity.Mathematics;

public struct SpawnerConfig : IComponentData
{
    public Entity Prefab;
    public float3 SpawnPosition;
}

public struct RotationAxis : IComponentData
{
    public float3 Value;
}

public class SpawnerAuthoring : MonoBehaviour
{
    public GameObject prefab;
    class Baker : Baker<SpawnerAuthoring>
    {
        public override void Bake(SpawnerAuthoring authoring)
        {
            var entity = GetEntity(TransformUsageFlags.None);
            AddComponent(entity, new SpawnerConfig
            {
                Prefab = GetEntity(authoring.prefab, TransformUsageFlags.Dynamic),
                SpawnPosition = authoring.transform.position
            });
        }
    }
}