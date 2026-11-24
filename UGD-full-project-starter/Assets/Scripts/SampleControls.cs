using Course.UnityGameDevelopment;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[RequireComponent(typeof(GameManager))]
public sealed class SampleControls : MonoBehaviour
{
    [SerializeField] private Text readout;
    [SerializeField] private Button startButton;
    private GameManager manager;

    public void Connect(Text status, Button start)
    {
        readout = status;
        startButton = start;
    }

    private void Awake()
    {
        manager = GetComponent<GameManager>();
    }

    private void Update()
    {
        startButton.interactable = manager.State == SessionState.Ready;
        readout.text = manager.State + "     Score: " + manager.Score;
    }

    public void Restart()
    {
        SceneManager.LoadScene(gameObject.scene.buildIndex);
    }
}
