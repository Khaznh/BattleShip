using UnityEngine;

public class GameOverState : State
{
    public PlayerName winner;

    public GameOverState(FSM fsm) : base(fsm)
    {
    }

    public override void Enter()
    {
        base.Enter();

        Debug.Log($"{winner} roi");

        GameManager.Instance.currentPhase = TurnBasePhase.GameOver;

        GameManager.Instance.boardHolderA.gameObject.SetActive(false);
        GameManager.Instance.boardHolderB.gameObject.SetActive(false);

        GameManager.Instance.backgroundA.gameObject.SetActive(false);
        GameManager.Instance.backgroundB.gameObject.SetActive(false);

        GameManager.Instance.rightPanel.GetComponent<InventoryMoveUI>().MoveToOriginalPosition();
        GameManager.Instance.leftPanel.GetComponent<InventoryMoveUI>().MoveToOriginalPosition();

        GameManager.Instance.shipPanelA.GetComponent<InventoryMoveUI>().MoveToOriginalPosition();
        GameManager.Instance.shipPanelB.GetComponent<InventoryMoveUI>().MoveToOriginalPosition();

        GameManager.Instance.playerPanelA.GetComponent<InventoryMoveUI>().MoveToOriginalPosition();
        GameManager.Instance.playerPanelB.GetComponent<InventoryMoveUI>().MoveToOriginalPosition();

        GameManager.Instance.gameOverPanelA.GetComponent<GameOverPanel>().UpdateInfo(winner);
        GameManager.Instance.gameOverPanelB.GetComponent<GameOverPanel>().UpdateInfo(winner);
        GameManager.Instance.gameOverPanelA.GetComponent<InventoryMoveUI>().MoveToGoatPosition();
        GameManager.Instance.gameOverPanelB.GetComponent<InventoryMoveUI>().MoveToGoatPosition();
    }
}
