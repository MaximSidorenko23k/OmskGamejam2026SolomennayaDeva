
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using UnityEngine.Events;

public class CutsceneLoader : MonoBehaviour
{
    [SerializeField] private GameObject _canvas;

    [SerializeField] private PlayerController _controller;

    [Header("Main Camera")]
    [SerializeField] private Camera mainCamera;

    [Header("Player Teleport")]
    [SerializeField]
    private Vector3 teleportPosition = new Vector3(121.4f, 4.28f, 225.29f);

    [Header("Events")]
    public UnityEvent OnCutsceneEnd;

    private Camera cutsceneCamera;

    public void StartCutscene(int cutsceneNumber)
    {
        StartCoroutine(LoadCutscene(cutsceneNumber));
    }

    private IEnumerator LoadCutscene(int cutsceneNumber)
    {
        _canvas.SetActive(false);
        if (mainCamera == null)
            mainCamera = Camera.main;

        if (mainCamera != null)
            mainCamera.enabled = false;

        _controller.enabled = false;

        yield return SceneManager.LoadSceneAsync(
            cutsceneNumber,
            LoadSceneMode.Additive
        );

        Scene cutsceneScene =
            SceneManager.GetSceneByBuildIndex(cutsceneNumber);

        foreach (GameObject root in cutsceneScene.GetRootGameObjects())
        {
            cutsceneCamera = root.GetComponentInChildren<Camera>(true);

            if (cutsceneCamera != null)
                break;
        }

        if (cutsceneCamera == null)
        {
            Debug.LogError("Камера катсцены не найдена!");
            yield break;
        }

        cutsceneCamera.enabled = true;
    }

    public void EndCutscene(int cutsceneNumber)
    {
        StartCoroutine(UnloadCutscene(cutsceneNumber));
    }


    private IEnumerator UnloadCutscene(int cutsceneNumber)
    {
        if (cutsceneCamera != null)
            cutsceneCamera.enabled = false;

        yield return SceneManager.UnloadSceneAsync(cutsceneNumber);

        cutsceneCamera = null;

        GameObject player = GameObject.FindGameObjectWithTag("Player");

        if (player != null)
        {
            CharacterController characterController =
                player.GetComponent<CharacterController>();

            _controller.enabled = false;

            if (characterController != null)
                characterController.enabled = false;

            player.transform.position = new Vector3(121.4f, 4.28f, 225.29f);

            player.transform.rotation = Quaternion.Euler(0f, 152.061f, 0f);

            Physics.SyncTransforms();

            yield return null;

            if (characterController != null)
                characterController.enabled = true;

            _controller.enabled = true;

            Debug.Log("Игрок телепортирован: " + player.transform.position);
        }
        else
        {
            Debug.LogError("Игрок с тегом Player не найден!");
        }

        if (mainCamera != null)
            mainCamera.enabled = true;

        _canvas.SetActive(true);

        OnCutsceneEnd?.Invoke();
    }

}
