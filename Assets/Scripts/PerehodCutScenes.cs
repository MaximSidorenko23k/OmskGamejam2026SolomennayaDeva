
using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

public class PerehodCutScenes : MonoBehaviour
{
    [SerializeField] private float timeToNextScene = 11f;
    [SerializeField] private int sceneNumber = 4;

    private void Start()
    {
        StartCoroutine(EndCutsceneAfterTime());
    }

    private IEnumerator EndCutsceneAfterTime()
    {
        yield return new WaitForSeconds(timeToNextScene);

        CutsceneLoader loader = FindFirstObjectByType<CutsceneLoader>();

        if (loader != null)
        {
            loader.EndCutscene(sceneNumber);
        }
        else
        {
            SceneManager.LoadScene(sceneNumber);
        }
    }
}
