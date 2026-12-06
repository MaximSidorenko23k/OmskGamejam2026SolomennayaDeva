using UnityEngine;
using UnityEngine.SceneManagement;

public class KuklaAssemblerManager : MonoBehaviour
{
    [SerializeField] private GameObject _rightArm;
    [SerializeField] private GameObject _leftArm;
    [SerializeField] private GameObject _fire;
    [SerializeField] private ItemRequiredInteraction _light;
    [SerializeField] private LightUp _lightUp;

    [SerializeField] private CutsceneLoader _cutscene;

    [SerializeField] private GameObject _spawnAfterCutscene;


    private void FixedUpdate()
    {
        bool arms = _rightArm.activeSelf && _leftArm.activeSelf;

        _light._interaction = arms ? _lightUp : null;

        if (arms && _fire.activeSelf)
        {
            _spawnAfterCutscene.SetActive(true);
            _cutscene.StartCutscene(4);

            GameObject.FindFirstObjectByType<SeasonManager>().SetSpring();

            Destroy(this);
        }
    }
}