
using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

[ExecuteAlways]
public class SeasonManager : MonoBehaviour
{
    [Header("Season Settings")]
    [SerializeField] private bool winter = true;

    [Header("Terrain")]
    [SerializeField] private Terrain terrain;

    [Header("Terrain Data")]
    [SerializeField] private TerrainData winterData;
    [SerializeField] private TerrainData springData;

    private void Start()
    {
        ApplySeason();
    }

    private void OnValidate()
    {
#if UNITY_EDITOR
        if (!Application.isPlaying)
        {
            EditorApplication.delayCall -= ApplySeasonDelayed;
            EditorApplication.delayCall += ApplySeasonDelayed;
        }
#endif
    }

#if UNITY_EDITOR
    private void ApplySeasonDelayed()
    {
        if (this == null || !isActiveAndEnabled)
            return;

        ApplySeason();
    }
#endif

    [ContextMenu("Apply Season")]
    public void ApplySeason()
    {
        if (terrain == null)
            return;

        TerrainData selectedData = winter ? winterData : springData;

        Debug.Log("Выбран сезон: " + selectedData.name);

        if (selectedData == null)
        {
            Debug.LogError("Не назначен TerrainData выбранного сезона!");
            return;
        }

        terrain.terrainData = selectedData;

        TerrainCollider terrainCollider =
            terrain.GetComponent<TerrainCollider>();

        if (terrainCollider != null)
            terrainCollider.terrainData = selectedData;
    }

    public void SetWinter()
    {
        winter = true;
        ApplySeason();
    }

    public void SetSpring()
    {
        winter = false;
        ApplySeason();
    }
}
