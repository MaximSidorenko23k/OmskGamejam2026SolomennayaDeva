using UnityEngine;
using UnityEngine.SceneManagement;

public class PodnosheniaManager : MonoBehaviour
{
    [SerializeField] private int _requiredPodnoshenia;
    [SerializeField] private CutsceneLoader _cutscene;
    private int _podnoshenia = 0;

    public void Podnos()
    {
        _podnoshenia++;

        if (_podnoshenia >= _requiredPodnoshenia)
        {
            SceneManager.LoadScene(5);
        }
    }
}
