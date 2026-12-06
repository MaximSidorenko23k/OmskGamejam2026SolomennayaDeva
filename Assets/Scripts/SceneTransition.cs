
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneTransition : MonoBehaviour
{
    [Header("Scene Settings")]
    [SerializeField] private string _sceneName;

    private bool _isTransitioning;

    private void OnTriggerEnter(Collider other)
    {
        if (_isTransitioning)
            return;

        if (!other.CompareTag("Player"))
            return;

        _isTransitioning = true;

        SceneManager.LoadScene(_sceneName);
    }
}
