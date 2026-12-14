using Unity.Mathematics;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class LeverCrankStarter : MonoBehaviour
{

    private InputAction selectAction;
    [SerializeField] private string sceneName;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        selectAction = InputSystem.actions.FindAction("Select");
        selectAction.performed += StartGame;
    }

    void StartGame(InputAction.CallbackContext callbackContext)
    {
        SceneManager.LoadScene(sceneName);
    }

    void OnDestroy()
    {
        selectAction.performed -= StartGame;
    }

    // Update is called once per frame
    void Update()
    {

    }
}
