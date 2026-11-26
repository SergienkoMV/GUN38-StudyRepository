using UnityEngine;

[CreateAssetMenu(fileName = "UnitSettings", menuName = "Settings/Unit", order = 2)]

public class UnitSettings : ScriptableObject
{
    [field: SerializeField, Space(10f)]
    [field: Tooltip("Расстояние на которое может походить Юнит")]
    public byte Length { get; private set; }

    [field: SerializeField, Space(10f)]
    [field: Tooltip("Расстояние на которое может походить Юнит")]

    public NeighbourType Sides { get; private set; }

    [field: SerializeField, Space(10f)]
    [field: Tooltip("Скорость перемещения юнита Юнит")]

    public float Speed { get; private set; }
}
