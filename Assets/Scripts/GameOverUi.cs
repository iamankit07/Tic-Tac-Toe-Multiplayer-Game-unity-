using TMPro;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;

public class GameOverUi : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI resultTextMesh;
    [SerializeField] private Color winColor;
    [SerializeField] private Color looseColor;
    [SerializeField] private Button rematchButton;
     [SerializeField] private Color tieColor ;

    private void Awake()
    {
        rematchButton.onClick.AddListener(() =>
        {
            GameManager.Instance.RematchRpc();
        });
    }
    private void Start()
    {
        GameManager.Instance.OnGameWin += GameManager_OnGameWin;
        GameManager.Instance.OnRematch += GameManager_OnRematch;
        GameManager.Instance.OnGameTied += GameManager_OnGameTied;
        Hide();
    }
    private void GameManager_OnGameTied(object sener, System.EventArgs e)
    {
         resultTextMesh.text = "TIE!";
         resultTextMesh.color = tieColor;
         Show();
    }
    private void GameManager_OnRematch(object sender, System.EventArgs e)
    {
        Hide();
    }
    private void GameManager_OnGameWin(object sender, GameManager.OnGameWinEventArgs e)
    {
        if (e.winPlayerType == GameManager.Instance.GetLocalPlayerType())
        {
            resultTextMesh.text = "You Win!";
            resultTextMesh.color = winColor;
        }
        else
        {
            resultTextMesh.text = "You Lose!";
            resultTextMesh.color = looseColor;
        }
        Show();
    }

    private void Show()
    {
        gameObject.SetActive(true);
    }
     private void Hide()
    {
        gameObject.SetActive(false);
    }
}
