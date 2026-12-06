using UnityEngine;

public class Smena_In_CutScene : MonoBehaviour
{

    [SerializeField] private SeasonManager seasonManager;
    void Start()
    {
        seasonManager.SetSpring(); // Весна
    }
}
